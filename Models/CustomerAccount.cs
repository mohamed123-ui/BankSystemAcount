using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }

        public int AccountId { get; set; }

        public string OwnershipType { get; set; } = null!;

        public DateTime OwnershipStartDate { get; set; }
        public Customer Customer { get; set; } = null!;

        public Account Account { get; set; } = null!;
    }
}
