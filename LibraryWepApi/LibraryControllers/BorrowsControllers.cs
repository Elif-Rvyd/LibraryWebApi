using LibraryWepApi.Data;
using LibraryWepApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryWepApi.LibraryControllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class BorrowsControllers : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BorrowsControllers(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowsModels>>> GetAll()
        {
            var borrows = await _context.borrows.ToListAsync();
            return Ok(borrows);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowsModels>> GetById(int id)
        {
            var borrow = await _context.borrows.FindAsync(id);
            if (borrow == null)
                return NotFound(new { message = $"ID {id} olan ödünç alma kaydı bulunamadı." });
            return Ok(borrow);
        }


        [HttpPost]
        public async Task<ActionResult<BorrowsModels>> Create([FromBody] BorrowsModels borrow)
        {
            borrow.User = null;
            borrow.Book = null;

            _context.borrows.Add(borrow);
            await _context.SaveChangesAsync();

           
            var result = await _context.borrows
                .Include(b => b.User)
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == borrow.Id);

            return CreatedAtAction(nameof(GetById), new { id = borrow.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BorrowsModels borrow)
        {
           if(id!= borrow.Id)
           return BadRequest(new { message = "ID uyuşmuyor." });

           if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingBorrow = await _context.borrows.FindAsync(id);

            if (existingBorrow == null)
                return NotFound(new { message = $"ID {id} olan ödünç alma kaydı bulunamadı." });

            existingBorrow.Userid = borrow.Userid;
            existingBorrow.Bookid = borrow.Bookid;

            existingBorrow.BorrowDate = borrow.BorrowDate;
            existingBorrow.ReturnDate = borrow.ReturnDate;

            _context.Entry(existingBorrow).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent(); 
        }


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
        public async Task<ActionResult<IEnumerable<BorrowsModels>>> Search(// LibraryDbContext -> LibraryModels oldu
            [FromQuery] int? Userid,
            [FromQuery] int? Bookid
            )

        {
            var query = _context.borrows.AsQueryable();

            if (Userid.HasValue)
                query = query.Where(b => b.Userid == Userid.Value);

            if (Userid.HasValue)
                query = query.Where(b => b.Userid == Userid.Value);


            var result = await query.ToListAsync();
            return Ok(result);
        }
    }

}

