using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PaymentApiDemo.Shared.Interfaces.Refit;
using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IHostToHostPaymentApi _hostToHostPaymentApi;

    public Worker(ILogger<Worker> logger, IHostToHostPaymentApi hostToHostPaymentApi)
    {
        _logger = logger;
        _hostToHostPaymentApi = hostToHostPaymentApi;
    }

    private async Task CreateIncome(double amount, TypePaymentMethod method)
    {
        var token = (Environment.GetEnvironmentVariable("JWT_TOKEN") ??
                     throw new Exception("JWT_TOKEN environment variable is required"));

        // Hardcoded test data (can be made configurable if needed)
        var requestData = new IncomeDataForPayment
        {
            СlientID = "test_client_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            СlientIP = "127.0.0.1", // Test IP
            СlientDateCreated = DateTime.UtcNow.AddDays(-1), // Example: client created yesterday
            PaymentMethod = method,
            IdTransactionMerchant = "merchant_tx_" + Guid.NewGuid().ToString("N"),
            Amount = amount,
            IntegrationMerchantData = new()
            {
                webHook = "no webhook"
            }
        };

        try
        {
            var response = await _hostToHostPaymentApi.CreatePayIn(requestData, token);

            if (response?.Result?.Status == TypeStatus.Success)
            {
                var details = response.Data?.PaymentDetailsData;
                if (details != null)
                {
                    Console.WriteLine("Полученные реквизиты для платежа:");
                    Console.WriteLine($"NameMediator: {details.NameMediator ?? "N/A"}");
                    Console.WriteLine($"PaymentMethod: {details.PaymentMethod}");
                    Console.WriteLine($"BankName: {details.BankName ?? "N/A"}");
                    Console.WriteLine($"Number: {details.Number ?? "N/A"}");
                    Console.WriteLine($"NumberAdditional: {details.NumberAdditional ?? "N/A"}");
                    Console.WriteLine($"QRcode: {details.QRcode ?? "N/A"}");
                }
                else
                {
                    Console.WriteLine("Реквизиты не найдены в ответе.");
                }
            }
            else
            {
                Console.WriteLine(
                    $"Ошибка API: {response.Result?.Message ?? "Неизвестная ошибка"} (Code: {response.Result?.CodeErrorExt})");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            var paymentTypes = Enum.GetValues<TypePaymentMethod>().ToList();

            foreach (var typePaymentMethod in paymentTypes)
            {
                await CreateIncome(1050, typePaymentMethod);
                await Task.Delay(1000, stoppingToken);
            }

            await Task.Delay(10000, stoppingToken);
        }
    }
}