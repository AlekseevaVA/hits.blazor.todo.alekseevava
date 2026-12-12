using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Group
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название группы")]
        public string Name { get; set; } = string.Empty;
    }
}