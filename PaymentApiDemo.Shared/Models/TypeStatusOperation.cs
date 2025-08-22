using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public enum TypeStatusOperation
{
    [JsonProperty("created")]
    Created,
    [JsonProperty("in_progress")]
    in_progress,
    [JsonProperty("success")]
    Success,
    [JsonProperty("failed")]
    Failed,
    [JsonProperty("precreated")]
    Precreated
}