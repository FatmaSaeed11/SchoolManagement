using FluentValidation;
using SchoolManagement.Core.Features.Students.Commands.Models;
using SchoolManagement.Service.Abstracts;

namespace SchoolManagement.Core.Features.Students.Commands.Validators
{
    public class EditStudentValidator : AbstractValidator<EditStudentCommand>
    {
        #region Fields
        private readonly IStudentService _studentService;
        #endregion
        #region Constructors
        public EditStudentValidator(IStudentService studentService)
        {
            _studentService = studentService;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }
        #endregion

        #region Actions
        public void ApplyValidationRules()
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("Name Must not be Empty.")
                .NotNull().WithMessage("Name Must not be Null.")
                .MaximumLength(10).WithMessage("MAX length is 10.");


            RuleFor(x => x.Address)
               .NotEmpty().WithMessage("{PropertyName} Must not be Empty.")
               .NotNull().WithMessage("{PropertyValue} Must not be Null.")
               .MaximumLength(10).WithMessage("{PropertyName} length is 10.");
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(x => x.NameAr)
                .MustAsync(async (model, Key, CancellationToken) => !(await _studentService.IsNameArExistsExcludeSelf(Key, model.Id)))
                .WithMessage("Student Name already exists.");
            RuleFor(x => x.NameEn)
                .MustAsync(async (model, Key, CancellationToken) => !(await _studentService.IsNameEnExistsExcludeSelf(Key, model.Id)))
                .WithMessage("Student Name already exists.");
        }
        #endregion
    }
}
