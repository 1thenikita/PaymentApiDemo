using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class OperationDataHeadListResultData
{
    [JsonPropertyName("result")] public ResultOperation Result { get; set; }

    [JsonPropertyName("data")] public List<OperationDataHead>? Data { get; set; }

    [JsonPropertyName("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}