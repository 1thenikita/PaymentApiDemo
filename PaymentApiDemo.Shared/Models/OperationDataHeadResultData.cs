using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class OperationDataHeadResultData
{
    [JsonPropertyName("result")] public ResultOperation Result { get; set; }

    [JsonPropertyName("data")] public OperationDataHead Data { get; set; }

    [JsonPropertyName("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}