using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public virtual DbSet<Group> Groups { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

           
            var groups = new List<Group>
            {
                new() { Id = 1, Name = "ИТ-21" },
                new() { Id = 2, Name = "ИТ-22" },
                new() { Id = 3, Name = "ИТ-23" }
            };
            builder.Entity<Group>().HasData(groups);

            
            string[][] namesByGroup =
            [
                [
                    "Алексеева Варя", "Белов Артем", "Васильева Дарья", "Громов Максим", "Давыдова Алиса",
                    "Егоров Никита", "Жукова Полина", "Зайцев Кирилл", "Иванов Иван", "Козлова Софья",
                    "Лебедев Дмитрий", "Морозова Виктория", "Новиков Егор", "Орлова Мария", "Павлов Александр"
                ],
                [
                    "Абрамова Ксения", "Борисов Илья", "Волкова Екатерина", "Голубев Роман", "Денисова Анна",
                    "Ершов Тимофей", "Захарова Валерия", "Ильин Андрей", "Карпова Елизавета", "Логинов Михаил",
                    "Макарова Алина", "Николаев Денис", "Осипова Вероника", "Петров Пётр", "Романова Юлия"
                ],
                [
                    "Андреев Сергей", "Быкова Татьяна", "Виноградов Павел", "Григорьева Ольга", "Дмитриев Алексей",
                    "Ефимова Наталья", "Зуев Владимир", "Исаева Анастасия", "Калинин Степан", "Лазарева Кристина",
                    "Мельников Константин", "Нестерова Елена", "Овчинников Владислав", "Полякова Ирина", "Соколов Глеб"
                ]
            ];

            var students = new List<Student>();
            int studentId = 1;
            for (int gIdx = 0; gIdx < 3; gIdx++)
            {
                for (int sIdx = 0; sIdx < 15; sIdx++)
                {
                    students.Add(new Student
                    {
                        Id = studentId++,
                        FullName = namesByGroup[gIdx][sIdx],
                        GroupId = gIdx + 1
                    });
                }
            }
            builder.Entity<Student>().HasData(students);

            
            var courses = new List<Course>
            {
                new() { Id = 1, Title = "Программирование на C#" },
                new() { Id = 2, Title = "Базы данных" },
                new() { Id = 3, Title = "Веб-разработка (Blazor)" }
            };
            builder.Entity<Course>().HasData(courses);

            
            string[][] worksByCourse =
            [
                ["Лаб. 1", "Лаб. 2", "Лаб. 3", "Тест"],
                ["Лаб. 1", "Лаб. 2", "Практика", "Зачёт"],
                ["Лаб. 1", "Лаб. 2", "Макет", "Проект"]
            ];

            var grades = new List<Grade>();
            int gradeId = 1;
            var baseDate = new DateTime(2026, 9, 10);

            for (int cIdx = 0; cIdx < 3; cIdx++)
            {
                int courseId = cIdx + 1;
                for (int wIdx = 0; wIdx < 4; wIdx++)
                {
                    string workTitle = worksByCourse[cIdx][wIdx];
                    DateTime workDate = baseDate.AddDays(wIdx * 14);

                    foreach (var st in students)
                    {

                        int score = 10 + ((st.Id * 3 + wIdx * 5 + courseId * 2) % 8);
                        grades.Add(new Grade
                        {
                            Id = gradeId++,
                            StudentId = st.Id,
                            CourseId = courseId,
                            Comment = workTitle,
                            Score = score,
                            Date = workDate
                        });
                    }
                }
            }
            builder.Entity<Grade>().HasData(grades);
        }
    }
}