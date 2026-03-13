using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public class Grades
    {
        [Key] 
        public int Id { get; set; }

        [Required]
        [Display(Name = "Lecture Name")]
        public string CourseName { get; set; }

        [Range(0, 100)]
        public double Midterm { get; set; } 

        [Range(0, 100)]
        public double Final { get; set; }


        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public double Average => (Midterm * 0.4) + (Final * 0.6);
    }
}
