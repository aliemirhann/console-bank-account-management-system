using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Models;

namespace ConsoleBankAccountManagementSystem.Interfaces
{
  public interface IBankService
    {
        Account CreateAccount(string ownerName, AccountType accountType);
        Account? GetAccountByNumber(string accountNumber);
        IReadOnlyCollection<Account> GetAllAccounts();
       

        
    }
}
