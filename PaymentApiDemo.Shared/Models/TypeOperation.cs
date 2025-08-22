namespace PaymentApiDemo.Shared.Models;

public enum TypeOperation
{
    PayIn,
    PayOut,
    BalanceReplenishment,
    BalanceWithdrawal,
    ProviderSettle,
    ProviderVirtualSettle
}