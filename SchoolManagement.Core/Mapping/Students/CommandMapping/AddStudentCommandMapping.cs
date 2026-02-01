using SchoolManagement.Core.Features.Students.Commands.Models;
using SchoolManagement.Data.Entities;

namespace SchoolManagement.Core.Mapping.Students
{
    public partial class StudentProfile
    {
        public void AddStudentCommandMapping()
        {
            CreateMap<AddStudentCommand, Student>()
               .ForMember(src => src.DID, opt => opt.MapFrom(dest => dest.DepartmentId))
               .ForMember(src => src.NameAr, opt => opt.MapFrom(dest => dest.NameAr))
               .ForMember(src => src.NameEn, opt => opt.MapFrom(dest => dest.NameEn));
        }
    }
}
