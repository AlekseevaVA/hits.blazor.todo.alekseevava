using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название курса")]
        public string Title { get; set; } = string.Empty;
    }
}