namespace live_quiz.Features.Quiz;

public static class QuizFeatureExtensions
{
    public static IServiceCollection AddQuizFeature(this IServiceCollection services)
    {
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizServis, QuizServis>();
        return services;
    }
}
