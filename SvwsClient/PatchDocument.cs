using Newtonsoft.Json;

namespace SvwsClient;

public class PatchDocument<T> : Dictionary<string, object>
{
    public Dictionary<string, object> GetPatchObject()
    {
        var obj = new Dictionary<string, object>();

        foreach (var kv in this)
        {
            var jsonProperty = GetJsonProperty(kv.Key);

            if (jsonProperty != null)
            {
                obj.Add(jsonProperty.PropertyName, kv.Value);
            }
            else
            {
                obj.Add(kv.Key, kv.Value);
            }
        }

        return obj;
    }

    private JsonPropertyAttribute? GetJsonProperty(string propertyName)
    {
        var property = typeof(T).GetProperty(propertyName);
        return property.GetCustomAttributes(false).Where(x => x is JsonPropertyAttribute).Cast<JsonPropertyAttribute>().FirstOrDefault();
    }
}