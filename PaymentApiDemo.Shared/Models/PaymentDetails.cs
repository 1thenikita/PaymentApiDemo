using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace PaymentApiDemo.Shared.Models;

public class PaymentDetails
{
    [JsonProperty("nameMediator")] public string? NameMediator { get; set; }

    [JsonProperty("paymentMethod")] public TypePaymentMethod PaymentMethod { get; set; }

    [JsonProperty("bankName")] public string? BankName { get; set; }

    [JsonProperty("number")] public string? Number { get; set; }

    [JsonProperty("numberAdditional")] public string? NumberAdditional { get; set; }

    [JsonProperty("qRcode")] public string? QRcode { get; set; }
}
