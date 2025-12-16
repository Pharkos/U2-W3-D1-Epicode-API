using System.ComponentModel.DataAnnotations;

namespace U2_W3_D1_Epicode_API.Models.Entity
{
    public class StudentProfile
    {
        [Key]

        [Required]
        public Guid Id { get; set; }

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        [Required]
        [MaxLength(16)]
        [MinLength(16)]
        public string FiscalCode { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid StudentId { get; set; }
        public Student Student { get; set; }
    }
}
