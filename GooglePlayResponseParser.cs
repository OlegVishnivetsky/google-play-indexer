using System.Text.Json;

namespace GooglePlayIndexer;

public sealed class GooglePlayResponseParser
{
    public IReadOnlyList<AppSearchResult> ParseSearchResults(string rawResponse, string rpcId)
    {
        string payload = ExtractRpcPayload(rawResponse, rpcId);
        using JsonDocument document = JsonDocument.Parse(payload);
        JsonElement? itemsArray = FindItemsArray(document.RootElement);

        if (itemsArray is null)
            throw new ResponseFormatException("Results list not found in response payload.");

        List<AppSearchResult> results = new List<AppSearchResult>();

        foreach (JsonElement item in itemsArray.Value.EnumerateArray())
        {
            AppSearchResult? result = ParseItem(item);

            if (result is not null)
                results.Add(result);
        }

        return results;
    }

    private static string ExtractRpcPayload(string rawResponse, string rpcId)
    {
        int jsonStart = rawResponse.IndexOf('[');

        if (jsonStart < 0)
            throw new ResponseFormatException("Response does not contain a JSON body.");

        using JsonDocument wrapper = JsonDocument.Parse(rawResponse[jsonStart..]);

        if (wrapper.RootElement.ValueKind != JsonValueKind.Array)
            throw new ResponseFormatException("Response wrapper is not an array.");

        foreach (JsonElement entry in wrapper.RootElement.EnumerateArray())
        {
            if (entry.GetStringAt(1) == rpcId)
            {
                string? payload = entry.GetStringAt(2);

                if (payload is null)
                    throw new ResponseFormatException($"Entry for '{rpcId}' contains no payload.");

                return payload;
            }
        }

        throw new ResponseFormatException($"Entry for '{rpcId}' not found in response.");
    }

    private static AppSearchResult? ParseItem(JsonElement item)
    {
        JsonElement? app = item.GetAt(0);

        if (app is null)
            return null;

        string? packageName = app.Value.GetStringAt(0, 0);

        if (packageName is null)
            return null;

        return new AppSearchResult(
            packageName,
            app.Value.GetStringAt(3) ?? string.Empty,
            app.Value.GetStringAt(14) ?? string.Empty,
            app.Value.GetStringAt(4, 0));
    }

    private static JsonElement? FindItemsArray(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Array)
            return null;

        if (LooksLikeItemsArray(element))
            return element;

        foreach (JsonElement child in element.EnumerateArray())
        {
            JsonElement? found = FindItemsArray(child);

            if (found is not null)
                return found;
        }

        return null;
    }

    private static bool LooksLikeItemsArray(JsonElement element)
    {
        if (element.GetArrayLength() == 0)
            return false;

        string? candidate = element.GetAt(0)?.GetStringAt(0, 0, 0);
        return candidate is not null && candidate.Contains('.');
    }
}