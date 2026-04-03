using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankCreditAudit.Models
{
    public class ContactInfo
    {
        [Key, ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public string CommunicationType { get; set; }
        public string LastContactMonth { get; set; }
        public float LastContactDay { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
