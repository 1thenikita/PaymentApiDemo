namespace PaymentApiDemo.Shared.Models;

// Enums
public enum TypeCodeError
{
    None,
    InternalError,
    InvalidRequestParameters,
    DuplicateIdentifier,
    NoSuitableTariffForRequest,
    NoPaymentDetailsAvailable,
    NotEnoughMoneyOnBalance,
    Fraud
}