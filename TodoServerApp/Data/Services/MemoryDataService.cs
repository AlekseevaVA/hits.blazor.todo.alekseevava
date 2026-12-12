using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MemoryDataService : IDataService
    {
        public Task<IEnumerable<Group>> GetGroupsAsync() => Task.FromResult(Enumerable.Empty<Group>());
        public Task SaveGroupAsync(Group group) => Task.CompletedTask;
        public Task<IEnumerable<Student>> GetStudentsAsync() => Task.FromResult(Enumerable.Empty<Student>());
        public Task SaveStudentAsync(Student student) => Task.CompletedTask;
        public Task<IEnumerable<Course>> GetCoursesAsync() => Task.FromResult(Enumerable.Empty<Course>());
        public Task SaveCourseAsync(Course course) => Task.CompletedTask;
        public Task<IEnumerable<Grade>> GetGradesAsync() => Task.FromResult(Enumerable.Empty<Grade>());
        public Task SaveGradeAsync(Grade grade) => Task.CompletedTask;
        public Task DeleteGradeAsync(int id) => Task.CompletedTask;
        public Task DeleteStudentAsync(int id) => Task.CompletedTask;                                                                               
        public Task DeleteGroupAsync(int id) => Task.CompletedTask;
        public Task DeleteCourseAsync(int id) => Task.CompletedTask;

    }
}
