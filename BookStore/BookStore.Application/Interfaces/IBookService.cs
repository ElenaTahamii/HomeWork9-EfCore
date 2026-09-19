
//using System;
//using System.Collections.Generic;
//using System.Text;
using BookStore.Application.DTOs;
namespace BookStore.Application.Interfaces
{
    public interface IBookService
    {
         Task<bool> AddAsync(AddBookRequest request);
         Task<bool> UpdateAsync(Guid id,UpdateBookRequest request);
         Task<bool> DeleteByIdAsync(Guid id);
         Task<BookDto?> GetByIdAsync(Guid id);       
         Task<List<string>> GetBookTitlesAsync();
         Task<List<BookDto>> GetPagedAsync(int pageNumber, int pageSize);

    }
}
