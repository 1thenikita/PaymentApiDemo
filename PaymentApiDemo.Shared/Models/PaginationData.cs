using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class PaginationData
{
    [JsonPropertyName("skip")] public int Skip { get; set; }

    [JsonPropertyName("take")] public int Take { get; set; }
}