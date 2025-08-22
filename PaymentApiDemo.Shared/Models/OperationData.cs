using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class OperationData
{
    [JsonProperty("id")] public Guid Id { get; set; }

    [JsonProperty("dateAdded")] public DateTime DateAdded { get; set; }

    [JsonProperty("dateUpdated")] public DateTime DateUpdated { get; set; }

    [JsonProperty("typeOperation")] public TypeOperation TypeOperation { get; set; }

    [JsonProperty("status")] public TypeStatusOperation Status { get; set; }

    [JsonProperty("idTransactionMerchant")]
    public string? IdTransactionMerchant { get; set; }

    [JsonProperty("amountInitial")] public double AmountInitial { get; set; }

    [JsonProperty("amountRandomized")] public double AmountRandomized { get; set; }

    [JsonProperty("amount")] public double Amount { get; set; }

    [JsonProperty("amountComission")] public double AmountComission { get; set; }

    [JsonProperty("currency")] public TypeCurrency Currency { get; set; }

    [JsonProperty("amountInCurrencyBalance")]
    public double AmountInCurrencyBalance { get; set; }

    [JsonProperty("amountComissionInCurrencyBalance")]
    public double AmountComissionInCurrencyBalance { get; set; }

    [JsonProperty("exchangeRate")] public double ExchangeRate { get; set; }

    [JsonProperty("paymentDetailsData")]
    public PaymentDetails? PaymentDetailsData { get; set; }
}
