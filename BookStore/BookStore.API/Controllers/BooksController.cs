using BookStore.Application.DTOs;
using BookStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BooksController:ControllerBase
    {
         private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpPost]
        
        public async Task<IActionResult> AddBookAsync(AddBookRequest request)
        {
            var result = await _bookService.AddAsync(request);            
            if (result)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        //dependency injection
        [HttpPut("{id:guid}")]
         public async Task<IActionResult> UpdateBook(Guid id,[FromBody]UpdateBookRequest request)
        {
             var result= await _bookService.UpdateAsync(id,request);
            if (!result) 
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpDelete("{id:guid}")]
       public async Task<IActionResult> DeleteBook(Guid id)
        {
            var result = await _bookService.DeleteByIdAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetBook(Guid id)
        {         
        var result=await _bookService.GetByIdAsync(id);
             if(result==null)
            {
                return NotFound();
            }
            return Ok(result);                  
        }
        [HttpGet("titles")]
        public async Task<IActionResult>GetBookTitleAsync()
        {
            List<string> titles = await _bookService.GetBookTitlesAsync();
            return Ok(titles);
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedAsync([FromQuery]int pageNumber,[FromQuery] int pageSize)
        {         
        List<BookDto> books=await _bookService.GetPagedAsync(pageNumber, pageSize);
            return Ok(books);
        
        }
    }
}
