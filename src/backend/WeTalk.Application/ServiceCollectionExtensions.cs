using Microsoft.Extensions.DependencyInjection;

namespace WeTalk.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services;
}
