using System.ComponentModel.DataAnnotations;

namespace U2_W3_D1_Epicode_API.Models.Entity
{
    public class Student
    {
        [Key]
        [Required]
        public Guid Id {  get; set; }

        [Required]
        public string Name { get; set; }

        [Required]  
        public string Surname { get; set; }

        public string Email { get; set; }   
    }
}
