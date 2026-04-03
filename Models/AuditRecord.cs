namespace BankCreditAudit.Models
{
    public class AuditRecord
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Verdict { get; set; }
        public float Probability { get; set; }
        public DateTime AuditDate { get; set; }

        public float CampaignContacts { get; set; }
        public float DaysSinceLastContact { get; set; }
        public float DurationSeconds { get; set; }
        public string PreviousOutcome { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
