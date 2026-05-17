using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LibraryWepApi.Models
{
    [Table("books")]
    
    public class BooksModels
    {
      
        [Key] // Primary Key
      
        [Column("id")]
        public int Id { get; set; }


        [Required] // NOT NULL
        [MaxLength(100)]
        [Column("author")]
        public string Author { get; set; }


        [Required]
        [MaxLength(200)]
        [Column("name")]
        public string Name { get; set; }


        [Required]
        [MaxLength(200)]
        [Column("printed_publication")]
        public string PrintedPublication { get; set; }


        [Column("about")]
        public string ?About { get; set; } 


        [Required]
        [Column("created_date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;


        [Required]
        [Column("case")]
        public string Case { get; set; }


        [Required]
        [Column("shelf")]
        public string Shelf { get; set; }


        [Required]
        [Column("genre")]
        public string Genre { get; set; }


       
        [Column("state")]
        public BooksState? State { get; set; } = BooksState.verilmedi;

    }
    public enum BooksState 
    {
        verildi,
        verilmedi,

    }
}
