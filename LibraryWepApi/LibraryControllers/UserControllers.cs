using LibraryWepApi.Data;
using LibraryWepApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace LibraryWepApi.LibraryControllers
{
    [Route("api/[Controller]")]
    [Controller]
    public class UserControllers : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public UserControllers(LibraryDbContext context)
        {
            _context = context;
        }

        public class LoginRequest
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        //Bütün user tablosunu getirmek için GET metodu. 
        [HttpGet]
        public async Task<ActionResult<UsersModels>> GetAll() // LibraryDbContext -> LibraryModels oldu
        {


            var users = await _context.users.ToListAsync();

            return Ok(users);

        }


        [HttpGet("filter")]
        public async Task<ActionResult<UsersModels>> GetFilter() // LibraryDbContext -> LibraryModels oldu
        {
            var filterUsers = _context.users
             .Where(u => u.Role == 0)
             .ToList();
            return Ok(filterUsers);
        }


            // Belirli bir ID'ye sahip kullanıcıyı getirmek için GET metodu.
            [HttpGet("{id}")]
        public async Task<ActionResult<UsersModels>> GetById(int id) // LibraryDbContext -> LibraryModels oldu
        {
             
            var user = await _context.users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = $"ID {id} olan kullanıcı bulunamadı." });
            return Ok(user);
        }



        // Yeni bir kullanıcı eklemek için POST metodunu kullanıyoruz. Kullanıcı bilgileri isteğin gövdesinde (body) JSON formatında gönderilir.
        [HttpPost]
        public async Task<ActionResult<UsersModels>> Create([FromBody] UsersModels user) // LibraryDbContext -> LibraryModels oldu
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Model sınıfında CreatedDate zaten default DateTime.Now, istersen burada tekrar set edebilirsin.


            _context.users.Add(user);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }


        //Login için post metodu kullanılır
        [HttpPost("login")] 
        public IActionResult Login([FromBody] LoginRequest loginDto)
        {
            // 1. Kullanıcıyı veri tabanında ara
            var user = _context.users.FirstOrDefault(u => u.UserName == loginDto.Username);

            // 2. Kullanıcı var mı ve şifre doğru mu kontrol et (Şifre hash kontrolü önerilir)
            if (user == null || user.Password != loginDto.Password)
            {
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");
            }

            // 3. Giriş başarılı; burada genellikle bir JWT token oluşturulur
            // Şimdilik basit bir başarı mesajı dönüyoruz
            return Ok(new
            {
                Message = "Giriş başarılı",
                UserId = user.Id,
                Username = user.UserName
            });
        }


        //İd ile kullanıcı güncellemek için PUT metodunu kullanıyoruz. Kullanıcı bilgileri isteğin gövdesinde (body) JSON formatında gönderilir.
        [HttpPut("{id}")]
        public async Task<ActionResult<UsersModels>> Update(int id, [FromBody] UsersModels user)
        {
            if (id != user.Id)
                return BadRequest(new { message = "ID uyuşmuyor." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _context.users.FindAsync(id);

            if (existingUser == null)
                return NotFound(new { message = $"ID {id} olan kullanıcı bulunamadı." });

            existingUser.FullName = user.FullName; 
            existingUser.Email = user.Email;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.Password = user.Password;
            existingUser.Role = user.Role;

            await _context.SaveChangesAsync();

            return NoContent();
        }



        // İd ile kullanıcı silmek için DELETE metodunu kullanıyoruz.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.users.FindAsync(id);

            if (user == null)
                return NotFound(new { message = $"ID {id} olan kullanıcı bulunamadı." });

            _context.users.Remove(user);

            await _context.SaveChangesAsync();

            return NoContent();
        }



        // Kullanıcıları ID, email veya telefon numarasına göre aramak için GET metodunu kullanıyoruz. Arama kriterleri sorgu parametreleri olarak sağlanır.
        [HttpGet("search")]

        //Task<...>  asenkron 

        public async Task<ActionResult<IEnumerable<UsersModels>>> Search( // LibraryDbContext -> LibraryModels oldu

                //[FromQuery]  → URL'den    → /search?id=5
                //[FromBody]   → Body'den   → JSON içinden
                //[FromRoute]  → URL yolundan → /search/5

            [FromQuery] int? id, 
            [FromQuery] string? email,
            [FromQuery] string? phoneNumber
            )
        {

            
            var query = _context.users.AsQueryable(); // Hazırlandı, bekledi

            if (id.HasValue)
                query = query.Where(u => u.Id == id.Value); //filtre


            if (!string.IsNullOrEmpty(email))
                query = query.Where(u => u.Email!.Contains(email));


            if (!string.IsNullOrEmpty(phoneNumber))
                query = query.Where(u => u.PhoneNumber!.Contains(phoneNumber));


            var result = await query.ToListAsync(); //  veritabanına gitti

            return Ok(result);

        }



    }
}
