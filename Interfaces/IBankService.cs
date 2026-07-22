using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Models;

namespace ConsoleBankAccountManagementSystem.Interfaces
{
  public interface IBankService
    {
        Account CreateAccount(string ownerName, AccountType accountType);
        Account? GetAccountByNumber(string accountNumber);
        IReadOnlyCollection<Account> GetAllAccounts();
       
        void Deposit(string accountNumber, decimal amount);
        void Withdraw(string accountNumber, decimal amount);
        void Transfer(string sourceAccountNumber, string targetAccountNumber, decimal amount);
        void CloseAccount(string accountNumber);
        IReadOnlyCollection<Transaction> GetTransactionHistory(string accountNumber, TransactionType? transactionType = null, DateTime? startDate = null, DateTime? endDate = null);
        IReadOnlyCollection<Account> FilterAccounts(AccountType? accountType = null, bool? isActive = null);
        BankStatistics GetBankStatistics();

    }
}
