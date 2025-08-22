using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class H2HIntegrationMerchantData
{
    [JsonPropertyName("webHook")] public string? webHook { get; set; }
}