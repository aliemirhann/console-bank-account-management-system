namespace ConsoleBankAccountManagementSystem.Exceptions
{
    public class InsufficientBalanceException : Exception
    {
        public decimal CurrenctBalance { get; }
        public decimal RequestedAmount { get; }

        public InsufficientBalanceException(decimal currentBalance,decimal requestedAmount)
            : base($"Yetersiz bakiye. Mevcut bakiye: {currentBalance:N2} TL, "+ $"istenen miktar: {requestedAmount:N2} TL")
        {
            CurrenctBalance = currentBalance;
            RequestedAmount = requestedAmount;
        }
    }
}
