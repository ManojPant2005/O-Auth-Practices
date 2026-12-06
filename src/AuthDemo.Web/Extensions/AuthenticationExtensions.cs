namespace AuthDemo.Web.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddExternalLogins(
        this IServiceCollection services, IConfiguration configuration)
    {
        var clientId = configuration["Authentication:Google:ClientId"];
        var clientSecret = configuration["Authentication:Google:ClientSecret"];

        // Without credentials the app still works. The Google button just doesn't appear.
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            return services;

        services.AddAuthentication().AddGoogle(options =>
        {
            options.ClientId = clientId;
            options.ClientSecret = clientSecret;

            // Cancelling on Google's page (or any remote failure) would otherwise surface as a 500.
            options.Events.OnRemoteFailure = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("Authentication.Google");
                logger.LogWarning(context.Failure, "Google sign-in failed.");

                context.Response.Redirect("/Account/ExternalLoginFailed");
                context.HandleResponse();
                return Task.CompletedTask;
            };
        });

        return services;
    }
}