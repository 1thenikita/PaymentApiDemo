using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using PaymentApiDemo.Service;
using PaymentApiDemo.Shared.Interfaces.Refit;
using Refit;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var jsonSerializer = new JsonSerializerSettings
{
    Converters =
    {
        new StringEnumConverter()
    },
    ContractResolver = new CamelCasePropertyNamesContractResolver()};
var serializer = new NewtonsoftJsonContentSerializer(jsonSerializer);

JsonConvert.DefaultSettings = () => jsonSerializer;

HttpClient client = new HttpClient();
var baseUrl = "https://api.brusnikapay.top";
client.BaseAddress = new Uri(baseUrl);

var refitSettings = new RefitSettings(){ContentSerializer = serializer};

builder.Services.AddRefitClient<IHostToHostPaymentApi>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl));

var host = builder.Build();
host.Run();