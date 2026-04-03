using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankCreditAudit.Models
{
    public class CustomerFinancials
    {
        [Key, ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public float Balance { get; set; }
        public string HasDefault { get; set; }
        public string HasHousingLoan { get; set; }
        public string HasPersonalLoan { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
