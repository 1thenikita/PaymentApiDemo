using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class OperationDataForPaymentForm
{
    [JsonPropertyName("id")] public Guid Id { get; set; }

    [JsonPropertyName("dateAdded")] public DateTime DateAdded { get; set; }

    [JsonPropertyName("dateUpdated")] public DateTime DateUpdated { get; set; }

    [JsonPropertyName("typeOperation")] public TypeOperation TypeOperation { get; set; }

    [JsonPropertyName("status")] public TypeStatusOperation Status { get; set; }

    [JsonPropertyName("idTransactionMerchant")]
    public string? IdTransactionMerchant { get; set; }

    [JsonPropertyName("amountInitial")] public double AmountInitial { get; set; }

    [JsonPropertyName("amountRandomized")] public double AmountRandomized { get; set; }

    [JsonPropertyName("amount")] public double Amount { get; set; }

    [JsonPropertyName("amountComission")] public double AmountComission { get; set; }

    [JsonPropertyName("currency")] public TypeCurrency Currency { get; set; }

    [JsonPropertyName("amountInCurrencyBalance")]
    public double AmountInCurrencyBalance { get; set; }

    [JsonPropertyName("amountComissionInCurrencyBalance")]
    public double AmountComissionInCurrencyBalance { get; set; }

    [JsonPropertyName("exchangeRate")] public double ExchangeRate { get; set; }

    [JsonPropertyName("linkPaymentForm")] public string? LinkPaymentForm { get; set; }
}