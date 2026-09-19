using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Application.DTOs
{
    public record UpdateBookRequest(decimal Price, int Quantity)
    {
      
    }
}
