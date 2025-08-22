using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Shared.Interfaces.Refit;

[Headers("Authorization: Bearer")]
public interface IHostToHostPaymentApi
{
    [Post("/host2host/payin")]
    Task<OperationDataResultData> CreatePayIn([Body] IncomeDataForPayment data, [Authorize("Bearer")] string token);
    
    [Post("/host2host/payout")]
    Task<OperationDataHeadResultData> CreatePayOut([Body] IncomeDataCreatePayOut data);
}