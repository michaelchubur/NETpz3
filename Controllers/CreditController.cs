using Microsoft.AspNetCore.Mvc;
using BankCreditAudit.ML.Prediction;
using BankCreditAudit.ViewModels;
using BankCreditAudit.Data;
using BankCreditAudit.Models;
using Microsoft.EntityFrameworkCore;

namespace BankCreditAudit.Controllers;

public class CreditController : Controller
{
    private readonly CreditPredictor _predictor;
    private readonly ApplicationDbContext _context;

    public CreditController(CreditPredictor predictor, ApplicationDbContext context)
    {
        _predictor = predictor;
        _context = context;
    }

    private async Task PrepareDashboardAsync()
    {
        var customers = await _context.Customers
            .Include(c => c.Financials)
            .Include(c => c.Audits)
            .ToListAsync();

        ViewBag.Customers = customers;
        var allAudits = customers.SelectMany(c => c.Audits).ToList();

        ViewBag.TotalAudits = allAudits.Count;
        ViewBag.ApprovedCount = allAudits.Count(a => a.Verdict == "Approved");

        ViewBag.AverageBalance = customers.Any(c => c.Financials != null)
            ? customers.Average(c => c.Financials.Balance)
            : 0;

        ViewBag.RiskyJob = customers
            .Where(c => c.Audits.Any(a => a.Verdict == "Rejected"))
            .GroupBy(c => c.Job)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault() ?? "N/A";
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await PrepareDashboardAsync();
        return View(new ClientCardViewModel { Client = new() });
    }

    [HttpPost]
    public async Task<IActionResult> Index(ClientCardViewModel model)
    {

        model.Client.Duration = (model.DurationMinutes * 60) + model.DurationSeconds;

        if (Request.Form["WasNeverContacted"] == "true")
        {
            model.Client.Pdays = -1;
        }

        model.Result = _predictor.Predict(model.Client);

        var customer = new Customer
        {
            Name = model.ClientName ?? "Unknown",
            Age = model.Client.Age,
            Job = model.Client.Job,
            Marital = model.Client.Marital,
            Education = model.Client.Education,

            Financials = new CustomerFinancials
            {
                Balance = model.Client.Balance,
                HasDefault = model.Client.Default,
                HasHousingLoan = model.Client.Housing,
                HasPersonalLoan = model.Client.Loan
            },

            Contact = new ContactInfo
            {
                CommunicationType = model.Client.Contact,
                LastContactMonth = model.Client.Month,
                LastContactDay = model.Client.Day
            }
        };

        customer.Audits.Add(new AuditRecord
        {
            DurationSeconds = model.Client.Duration,
            Verdict = model.Result.Prediction ? "Approved" : "Rejected",
            Probability = model.Result.Probability,
            AuditDate = DateTime.Now,
            CampaignContacts = model.Client.Campaign,
            DaysSinceLastContact = model.Client.Pdays,
            PreviousOutcome = model.Client.Poutcome
        });

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        //await PrepareDashboardAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}