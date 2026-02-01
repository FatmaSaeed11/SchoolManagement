using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolManagement.Core.Bases;
using SchoolManagement.Core.Features.Students.Commands.Models;
using SchoolManagement.Core.Resources;
using SchoolManagement.Data.Entities;
using SchoolManagement.Service.Abstracts;

namespace SchoolManagement.Core.Features.Students.Commands.Handlers
{
    public class StudentCommandHandler : ResponseHandler,
                                                  IRequestHandler<AddStudentCommand, Response<string>>,
                                                  IRequestHandler<EditStudentCommand, Response<string>>,
                                                  IRequestHandler<DeleteStudentCommand, Response<string>>
    {
        #region fields
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _localizer;
        #endregion

        #region constructors
        public StudentCommandHandler(IStudentService studentService,
                                     IMapper mapper,
                                     IStringLocalizer<SharedResources> localizer)
            : base(localizer)
        {
            _studentService = studentService;
            _mapper = mapper;
            _localizer = localizer;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            //mapping between student and request
            var studentMapper = _mapper.Map<Student>(request);
            //add
            var result = await _studentService.AddAsync(studentMapper);
            //return response
            if (result == "Success") return Created("");
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(EditStudentCommand request, CancellationToken cancellationToken)
        {
            //check if id exists or not
            var student = await _studentService.GetByIDAsync(request.Id);
            //return notfound
            if (student == null) return NotFound<string>("Student is Not Found");
            //mapping between request and student
            var studentMapper = _mapper.Map(request, student);
            //call service that make edit
            var result = await _studentService.EditAsync(studentMapper);
            //return response
            if (result == "Success") return Success($"Edited Successfully {studentMapper.StudID}");
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            //check if id exists or not
            var student = await _studentService.GetByIDAsync(request.Id);
            //return notfound
            if (student == null) return NotFound<string>("Student is Not Found");

            //call service that make delete
            var result = await _studentService.DeleteAsync(student);
            if (result == "Success") return Deleted<string>($"Edited Successfully {request.Id}");
            else return BadRequest<string>();
        }
        #endregion
    }
}
