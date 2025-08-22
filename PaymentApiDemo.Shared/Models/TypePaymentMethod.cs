using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public enum TypePaymentMethod
{
    [JsonProperty("toCard")]
    toCard,
    [JsonProperty("sbp")]
    sbp,
    [JsonProperty("toAccount")]
    toAccount,
    [JsonProperty("transgran")]
    transgran,
    [JsonProperty("transgranSBP")]
    TransgranSBP,
    [JsonProperty("nspk")]
    NSPK
}