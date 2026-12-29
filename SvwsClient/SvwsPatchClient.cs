using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using SchulIT.SvwsClient;

namespace SvwsClient;

public class SvwsPatchClient : SvwsRestClient
{
    private HttpClient httpClient;

    public SvwsPatchClient(string baseUrl, HttpClient httpClient) : base(baseUrl, httpClient)
    {
        this.httpClient = httpClient;
    }

    public Task PartialPatchSchuelerLeistungsdatenAsync(string schema, long id, PatchDocument<SchuelerLeistungsdaten> patch)
    {
        return PartialPatchSchuelerLeistungsdatenAsync(schema, id, patch, CancellationToken.None);
    }

    public Task PartialPatchSchuelerLeistungsdatenAsync(string schema, long id, PatchDocument<SchuelerLeistungsdaten> patch, CancellationToken cancellationToken)
    {
        if (schema == null)
        {
            throw new ArgumentNullException("schema");
        }

        if (patch == null)
        {
            throw new ArgumentNullException("patch");
        }
        
        var uriBuilder = new StringBuilder();
        if (!string.IsNullOrEmpty(BaseUrl))
        {
            uriBuilder.Append(BaseUrl);
        }

        uriBuilder.Append("db/");
        uriBuilder.Append(schema);
        uriBuilder.Append("/schueler/leistungsdaten/");
        uriBuilder.Append(id.ToString());

        return SendPatchRequestAsync(patch, new Uri(uriBuilder.ToString()), cancellationToken);
    }
    
    public Task PartialPatchSchuelerLernabschnittsdatenAsync(string schema, long id, PatchDocument<SchuelerLernabschnittsdaten> patch)
    {
        return PartialPatchSchuelerLernabschnittsdatenAsync(schema, id, patch, CancellationToken.None);
    }

    public Task PartialPatchSchuelerLernabschnittsdatenAsync(string schema, long id, PatchDocument<SchuelerLernabschnittsdaten> patch, CancellationToken cancellationToken)
    {
        if (schema == null)
        {
            throw new ArgumentNullException("schema");
        }

        if (patch == null)
        {
            throw new ArgumentNullException("patch");
        }

        var uriBuilder = new StringBuilder();
        if (!string.IsNullOrEmpty(BaseUrl))
        {
            uriBuilder.Append(BaseUrl);
        }

        uriBuilder.Append("db/");
        uriBuilder.Append(schema);
        uriBuilder.Append("/schueler/lernabschnittsdaten/");
        uriBuilder.Append(id.ToString());
        
        return SendPatchRequestAsync(patch, new Uri(uriBuilder.ToString()), cancellationToken);
    }
    
    public Task PartialPatchENMv1LeistungBemerkungenAsync(string schema, long id, PatchDocument<ENMv1LeistungBemerkungen> patch)
    {
        return PartialPatchENMv1LeistungBemerkungenAsync(schema, id, patch, CancellationToken.None);
    }

    public Task PartialPatchENMv1LeistungBemerkungenAsync(string schema, long id, PatchDocument<ENMv1LeistungBemerkungen> patch, CancellationToken cancellationToken)
    {
        if (schema == null)
        {
            throw new ArgumentNullException("schema");
        }

        if (patch == null)
        {
            throw new ArgumentNullException("patch");
        }
        
        var uriBuilder = new StringBuilder();
        if (!string.IsNullOrEmpty(BaseUrl))
        {
            uriBuilder.Append(BaseUrl);
        }

        uriBuilder.Append("db/");
        uriBuilder.Append(schema);
        uriBuilder.Append("/enm/bemerkungen/");
        uriBuilder.Append(id.ToString());

        return SendPatchRequestAsync(patch, new Uri(uriBuilder.ToString()), cancellationToken);
    }

    private async Task SendPatchRequestAsync<T>(PatchDocument<T> patch, Uri uri, CancellationToken cancellationToken)
    {
        var client = httpClient;

        using var request = new HttpRequestMessage();
        var json = JsonConvert.SerializeObject(patch.GetPatchObject(), JsonSerializerSettings);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        request.Method = new HttpMethod("PATCH");
        request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
        request.Content = content;
        
        request.RequestUri = uri;
        var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        try
        {
            var headers = new Dictionary<string, IEnumerable<string>>();
            foreach (var item in response.Headers)
            {
                headers.Add(item.Key, item.Value);
            }

            foreach (var item in request.Content.Headers)
            {
                headers.Add(item.Key, item.Value);
            }

            var status = (int)response.StatusCode;

            if (status == 204)
            {
                return;
            }
            else if (status == 400)
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException("Der Patch ist fehlerhaft aufgebaut.", status, responseText, headers, null);
            }
            else if (status == 403)
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException("Der SVWS-Benutzer hat keine Rechte, um die Daten zu \\u00e4ndern.", status,
                    responseText, headers, null);
            }
            else if (status == 404)
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException("Kein Eintrag mit der angegebenen ID gefunden", status, responseText, headers,
                    null);
            }
            else if (status == 409)
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException(
                    "Der Patch ist fehlerhaft, da zumindest eine Rahmenbedingung f\u00fcr einen Wert nicht erf\u00fcllt wurde (z.B. eine negative ID)",
                    status, responseText, headers, null);
            }
            else if (status == 500)
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException("Unspezifizierter Fehler (z.B. beim Datenbankzugriff)", status, responseText,
                    headers, null);
            }
            else
            {
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new ApiException("The HTTP status code of the response was not expected (" + status + ").",
                    status, responseText, headers, null);
            }
        }
        finally
        {
            response.Dispose();
        }
    }
}