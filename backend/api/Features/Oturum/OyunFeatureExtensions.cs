namespace live_quiz.Features.Oturum;

public static class OyunFeatureExtensions
{
    public static IServiceCollection AddOyunFeature(this IServiceCollection services)
    {
        services.AddScoped<IOyunRepository, OyunRepository>();
        services.AddScoped<IOyunServis, OyunServis>();
        return services;
    }
}
