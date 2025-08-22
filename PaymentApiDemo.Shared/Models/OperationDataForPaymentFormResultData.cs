using System.Text.Json.Serialization;

namespace PaymentApiDemo.Shared.Models;

public class OperationDataForPaymentFormResultData
{
    [JsonPropertyName("result")] public ResultOperation Result { get; set; }

    [JsonPropertyName("data")] public OperationDataForPaymentForm Data { get; set; }

    [JsonPropertyName("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}