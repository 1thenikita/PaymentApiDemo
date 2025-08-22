using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class IncomeDataCreatePaymentFormPrepare
{
    [JsonPropertyName("clientID")] public string? ClientID { get; set; }

    [JsonPropertyName("clientIP")] public string? ClientIP { get; set; }

    [JsonPropertyName("clientDateCreated")]
    public DateTime? ClientDateCreated { get; set; }

    [JsonPropertyName("idTransactionMerchant")]
    public string? IdTransactionMerchant { get; set; }

    [JsonPropertyName("amount")] public double Amount { get; set; }

    [JsonPropertyName("integrationMerhcnatData")]
    public IntegrationMerchantData? IntegrationMerchantData { get; set; }
}