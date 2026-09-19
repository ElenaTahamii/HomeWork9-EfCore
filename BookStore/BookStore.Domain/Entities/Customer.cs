using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class Customer
    {
        public string Name { get; private set; }
        public string Address { get; private set; }
        public Guid CustomerID { get; private set; }
        public string EMailAddress { get; private set; }
        public string PhoneNumber { get; private set; }
        public List<Order> Orders { get; private set; } = new();
        private Customer()
        {

        }
        public static Customer Create(string name, string address, string emailAddress, string phoneNumber)
        {
            return new Customer()
            {
                CustomerID = Guid.NewGuid(),
                Name = name,
                EMailAddress = emailAddress,
                PhoneNumber = phoneNumber,
                Address = address,


            };
        }
    }
}
