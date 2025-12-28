using System.Text.Json.Serialization;

namespace ViVe_3.Core
{
    public class FeatureMetadata
    {
        [JsonPropertyName("id")]
        public uint Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("link")]
        public string Link { get; set; }
    }
}
