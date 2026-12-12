namespace TodoServerApp.Data.Interfaces
{
    public interface IDataService
    {
        Task<IEnumerable<Group>> GetGroupsAsync();
        Task SaveGroupAsync(Group group);
        Task DeleteGroupAsync(int id);

        Task<IEnumerable<Student>> GetStudentsAsync();
        Task SaveStudentAsync(Student student);
        Task DeleteStudentAsync(int id);

        Task<IEnumerable<Course>> GetCoursesAsync();
        Task SaveCourseAsync(Course course);
        Task DeleteCourseAsync(int id);

        Task<IEnumerable<Grade>> GetGradesAsync();
        Task SaveGradeAsync(Grade grade);
        Task DeleteGradeAsync(int id);
    }
}
