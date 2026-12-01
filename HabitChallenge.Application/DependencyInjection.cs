using System.Reflection;
using FluentValidation;
using HabitChallenge.Application.Challenges;
using HabitChallenge.Application.Common.Behaviours;
using Microsoft.Extensions.DependencyInjection;

namespace HabitChallenge.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly())
                    .AddOpenBehavior(typeof(ValidationBehavior<,>)))
            .AddAutoMapper(typeof(ChallengeMappingProfile))
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    }
}