using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Shared.Interfaces.Refit;

[Headers("Authorization: Bearer")]
public interface IPaymentFormApi
{
    [Post("/paymentform/prepare")]
    Task<OperationDataForPaymentFormResultData> PreparePaymentForm([Body] IncomeDataCreatePaymentFormPrepare data);

    [Post("/paymentform/full")]
    Task<OperationDataForPaymentFormResultData> CreateFullPaymentForm([Body] IncomeDataCreatePaymentFormFull data);
}