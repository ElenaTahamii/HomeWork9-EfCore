using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Infrastructure.Data;
//using System;
//using System.Collections.Generic;
//using System.Text;
using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;

namespace BookStore.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookStoreDbContext _context;
        public BookRepository(BookStoreDbContext context)
        {
            _context = context;
        }
        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _context.Books.Include(b => b.Author)
                   .Include(b => b.Category)
                   .FirstOrDefaultAsync(x => x.BookId == id);
        }
        public async Task<bool> AddAsync(Book book)
        {
            var existingBook = await _context.
                Books.FirstOrDefaultAsync(x => x.Title.ToLower() == book.Title.ToLower());
            if (existingBook != null)
            {
                existingBook.IncreaseQuantity(book.Quantity);

            }
            else
            {
                await _context.Books.AddAsync(book);
            }
            try
            {
                return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;

                Console.WriteLine($"[ERROR MESSAGE]: {ex.Message}");
                Console.WriteLine($"[DB ERROR]: {message}");
                Console.WriteLine($"[INNER EXCEPTION DETAILS]: {message}");

                return false;
            }
        }


        public async Task<bool> DeleteByIdAsync(Guid id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return false;
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(Book book)
        {
            bool exist = await _context.Books.AnyAsync(x => x.BookId == book.BookId);
            if (!exist)
            {
                return false;
            }
            else
            {
                _context.Books.Update(book);
            }
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<string>> GetBookTitlesAsync()
        {
            return await _context.Books.AsNoTracking()
                .Select(x => x.Title)
                .ToListAsync();
        }
        public async Task<List<Book>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _context.Books.AsNoTracking()
                 .Include(b => b.Author)
                 .Include(b => b.Category)
                .OrderBy(x => x.Title)
                 .Skip((pageNumber - 1) * pageSize)
                 .Take(pageSize)
                 .ToListAsync();
        }
    }
}
