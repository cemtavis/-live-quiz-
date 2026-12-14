namespace live_quiz.Features.Soru;

public static class SoruFeatureExtensions
{
    public static IServiceCollection AddSoruFeature(this IServiceCollection services)
    {
        services.AddScoped<ISoruRepository, SoruRepository>();
        services.AddScoped<ISoruServis, SoruServis>();
        return services;
    }
}
