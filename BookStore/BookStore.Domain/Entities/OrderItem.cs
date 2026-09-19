using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class OrderItem
    {
        public Guid OrderId { get; private set; }
        public Book Book { get; private set; }
        public int Quantity { get; private set; }
        public Guid BookId { get; private set; }
        public decimal Price { get; private set; }




        private OrderItem() { }

        public static OrderItem Create(decimal price, int quantity, Guid bookId, Guid orderId)
        {
            return new OrderItem
            {
                OrderId = orderId,
                BookId = bookId,
                Price = price,
                Quantity = quantity,

            };

        }
    }
}
