using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAss3.Modals
{
    public class CustomerAccount
    {
        public string OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public string AccountStatus { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }
    }
}
