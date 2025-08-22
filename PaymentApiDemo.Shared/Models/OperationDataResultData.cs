using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class OperationDataResultData
{
    [JsonProperty("result")] public ResultOperation Result { get; set; }

    [JsonProperty("data")] public OperationData Data { get; set; }

    [JsonProperty("totalNumberRecords")]
    public int TotalNumberRecords { get; set; }
}

