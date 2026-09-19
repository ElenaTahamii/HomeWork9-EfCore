//using System;
//using System.Collections.Generic;
//using System.Text;
namespace BookStore.Application.DTOs
{
    public record BookDto
    {
        public Guid BookId { get; init; }
        public int Quantity { get; init; }
        public string Title { get; init; }
        public string ISBN { get; init; }
        public decimal Price { get; init; }
        public string AuthorFullName { get; init; }
        public string CategoryName { get;  init; }
        public BookDto()
        { 
        }

    }
}
