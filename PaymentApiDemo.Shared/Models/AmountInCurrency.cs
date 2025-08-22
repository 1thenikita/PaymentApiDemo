using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class AmountInCurrency
{
    [JsonPropertyName("amountInCurrencyPayment")]
    public double AmountInCurrencyPayment { get; set; }

    [JsonPropertyName("amountInCurrencyBalance")]
    public double AmountInCurrencyBalance { get; set; }

    [JsonPropertyName("currencyBalance")] public TypeCurrency CurrencyBalance { get; set; }

    [JsonPropertyName("currencyPayment")] public TypeCurrency CurrencyPayment { get; set; }

    [JsonPropertyName("exchangeRate")] public double ExchangeRate { get; set; }
}