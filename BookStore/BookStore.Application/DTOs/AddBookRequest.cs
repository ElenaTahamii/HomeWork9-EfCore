using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Application.DTOs
{
    public record AddBookRequest
    {
        public string Title { get; init; } = "";
        public Guid CategoryId { get; init; }
        public Guid AuthorId { get; init; }
        public string ISBN { get; init; } = "";
        public decimal Price { get; init; }
        public int Quantity { get; init; }
    }
}