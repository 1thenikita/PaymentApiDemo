using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Shared.Interfaces.Refit;

// Refit Interfaces
[Headers("Authorization: Bearer")]
public interface IBalanceApi
{
    [Get("/balance")]
    Task<AmountInCurrencyResultData> GetBalance();
}