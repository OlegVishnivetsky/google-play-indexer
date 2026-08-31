namespace GooglePlayIndexer;

public static class Program
{
    private static async Task<int> Main(string[] args)
    {
        string keyword;
        string country;

        if (args.Length >= 2)
        {
            keyword = args[0];
            country = args[1];
        }
        else
        {
            Console.WriteLine("Usage: GooglePlayIndexer <keyword> <country>");
            Console.Write("Enter search keyword: ");
            keyword = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Enter country code (e.g. us, de, ua): ");
            country = Console.ReadLine()?.Trim() ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(keyword) || string.IsNullOrWhiteSpace(country))
        {
            await Console.Error.WriteLineAsync("Keyword and country are required.");
            return 1;
        }

        PlayStoreSearchClient client = new PlayStoreSearchClient();

        try
        {
            IReadOnlyList<AppSearchResult> results = await client.SearchAsync(keyword, country);

            if (results.Count == 0)
            {
                Console.WriteLine("No results found.");
                return 0;
            }

            for (int i = 0; i < results.Count; i++)
            {
                AppSearchResult result = results[i];
                Console.WriteLine($"{i + 1}. {result.PackageName} | {result.Title} | {result.Developer} | {result.Rating ?? "-"}");
            }

            return 0;
        }
        catch (HttpRequestException exception)
        {
            await Console.Error.WriteLineAsync($"Network error: {exception.Message}");
            return 2;
        }
        catch (TaskCanceledException)
        {
            await Console.Error.WriteLineAsync("Request timed out.");
            return 2;
        }
        catch (ResponseFormatException exception)
        {
            await Console.Error.WriteLineAsync($"Unexpected response format: {exception.Message}");
            return 3;
        }
    }
}