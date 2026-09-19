using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class Order
    {
        public Guid OrderId { get; private set; }
        public StatusOrder StatusOrder { get; private set; }
        public decimal TotalPrice { get; private set; }
        public Customer Customer { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public List<OrderItem> OrderItems { get; private set; } = new();


        private Order()
        {

        }

        public static Order Create(DateTime createDate, decimal totalPrice, Guid customerId)
        {
            return new Order()
            {
                TotalPrice = totalPrice,
                CreatedDate = createDate,
                OrderId = Guid.NewGuid(),
                CustomerId = customerId,
                StatusOrder = StatusOrder.pending,
            };
        }
    }
}
