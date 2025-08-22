using PaymentApiDemo.Shared.Models;
using Refit;

namespace PaymentApiDemo.Shared.Interfaces.Refit;

[Headers("Authorization: Bearer")]
public interface IMasterDataApi
{
    [Get("/masterdata/bank/list")]
    Task<PublicBankDataListResultData> GetBankList();
}