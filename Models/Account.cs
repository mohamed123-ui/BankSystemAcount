using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    internal class Account
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = null!;

        public decimal CurrentBalance { get; set; }

        public string AccountType { get; set; } = null!;

        public DateTime OpeningDate { get; set; }

        public bool AccountStatus { get; set; }
        public int BranchId { get; set; }//fk
        public Branch? branch { get; set; }//nav
        public ICollection<CustomerAccount> CustomerAccounts
        { get; set; } = new List<CustomerAccount>();

        public ICollection<Transaction> Transactions
        { get; set; } = new List<Transaction>();
    }
}
