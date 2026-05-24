using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Features.Auth.Commands.Register;

namespace TaskFlow.Application
{
    public static class ApplicationServicesRegister
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(ApplicationServicesRegister).Assembly));
            services.AddValidatorsFromAssemblies(new[]
               {
                   typeof(ApplicationServicesRegister).Assembly
               });

            services.AddValidatorsFromAssemblyContaining<RegisterCommandValidator>();

            services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>)
            );
            return services;
        }
    }
}
