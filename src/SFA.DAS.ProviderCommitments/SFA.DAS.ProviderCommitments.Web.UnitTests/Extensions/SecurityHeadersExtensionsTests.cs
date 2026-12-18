using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using SFA.DAS.ProviderCommitments.Web.Extensions;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Extensions;

public class SecurityHeadersExtensionsTests
{
    [TestCase(200)]
    [TestCase(403)]
    public async Task Returns_security_headers_for_provider_pages(int statusCode)
    {
        using var host = await StartHost("https://das-pp-frnt-end.azureedge.net/assets", statusCode);
        using var client = host.GetTestClient();

        using var response = await client.GetAsync("https://approvals.example.org/12345678/unapproved/add/learners/select-multiple");

        ((int)response.StatusCode).Should().Be(statusCode);
        response.Headers.GetValues("Strict-Transport-Security").Should().Equal("max-age=31536000; includeSubDomains");
        response.Headers.GetValues("X-Frame-Options").Should().ContainSingle().Which.Should().BeEquivalentTo("DENY");
        response.Headers.GetValues("X-Content-Type-Options").Should().Equal("nosniff");
        response.Headers.GetValues("Referrer-Policy").Should().Equal("no-referrer");
        response.Headers.GetValues("Permissions-Policy").Should().Equal("camera=(), microphone=(), geolocation=()");

        var policy = response.Headers.GetValues("Content-Security-Policy").Should().ContainSingle().Which;
        policy.Should().Contain("default-src 'self'").And.Contain("frame-ancestors 'none'").And.Contain("object-src 'none'");
        policy.Should().NotContain("unsafe-eval").And.NotContain("https://*.azureedge.net");
        foreach (var directive in new[] { "script-src", "style-src", "font-src", "img-src" })
        {
            policy.Split(';', StringSplitOptions.TrimEntries)
                .Should().ContainSingle(rule => rule.StartsWith(directive, StringComparison.Ordinal) &&
                                              rule.Contains("https://das-pp-frnt-end.azureedge.net"));
        }
    }

    [TestCase("http", false)]
    [TestCase("https", true)]
    public async Task Skips_hsts_on_http_and_in_development(string scheme, bool isDevelopment)
    {
        using var host = await StartHost(null, StatusCodes.Status200OK, isDevelopment);
        using var client = host.GetTestClient();

        using var response = await client.GetAsync($"{scheme}://approvals.example.org/");

        response.Headers.Contains("Strict-Transport-Security").Should().BeFalse();
        var policy = response.Headers.GetValues("Content-Security-Policy").Should().ContainSingle().Which;
        policy.Should().Contain("script-src 'self'").And.NotContain("azureedge.net");
    }

    private static Task<IHost> StartHost(string cdn, int statusCode, bool isDevelopment = false) =>
        new HostBuilder().ConfigureWebHost(web => web.UseTestServer().Configure(app =>
        {
            app.UseSecurityHeaders(cdn, isDevelopment);
            app.Run(context =>
            {
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "text/html";
                return context.Response.WriteAsync("<html></html>");
            });
        })).StartAsync();
}
