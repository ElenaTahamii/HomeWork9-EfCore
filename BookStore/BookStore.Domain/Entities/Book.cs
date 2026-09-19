using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class Book
    {
        public Guid BookId { get; private set; }
        public int Quantity { get; private set; }
        public string Title { get; private set; }
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; }
        public Guid AuthorId { get; private set; }
        public Author Author { get; private set; }
        public string ISBN { get; private set; }
        public decimal Price { get; private set; }
        private Book()
        {

        }
        public static Book Create(string title, Guid categoryid, Guid authorId, string isbn, decimal price, int quantity)
        {
            return new Book
            {
                BookId = Guid.NewGuid(),
                Quantity = quantity,
                AuthorId = authorId,
                Title = title,
                ISBN = isbn,
                CategoryId = categoryid,
                Price = price
            };

        }
        public void IncreaseQuantity(int count=1)
        {
            Quantity += count;
        }
        public void UpdateInfo(decimal newPrice, int newQuantity)
        {
            if (newPrice < 0) 
                throw new ArgumentException("Price cannot be negative", nameof(newPrice));

            if (newQuantity < 0 )  
                throw new ArgumentException("Quantity cannot be negative",nameof(newQuantity));

            Price = newPrice;
            Quantity = newQuantity;
        }
    }
}
