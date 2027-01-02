namespace Template.ApiServer.Host.Infrastructure.Http;

using Microsoft.Net.Http.Headers;

public static class EntityTag
{
    public static string From(int version) => $"\"{version}\"";

    public static bool TryParseIfMatch(string? value, out int? version)
    {
        version = null;
        if (String.IsNullOrEmpty(value) || value == "*")
        {
            return true;
        }

        if (EntityTagHeaderValue.TryParse(value, out var tag) && !tag.IsWeak && Int32.TryParse(tag.Tag.AsSpan(1, tag.Tag.Length - 2), out var parsed))
        {
            version = parsed;
            return true;
        }

        return false;
    }
}
