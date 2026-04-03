using BankCreditAudit.Models;

namespace BankCreditAudit.ViewModels;

public class ClientCardViewModel
{
    public string ClientName { get; set; }

    public BankClientData Client { get; set; }
    public CreditPrediction? Result { get; set; }

    public bool WasNeverContacted { get; set; }

    public int DurationMinutes { get; set; }
    public int DurationSeconds { get; set; }
}
