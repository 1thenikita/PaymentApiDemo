using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class IncomeDataForPayment
{
    [JsonProperty("clientID")] public string? СlientID { get; set; }

    [JsonProperty("clientIP")] public string? СlientIP { get; set; }

    [JsonProperty("clientDateCreated")]
    public DateTime? СlientDateCreated { get; set; }

    [JsonProperty("paymentMethod")] public TypePaymentMethod PaymentMethod { get; set; }

    [JsonProperty("idTransactionMerchant")]
    public string? IdTransactionMerchant { get; set; }

    [JsonProperty("amount")] public double Amount { get; set; }

    [JsonProperty("integrationMerhcnatData")]
    public H2HIntegrationMerchantData? IntegrationMerchantData { get; set; }
}