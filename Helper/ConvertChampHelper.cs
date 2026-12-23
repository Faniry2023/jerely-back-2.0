using System.Text.Json;

namespace Jerely_api.Helper
{
    public static class ConvertChampHelper
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
        };

        public static String ToText(List<ChampForm> champs)
            => JsonSerializer.Serialize(champs, Options);

        public static List<ChampForm> ToList(String text)
            => string.IsNullOrWhiteSpace(text)
            ? new List<ChampForm>()
            : JsonSerializer.Deserialize<List<ChampForm>>(text, Options) ?? new();
    }
}
