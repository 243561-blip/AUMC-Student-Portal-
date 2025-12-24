using System.ComponentModel.DataAnnotations;
namespace MyMvcApp.Models
{
    public class StudentInformation
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        [Range(1, 120)]
        public int Age { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public DateTime DOB { get; set; }
        [Required]
        public string CNIC { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public DateTime addmissionDate { get; set; }
    }
}