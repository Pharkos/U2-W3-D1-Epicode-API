using System.ComponentModel.DataAnnotations;

namespace U2_W3_D1_Epicode_API.Models.Entity
{
    public class Student
    {
        [Key]
        [Required]
        public Guid Id {  get; set; }

        

        public string Email { get; set; }   

        public Guid StudentId { get; set; }
        public StudentProfile StudentProfile { get; set; }


    }
}
