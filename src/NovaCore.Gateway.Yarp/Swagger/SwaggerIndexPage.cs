using System.Net;

using NovaCore.Gateway.Yarp.Configuration;

namespace NovaCore.Gateway.Yarp.Swagger;

internal static class SwaggerIndexPage
{
    private const string _version = "5.11.0";

    /// <summary>
    /// Builds a page that lists the API documents of every enabled service that publishes one
    /// </summary>
    /// <param name="options">Gateway options</param>
    /// <returns>The html of the page</returns>
    internal static string Render(GatewayOptions options)
    {
        var entries = options.Services.Values
            .Where(x => x.Enabled && !string.IsNullOrWhiteSpace(x.SwaggerUrl))
            .OrderBy(x => x.Name)
            .Select(x => $"{{ url: '{x.Path.TrimEnd('/')}/{x.SwaggerUrl!.TrimStart('/')}', name: '{Escape(x.Name)}' }}");
        var urls = string.Join(",\n                    ", entries);

        return $$"""
            <!DOCTYPE html>
            <html>
            <head>
                <title>NovaCore API Gateway</title>
                <meta charset="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1" />
                <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@{{_version}}/swagger-ui.css" />
            </head>
            <body>
                <div id="swagger-ui"></div>
                <script src="https://unpkg.com/swagger-ui-dist@{{_version}}/swagger-ui-bundle.js" crossorigin></script>
                <script src="https://unpkg.com/swagger-ui-dist@{{_version}}/swagger-ui-standalone-preset.js" crossorigin></script>
                <script>
                    window.onload = () => {
                        window.ui = SwaggerUIBundle({
                            urls: [
                                {{urls}}
                            ],
                            dom_id: '#swagger-ui',
                            presets: [SwaggerUIBundle.presets.apis, SwaggerUIStandalonePreset],
                            layout: 'StandaloneLayout',
                            deepLinking: true
                        });
                    };
                </script>
            </body>
            </html>
            """;
    }

    private static string Escape(
        string text) => WebUtility.HtmlEncode(text).Replace("'", "\\'");
}
