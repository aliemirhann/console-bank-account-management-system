using ConsoleBankAccountManagementSystem.Enums;

namespace ConsoleBankAccountManagementSystem.Models
{
    public class BankStatistics
    {
        public int TotalAccountCount { get; init; }
        public IReadOnlyDictionary<AccountType, int> AccountTypeCounts { get; init;}= new Dictionary<AccountType, int>();
        public decimal TotalBalance { get; init; }  
        public decimal AverageBalance { get; init; }
        public int TotalTransactionCount { get; init; }
        public IReadOnlyDictionary<TransactionType, int> TransactionTypeCounts { get; init; } = new Dictionary<TransactionType, int>();
        public Account? HighestBalanceAccount { get; init; }

    }
}
