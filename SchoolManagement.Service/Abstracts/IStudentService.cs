using SchoolManagement.Data.Entities;
using SchoolManagement.Data.Helpers;

namespace SchoolManagement.Service.Abstracts
{
    public interface IStudentService
    {
        public Task<List<Student>> GetAllStudentsAsync();
        public Task<Student> GetStudentByIDWithIncludeAsync(int id);
        public Task<Student> GetByIDAsync(int id);
        public Task<String> AddAsync(Student student);
        public Task<bool> IsNameArExists(string nameAr);
        public Task<bool> IsNameArExistsExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(Student student);
        public Task<string> DeleteAsync(Student student);
        public IQueryable<Student> GetStudentsQueryable();
        public IQueryable<Student> FilterStudentPaginatedQuerable(StudentOrderingEnum orderingEnum, string search);
        public Task<bool> IsNameEnExists(string nameEn);
        public Task<bool> IsNameEnExistsExcludeSelf(string nameEn, int id);


    }
}
