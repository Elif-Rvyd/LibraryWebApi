using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWepApi.Models
{
    public class BorrowsModels
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Dış Anahtarlar (Foreign Keys)
        [Column ("user_id")]
        public int Userid { get; set; } // Kullanıcı ID'si, UsersModels tablosuna referans
        [Column("book_id")]
        public int Bookid { get; set; } // Kitap ID'si, BooksModels tablosuna referans

        [Required]
        [Column("borrow_date")]
        public DateTime BorrowDate { get; set; } = DateTime.Now;


        [Column("return_date")]
        public DateTime? ReturnDate { get; set; }

        // Navigation Properties 

        [ForeignKey("Userid")]
        [Column("user_id")]
        public virtual UsersModels? User { get; set; }// Kullanıcı bilgilerini içeren navigation property, bu bir nesne türüdür ve UsersModels tablosuna referans verir.

        [ForeignKey("Bookid")]
        [Column("book_id")] 
        public virtual BooksModels? Book { get; set; }
    }
}
