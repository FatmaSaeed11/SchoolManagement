using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data.Entities;
using SchoolManagement.Data.Helpers;
using SchoolManagement.Infrastructure.Abstracts;
using SchoolManagement.Service.Abstracts;

namespace SchoolManagement.Service.Implementations
{
    public class StudentService : IStudentService
    {
        #region Fields
        private readonly IStudentRepository _studentRepository;
        #endregion

        #region Constructors
        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }


        #endregion

        #region Handle Functions
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _studentRepository.GetStudentsListAsync();
        }
        public async Task<Student> GetStudentByIDWithIncludeAsync(int id)
        {
            // var student= _studentRepository.GetByIdAsync(id);
            var student = _studentRepository.GetTableNoTracking()
                                            .Include(x => x.Department)
                                            .Where(x => x.StudID.Equals(id))
                                            .FirstOrDefault();
            return student;
        }

        public async Task<string> AddAsync(Student student)
        {

            //then add new student
            await _studentRepository.AddAsync(student);
            return "Success";
        }

        public async Task<bool> IsNameArExists(string nameAr)
        {
            //check if the name is exist or not
            var student = _studentRepository.GetTableNoTracking()
                                            .Where(x => x.NameAr.Equals(nameAr))
                                            .FirstOrDefault();

            if (student == null) return false;
            return true;
        }

        public async Task<bool> IsNameArExistsExcludeSelf(string nameAr, int id)
        {
            //check if the name is exist or not
            var Student = await _studentRepository.GetTableNoTracking()
                                            .Where(x => x.NameAr.Equals(nameAr) & !x.StudID.Equals(id))
                                            .FirstOrDefaultAsync();

            if (Student == null) return false;
            return true;
        }

        public async Task<string> EditAsync(Student student)
        {
            await _studentRepository.UpdateAsync(student);
            return "Success";
        }

        public async Task<string> DeleteAsync(Student student)
        {
            var trans = _studentRepository.BeginTransaction();
            try
            {
                await _studentRepository.DeleteAsync(student);
                await trans.CommitAsync();
                return "Success";
            }
            catch
            {
                await trans.RollbackAsync();
                return "Failed";
            }

        }

        public Task<Student> GetByIDAsync(int id)
        {
            var student = _studentRepository.GetByIdAsync(id);
            return student;
        }

        public IQueryable<Student> GetStudentsQueryable()
        {
            return _studentRepository.GetTableNoTracking().Include(x => x.Department).AsQueryable();
        }

        public IQueryable<Student> FilterStudentPaginatedQuerable(StudentOrderingEnum orderingEnum, string search)
        {
            var querable = _studentRepository.GetTableNoTracking().Include(x => x.Department).AsQueryable();
            if (search != null)
            {
                querable = querable.Where(x => x.NameAr.Contains(search) || x.Address.Contains(search));
            }

            switch (orderingEnum)
            {
                case StudentOrderingEnum.StudID:
                    querable = querable.OrderBy(x => x.StudID);
                    break;
                case StudentOrderingEnum.Name:
                    querable = querable.OrderBy(x => x.NameAr);
                    break;
                case StudentOrderingEnum.Address:
                    querable = querable.OrderBy(x => x.Address);
                    break;
                case StudentOrderingEnum.DepartmentName:
                    querable = querable.OrderBy(x => x.Department.DNameAr);
                    break;
                default:
                    querable = querable.OrderBy(x => x.StudID);
                    break;
            }
            return querable;
        }

        public async Task<bool> IsNameEnExists(string nameEn)
        {
            //check if the name is exist or not
            var student = _studentRepository.GetTableNoTracking()
                                            .Where(x => x.NameEn.Equals(nameEn))
                                            .FirstOrDefault();

            if (student == null) return false;
            return true;
        }

        public async Task<bool> IsNameEnExistsExcludeSelf(string nameEn, int id)
        {
            //check if the name is exist or not
            var student = await _studentRepository.GetTableNoTracking()
                                            .Where(x => x.NameEn.Equals(nameEn) & !x.StudID.Equals(id))
                                            .FirstOrDefaultAsync();

            if (student == null) return false;
            return true;
        }
        #endregion
    }
}
