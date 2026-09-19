
using BookStore.Application.DTOs;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
namespace BookStore.Infrastructure.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        private BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                BookId = book.BookId,
                Quantity = book.Quantity,
                Title = book.Title,
                ISBN = book.ISBN,
                Price = book.Price,
                AuthorFullName = book.Author != null ? $"{book.Author.FirstName} {book.Author.LastName}" : "Unknown",
                CategoryName = book.Category?.Name ?? "Uncategorized"
            };            
        }
        public async Task<bool> AddAsync(AddBookRequest request)
        {
            if (request.CategoryId == Guid.Empty)
                throw new ArgumentException("CategoryId is not valid ");
            if (request.AuthorId == Guid.Empty)
                throw new ArgumentException("AuthorId is not valid");


            var book = Book.Create(
                request.Title.Trim(),
                request.CategoryId,
                request.AuthorId,
                request.ISBN.Trim(),
                request.Price,
                request.Quantity);
             return await _bookRepository.AddAsync(book);
        }
        public async Task<bool> UpdateAsync( Guid id,UpdateBookRequest request)
        {
            var book=await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return false;
            }
            book.UpdateInfo(request.Price, request.Quantity);
            return await _bookRepository.UpdateAsync(book);
        }
        public async Task<bool> DeleteByIdAsync(Guid id)
        {           
            return await _bookRepository.DeleteByIdAsync(id);
        }
        public async Task<BookDto?> GetByIdAsync(Guid id)
        {
          var book= await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return null;
            }
            return MapToDto(book);
        }   
        public async Task<List<string>> GetBookTitlesAsync()
        {
            return await _bookRepository.GetBookTitlesAsync();
        }
        public async Task<List<BookDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
          var books=await _bookRepository.GetPagedAsync(pageNumber, pageSize);
            return books.Select(MapToDto).ToList();
        }
    }

}
