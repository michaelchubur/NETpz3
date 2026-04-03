using System.ComponentModel.DataAnnotations;

namespace BankCreditAudit.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; }
        public float Age { get; set; }
        public string Job { get; set; }
        public string Marital { get; set; }
        public string Education { get; set; }

        public virtual CustomerFinancials Financials { get; set; }

        public virtual ContactInfo Contact { get; set; }

        public virtual ICollection<AuditRecord> Audits { get; set; } = new List<AuditRecord>();
    }
}

