using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class IntegrationMerchantData
{
    [JsonPropertyName("webHook")] public string? webHook { get; set; }

    [JsonPropertyName("redirectGeneralURL")]
    public string? redirectGeneralURL { get; set; }

    [JsonPropertyName("redirectSuccessURL")]
    public string? redirectSuccessURL { get; set; }

    [JsonPropertyName("redirectFailURL")] public string? redirectFailURL { get; set; }
}