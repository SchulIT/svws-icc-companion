using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SvwsIccCompanion.Http
{
    public class LogRequestHandler : DelegatingHandler
    {
        private readonly string directory;

        public LogRequestHandler(HttpMessageHandler inner, string directory)
           : base(inner)
        {
            this.directory = directory;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var content = new StringBuilder();

            content.AppendLine("# Request");
            content.AppendLine(request.ToString());

            if (request.Content != null)
            {
                content.AppendLine(await request.Content.ReadAsStringAsync());
            }

            content.AppendLine();

            await WriteContentAsync(content, request);

            var response = await base.SendAsync(request, cancellationToken);

            content.AppendLine("# Response");
            content.AppendLine(response.ToString());
            if (response.Content != null)
            {
                content.AppendLine(await response.Content.ReadAsStringAsync());
            }

            await WriteContentAsync(content, request);

            return response;
        }

        private async Task WriteContentAsync(StringBuilder builder, HttpRequestMessage request)
        {
            try
            {
                if (!Directory.Exists(directory))
                {
                    return;
                }
                var filename = GetFileFromRequest(request);
                var path = Path.Combine(directory, filename);

                using var writer = new StreamWriter(path);
                await writer.WriteAsync(builder.ToString());
            }
            catch { }
        }

        private string GetFileFromRequest(HttpRequestMessage request)
        {
            return request.RequestUri.ToString()
                .Replace('/', '-')
                .Replace('.', '_')
                .Replace(':', '_');
        }
    }
}
