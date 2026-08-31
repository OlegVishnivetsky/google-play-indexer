using System.Text.Json;

namespace GooglePlayIndexer;

public static class JsonElementExtensions
{
    public static JsonElement? GetAt(this JsonElement element, params int[] indices)
    {
        JsonElement current = element;
        
        foreach (int index in indices)
        {
            if (current.ValueKind != JsonValueKind.Array || index >= current.GetArrayLength())
                return null;
            
            current = current[index];
        }
        
        return current;
    }

    public static string? GetStringAt(this JsonElement element, params int[] indices)
    {
        JsonElement? result = element.GetAt(indices);
        return result?.ValueKind == JsonValueKind.String ? result.Value.GetString() : null;
    }
}