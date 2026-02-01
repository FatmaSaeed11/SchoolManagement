using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Service.Abstracts;
using SchoolManagement.Service.Implementations;

namespace SchoolManagement.Service
{
    public static class ModuleServiceDependencies
    {
        public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
        {
            services.AddTransient<IStudentService, StudentService>();
            return services;
        }
    }
}
