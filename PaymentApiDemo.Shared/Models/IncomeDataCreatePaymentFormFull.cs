using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class IncomeDataCreatePaymentFormFull
{
    [JsonPropertyName("clientID")] public string? ClientID { get; set; }

    [JsonPropertyName("clientIP")] public string? ClientIP { get; set; }

    [JsonPropertyName("clientDateCreated")]
    public DateTime? ClientDateCreated { get; set; }

    [JsonPropertyName("paymentMethod")] public TypePaymentMethod PaymentMethod { get; set; }

    [JsonPropertyName("idTransactionMerchant")]
    public string? idTransactionMerchant { get; set; }

    [JsonPropertyName("amount")] public double amount { get; set; }

    [JsonPropertyName("integrationMerhcnatData")]
    public IntegrationMerchantData? integrationMerchantData { get; set; }
}