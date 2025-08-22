using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class IncomeDataCreatePayOut
{
    [JsonProperty("clientID")] public string? ClientID { get; set; }

    [JsonProperty("clientIP")] public string? ClientIP { get; set; }

    [JsonProperty("clientDateCreated")]
    public DateTime? ClientDateCreated { get; set; }

    [JsonProperty("paymentMethod")] public TypePaymentMethod PaymentMethod { get; set; }

    [JsonProperty("idTransactionMerchant")]
    public string? IdTransactionMerchant { get; set; }

    [JsonProperty("amount")] public double Amount { get; set; }

    [JsonProperty("number")] public string? Number { get; set; }

    [JsonProperty("bankName")] public string? BankName { get; set; }

    [JsonProperty("nameMediator")] public string? NameMediator { get; set; }

    [JsonProperty("integrationMerhcnatData")]
    public H2HIntegrationMerchantData? IntegrationMerchantData { get; set; }
}