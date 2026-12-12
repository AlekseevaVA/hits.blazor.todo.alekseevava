using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Grade
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Выберите студента")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Выберите курс")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        [Range(0, 100, ErrorMessage = "Баллы должны быть от 0 до 100")]
        public int Score { get; set; } = 0;

        public DateTime Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }
    }
}
