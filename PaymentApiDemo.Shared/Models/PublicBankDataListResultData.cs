using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class PublicBankDataListResultData
{
    [JsonPropertyName("result")] public ResultOperation Result { get; set; }

    [JsonPropertyName("data")] public List<PublicBankData>? Data { get; set; }

    [JsonPropertyName("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}