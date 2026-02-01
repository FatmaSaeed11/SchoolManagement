using SchoolManagement.Core.Features.Students.Commands.Models;
using SchoolManagement.Data.Entities;

namespace SchoolManagement.Core.Mapping.Students
{
    public partial class StudentProfile
    {
        public void EditStudentCommandMapping()
        {
            CreateMap<EditStudentCommand, Student>()
               .ForMember(dest => dest.DID, opt => opt.MapFrom(src => src.DepartmentId))
               .ForMember(dest => dest.StudID, opt => opt.MapFrom(src => src.Id))
               .ForMember(src => src.NameAr, opt => opt.MapFrom(dest => dest.NameAr))
               .ForMember(src => src.NameEn, opt => opt.MapFrom(dest => dest.NameEn));
        }
    }
}
