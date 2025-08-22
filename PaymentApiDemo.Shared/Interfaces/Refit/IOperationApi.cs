using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Shared.Interfaces.Refit;

[Headers("Authorization: Bearer")]
public interface IOperationApi
{
    [Get("/operation/operation/platform/{idPlatform}")]
    Task<OperationDataHeadResultData> GetOperationByPlatformId(string idPlatform);

    [Get("/operation/operation/merhcant/{idTransactionMerchant}")]
    Task<OperationDataHeadListResultData> GetOperationByMerchantId(string idTransactionMerchant);

    [Post("/operation/operation/list")]
    Task<OperationDataHeadListResultData> GetOperationList([Body] PaginationData pagination);
}