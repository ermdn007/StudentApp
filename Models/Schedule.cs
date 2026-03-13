using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public enum Days { Pazartesi, Salı, Çarşamba, Perşembe, Cuma, Cumartesi, Pazar }

    public class Schedule
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; }

        [Required]
        [Display(Name = "Gün")]
        public Days Day { get; set; }

        [Required]
        [Display(Name = "Başlangıç Saati")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Display(Name = "Derslik / Link")]
        public string Location { get; set; }

        // Kullanıcı İlişkisi
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
