using Microsoft.AspNetCore.Mvc;
using BankCreditAudit.ML.Prediction;
using BankCreditAudit.ViewModels;

namespace BankCreditAudit.Controllers;

public class CreditController : Controller
{
    private readonly CreditPredictor _predictor;

    public CreditController(CreditPredictor predictor)
    {
        _predictor = predictor;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new ClientCardViewModel
        {
            Client = new()
        });
    }

    [HttpPost]
    public IActionResult Index(ClientCardViewModel model)
    {
        model.Result = _predictor.Predict(model.Client);
        return View(model);
    }
}
