using BankCreditAudit.Models;

namespace BankCreditAudit.ViewModels;

public class ClientCardViewModel
{
    public BankClientData Client { get; set; }
    public CreditPrediction? Result { get; set; }
}
