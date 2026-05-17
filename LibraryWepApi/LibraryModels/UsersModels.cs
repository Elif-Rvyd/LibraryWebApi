using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWepApi.Models
{
    [Table("users")]
    public class UsersModels
    {
        [Key]
      
        public int? Id { get; set; }

       
        [StringLength(100)]
        [Column("full_name")]
        public string FullName { get; set; }
        
        [StringLength(100)]
        [Column("user_name")]
        public string? UserName { get; set; }

        [StringLength(100)]
        [Column("email")]
        public string Email { get; set; }

        [StringLength(11)]
        [Column("phone_number")]
        public string PhoneNumber { get; set; }

    
        [StringLength(255)]
        [Column("password")]
        public string? Password { get; set; }

        [Column("role")]
        public UserRole ? Role { get; set; } = UserRole.Member; 

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        
    }

    public enum UserRole // Kullanıcı rollerini tanımlayan bir enum (sabit değerler kümesi) oluşturuyoruz. Bu, kullanıcıların hangi role sahip olduğunu belirtmek için kullanılır.
    {
        Member,
        Staff,
        Admin,
    }

}

