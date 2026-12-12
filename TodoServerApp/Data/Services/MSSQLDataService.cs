using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<Group>> GetGroupsAsync()
        {
            return await context.Groups.ToArrayAsync();
        }

        public async Task SaveGroupAsync(Group group)
        {
            await context.Groups.AddAsync(group);
            await context.SaveChangesAsync();
        }
        public async Task DeleteGroupAsync(int id)
        {
            var group = await context.Groups.FindAsync(id);
            if (group != null)
            {
                context.Groups.Remove(group);
                await context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Student>> GetStudentsAsync()
        {
            return await context.Students
                .Include(s => s.Group)
                .ToArrayAsync();
        }

        public async Task SaveStudentAsync(Student student)
        {
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetCoursesAsync()
        {
            return await context.Courses.ToArrayAsync();
        }

        public async Task SaveCourseAsync(Course course)
        {
            await context.Courses.AddAsync(course);
            await context.SaveChangesAsync();
        }
        public async Task DeleteCourseAsync(int id)
        {
            var course = await context.Courses.FindAsync(id);
            if (course != null)
            {
                context.Courses.Remove(course);
                await context.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<Grade>> GetGradesAsync()
        {
            return await context.Grades
                .Include(g => g.Student)
                    .ThenInclude(s => s!.Group)
                .Include(g => g.Course)
                .OrderByDescending(g => g.Date)
                .ToArrayAsync();
        }

        public async Task SaveGradeAsync(Grade grade)
        {
            if (grade.Id == 0)
            {
                grade.Date = DateTime.Now;
                await context.Grades.AddAsync(grade);
            }
            else
            {
                context.Grades.Update(grade);
            }
            await context.SaveChangesAsync();
        }

        public async Task DeleteGradeAsync(int id)
        {
            var grade = await context.Grades.FindAsync(id);
            if (grade != null)
            {
                context.Grades.Remove(grade);
                await context.SaveChangesAsync();
            }
        }
        public async Task DeleteStudentAsync(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student != null)
            {
                context.Students.Remove(student);
                await context.SaveChangesAsync();
            }
        }
    }
}