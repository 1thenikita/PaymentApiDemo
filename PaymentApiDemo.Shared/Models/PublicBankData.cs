using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class PublicBankData
{
    [JsonPropertyName("id")] public Guid Id { get; set; }

    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("logoURL")] public string? LogoURL { get; set; }

    [JsonPropertyName("bankCode")] public string? BankCode { get; set; }
}