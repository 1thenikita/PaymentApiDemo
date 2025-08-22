using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class ResultOperation
{
    [JsonProperty("status")] public TypeStatus Status { get; set; }

    [JsonProperty("x-request-id")] public string? XRequestId { get; set; }

    [JsonProperty("codeError")] public TypeCodeError CodeError { get; set; }

    [JsonProperty("codeErrorExt")] public TypeCodeError CodeErrorExt { get; set; }

    [JsonProperty("message")] public string? Message { get; set; }
}