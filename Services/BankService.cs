using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Helpers;


namespace ConsoleBankAccountManagementSystem.Services
{
    public class BankService : IBankService
    {
        private readonly Dictionary<string, Account> _accounts;
        public BankService()
        {
            _accounts = new Dictionary<string, Account>();
        }

        public Account CreateAccount(string ownerName, AccountType accountType)
        {
            string accountNumber;
            do
            {
                accountNumber = AccountNumberGenerator.Generate();
            } while (_accounts.ContainsKey(accountNumber));
            Account account = new Account(accountNumber, ownerName, accountType);
            _accounts.Add(accountNumber, account);
            return account;
        }

        public Account? GetAccountByNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                return null;
            }
            bool accountExists = _accounts.TryGetValue(accountNumber.Trim(), out Account? account);
            if (!accountExists)
            {
                return null;
            }
            return account;
        }

        public IReadOnlyCollection<Account> GetAllAccounts()
        {
            return _accounts.Values;
        }
    }
}
