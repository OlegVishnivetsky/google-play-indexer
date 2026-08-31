using System.Text.Json;

namespace GooglePlayIndexer;

public sealed class PlayStoreSearchClient
{
    private readonly GooglePlayResponseParser _parser = new();
    
    private static readonly HttpClient HttpClient = new();
    
    private const string RpcId = "lGYRle";
    private const string BaseUrl = "https://play.google.com/_/PlayStoreUi/data/batchexecute";
    private const string TemplatePath = "Resources/body-template.txt";
    private const string KeywordPlaceholder = "{KEYWORD}";

    public async Task<IReadOnlyList<AppSearchResult>> SearchAsync(string keyword, string country)
    {
        string requestBody = BuildRequestPayload(keyword);
        string url = $"{BaseUrl}?hl=en-US&gl={Uri.EscapeDataString(country)}";

        using FormUrlEncodedContent content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["f.req"] = requestBody
        });

        using HttpResponseMessage response = await HttpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();

        string rawResponse = await response.Content.ReadAsStringAsync();
        return _parser.ParseSearchResults(rawResponse, RpcId);
    }

    private static string BuildRequestPayload(string keyword)
    {
        string template = File.ReadAllText(TemplatePath);
        string innerRequest = template.Replace(KeywordPlaceholder, JsonSerializer.Serialize(keyword));

        return JsonSerializer.Serialize(new[]
        {
            new[] { new object?[] { RpcId, innerRequest, null, "3" } }
        });
    }
}