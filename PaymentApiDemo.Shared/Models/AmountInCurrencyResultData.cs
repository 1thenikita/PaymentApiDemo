using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class AmountInCurrencyResultData
{
    [JsonPropertyName("result")] public ResultOperation Result { get; set; }

    [JsonPropertyName("data")] public AmountInCurrency Data { get; set; }

    [JsonPropertyName("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}