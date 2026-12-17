namespace SFA.DAS.ProviderCommitments.Web.Extensions;

public static class SecurityHeadersExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app, string cdnUrl, bool isDevelopment)
    {
        if (!isDevelopment)
        {
            app.UseHsts(options => options.MaxAge(365).IncludeSubdomains());
        }

        // The shared layout loads scripts, styles, fonts and images from the current environment's CDN.
        string[] cdn = Uri.TryCreate(cdnUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
            ? [uri.GetLeftPart(UriPartial.Authority)]
            : [];

        app.UseCsp(policy => policy
            .DefaultSources(s => s.Self())
            .BaseUris(s => s.Self())
            .ObjectSources(s => s.None())
            .FrameAncestors(s => s.None())
            // The shared layout and learner filters use inline scripts, styles and event handlers.
            .ScriptSources(s => s.Self().UnsafeInline().CustomSources([.. cdn,
                "https://cdnjs.cloudflare.com", "https://*.googletagmanager.com", "https://*.google-analytics.com",
                "https://*.zdassets.com", "https://*.zendesk.com", "https://*.rcrsv.io"]))
            .StyleSources(s => s.Self().UnsafeInline().CustomSources([.. cdn, "https://*.zdassets.com", "https://*.zendesk.com"]))
            .FontSources(s => s.Self().CustomSources([.. cdn, "data:", "https://*.zdassets.com"]))
            .ImageSources(s => s.Self().CustomSources([.. cdn, "data:", "https://*.googletagmanager.com",
                "https://*.google-analytics.com", "https://*.zdassets.com", "https://*.zendesk.com", "https://*.zopim.io"]))
            .ConnectSources(s => s.Self().CustomSources("https://*.google-analytics.com", "https://*.analytics.google.com",
                "https://*.googletagmanager.com", "https://*.zdassets.com", "https://*.zendesk.com", "wss://*.zendesk.com",
                "wss://*.zopim.com", "https://*.rcrsv.io", "wss://*.rcrsv.io"))
            .FrameSources(s => s.Self().CustomSources("https://www.googletagmanager.com", "https://*.zendesk.com",
                "https://*.zdassets.com", "https://*.rcrsv.io")));

        app.UseXContentTypeOptions();
        app.UseReferrerPolicy(options => options.NoReferrer());

        return app.Use((context, next) =>
        {
            context.Response.Headers.XFrameOptions = "DENY";
            context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            return next(context);
        });
    }
}
