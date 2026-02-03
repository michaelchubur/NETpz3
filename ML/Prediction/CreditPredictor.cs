using BankCreditAudit.ML.Training;
using BankCreditAudit.Models;
using Microsoft.ML;

namespace BankCreditAudit.ML.Prediction;

public class CreditPredictor
{
    private readonly PredictionEngine<BankClientData, CreditPrediction> _engine;

    public CreditPredictor(IWebHostEnvironment env)
    {
        var mlContext = new MLContext();
        var modelPath = Path.Combine(env.ContentRootPath, "ML", "creditModel.zip");
        mlContext.ComponentCatalog.RegisterAssembly(typeof(LabelMappingFactory).Assembly);
        var model = mlContext.Model.Load(modelPath, out _);
        _engine = mlContext.Model.CreatePredictionEngine<BankClientData, CreditPrediction>(model);
    }

    public CreditPrediction Predict(BankClientData client)
    {
        return _engine.Predict(client);
    }
}
