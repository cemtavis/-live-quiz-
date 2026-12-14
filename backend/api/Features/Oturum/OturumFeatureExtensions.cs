namespace live_quiz.Features.Oturum;

public static class OturumFeatureExtensions
{
    public static IServiceCollection AddOturumFeature(this IServiceCollection services)
    {
        services.AddScoped<IOturumRepository, OturumRepository>();
        services.AddScoped<IOturumServis, OturumServis>();
        return services;
    }
}
