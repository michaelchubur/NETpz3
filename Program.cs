using BankCreditAudit.Data;
using BankCreditAudit.ML.Prediction;
using BankCreditAudit.ML.Training;
using Microsoft.EntityFrameworkCore;
using BankCreditAudit.Models;
using Microsoft.ML;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<CreditPredictor>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=CreditAudit.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Credit}/{action=Index}/{id?}")
    .WithStaticAssets();

var env = app.Services.GetRequiredService<IWebHostEnvironment>();

var dataPath = Path.Combine(env.ContentRootPath, "Data", "bank-full.csv");
var modelPath = Path.Combine(env.ContentRootPath, "ML", "creditModel.zip");



if (!File.Exists(modelPath))
{
    CreditModelTrainer.Train(dataPath, modelPath);
}

app.Run();
