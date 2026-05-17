using LibraryWepApi.Data;
using LibraryWepApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace LibraryWepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public LibraryController(LibraryDbContext context)
        {
            _context = context;
        }


        // GET: api/Library
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BooksModels>>> GetAll() // LibraryDbContext -> LibraryModels oldu
        {
            var books = await _context.books
            .AsNoTracking() 
            .ToListAsync();

            return Ok(books);
        }


        // GET: api/Library/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BooksModels>> GetById(int id) // LibraryDbContext -> LibraryModels 
        {
            var book = await _context.books.FindAsync(id);

            if (book == null)
                return NotFound(new { message = $"ID {id} olan kitap bulunamadı." });

            return Ok(book);
        }


        // POST: api/Library
        [HttpPost]// Adds a new book to the database.The book details are sent in JSON format in the request body.
        public async Task<ActionResult<BooksModels>> Create([FromBody] BooksModels book) // LibraryDbContext -> LibraryModels oldu
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Model sınıfında CreatedDate zaten default DateTime.Now, istersen burada tekrar set edebilirsin.

            _context.books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }



        // PUT: api/Library/5
        [HttpPut("{id}")] // We use the PUT method for the update operation.
        public async Task<IActionResult> Update(int id, [FromBody] BooksModels book) 
        {
            if (id != book.Id)
                return BadRequest(new { message = "ID uyuşmuyor." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingBook = await _context.books.FindAsync(id);
            if (existingBook == null)

                return NotFound(new { message = $"ID : {id} olan kitap bulunamadı." });

            existingBook.Author = book.Author;
            existingBook.Name = book.Name;
            existingBook.PrintedPublication = book.PrintedPublication;
            existingBook.About = book.About;
            existingBook.CreatedDate = book.CreatedDate;
            existingBook.Case = book.Case;
            existingBook.Shelf = book.Shelf;
            existingBook.State = book.State;

            // existingBook.due_date = library.due_date; 

            await _context.SaveChangesAsync();

            return NoContent();
        }


        // DELETE: api/Library/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.books.FindAsync(id);

            if (book == null)
                return NotFound(new { message = $"ID {id} olan kitap bulunamadı." });

            _context.books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Library/search?author=Orhan
        [HttpGet("filter/search")]
        public async Task<ActionResult<IEnumerable<BooksModels>>> Search(// LibraryDbContext -> LibraryModels 
            [FromQuery] string? Author,
            [FromQuery] string? BookName,
            [FromQuery] string? BookGenre
            )
        {
            var query = _context.books.AsQueryable();

            if (!string.IsNullOrEmpty(Author))
                query = query.Where(b => b.Author!.Contains(Author));

            if (!string.IsNullOrEmpty(BookName))
                query = query.Where(b => b.Name!.Contains(BookName));

            if (!string.IsNullOrEmpty(BookGenre))
                query = query.Where(b => b.Genre!.Contains(BookGenre));
            var result = await query.ToListAsync();
            return Ok(result);
        }
    }
}