using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО студента")]
        public string FullName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Выберите группу")]
        public int GroupId { get; set; }
        public Group? Group { get; set; }
    }
}