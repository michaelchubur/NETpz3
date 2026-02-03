using BankCreditAudit.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;

namespace BankCreditAudit.ML.Training;

public static class CreditModelTrainer
{
    public static void Train(string dataPath, string modelPath)
    {
        var mlContext = new MLContext(seed: 42);

        var data = mlContext.Data.LoadFromTextFile<BankClientData>(
            path: dataPath,
            separatorChar: ';',
            hasHeader: true
        );

        var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

        var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(new[]
        {
            new InputOutputColumnPair("JobEncoded", "Job"),
            new InputOutputColumnPair("MaritalEncoded", "Marital"),
            new InputOutputColumnPair("EducationEncoded", "Education"),
            new InputOutputColumnPair("DefaultEncoded", "Default"),
            new InputOutputColumnPair("HousingEncoded", "Housing"),
            new InputOutputColumnPair("LoanEncoded", "Loan"),
            new InputOutputColumnPair("ContactEncoded", "Contact"),
            new InputOutputColumnPair("MonthEncoded", "Month"),
            new InputOutputColumnPair("PoutcomeEncoded", "Poutcome")
        })
        .Append(mlContext.Transforms.CustomMapping<BankClientData, LabelPrediction>(
            (input, output) => output.Label = input.LabelRaw?.Trim().Replace("\"", "") == "yes", "LabelMapping"))
        .Append(mlContext.Transforms.Concatenate("FeaturesRaw",
            "Age", "Balance", "Day", "Duration", "Campaign", "Pdays", "Previous",
            "JobEncoded", "MaritalEncoded", "EducationEncoded", "DefaultEncoded",
            "HousingEncoded", "LoanEncoded", "ContactEncoded", "MonthEncoded", "PoutcomeEncoded"
        ))
        .Append(mlContext.Transforms.NormalizeMinMax("Features", "FeaturesRaw"))
        .Append(mlContext.BinaryClassification.Trainers.FastTree(labelColumnName: "Label"));

        var model = pipeline.Fit(split.TrainSet);

        mlContext.Model.Save(model, split.TrainSet.Schema, modelPath);
    }
}

[CustomMappingFactoryAttribute("LabelMapping")]
public class LabelMappingFactory : CustomMappingFactory<BankClientData, LabelPrediction>
{
    public override Action<BankClientData, LabelPrediction> GetMapping()
        => (input, output) => output.Label = input.LabelRaw == "yes";
}

public class LabelPrediction
{
    public bool Label { get; set; }
}