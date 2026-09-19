using System;
using System.Collections.Generic;
using System.Text;
using BookStore.Domain.Entities;

namespace BookStore.Application.Interfaces
{
    public interface IBookRepository
    {

        public Task<Book?> GetByIdAsync(Guid id);
        public Task<bool> AddAsync(Book book);
        public Task<bool> DeleteByIdAsync(Guid id);
        public Task<bool> UpdateAsync(Book book);
        public Task<List<string>> GetBookTitlesAsync();
        public Task<List<Book>> GetPagedAsync(int pageNumber, int pageSize);

    }
}
