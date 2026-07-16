using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Helpers;


namespace ConsoleBankAccountManagementSystem.Services
{
    public class BankService : IBankService
    {
        private readonly Dictionary<string, Account> _accounts;
        private readonly List<Transaction> _transactions;
        public BankService()
        {
            _accounts = new Dictionary<string, Account>();
            _transactions = new List<Transaction>();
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
        public void Deposit(string accountNumber, decimal amount)
        {
            Account account = GetRequiredAccount(accountNumber);
            account.Deposit(amount);// önce bu çünkü başarısız olursa exception fırlatılır ve metot o noktada durur
            Transaction transaction = new Transaction(account.Id, TransactionType.Deposit, amount, account.Balance, "Para yatırma");
            _transactions.Add(transaction);
        }
        public void Withdraw(string accountNumber, decimal amount)
        {
            Account account = GetRequiredAccount(accountNumber);
            account.Withdraw(amount);
            Transaction transaction = new Transaction(account.Id, TransactionType.Withdraw, amount, account.Balance, "Para Çekme");
            _transactions.Add(transaction);
        }
        public void Transfer(string sourceAccountNumber, string targetAccountNumber, decimal amount)
        {
            Account sourceAccount = GetRequiredAccount(sourceAccountNumber);
            Account targetAccount = GetRequiredAccount(targetAccountNumber);
            sourceAccount.TransferTo(targetAccount, amount);
            Transaction transferOut = new Transaction(sourceAccount.Id, TransactionType.TransferOut, amount, sourceAccount.Balance, $"Hedef hesap: {targetAccount.AccountNumber}");
            Transaction transferIn = new Transaction(targetAccount.Id, TransactionType.TransferIn, amount, targetAccount.Balance, $"Kaynak hesap: {sourceAccount.AccountNumber}");
            _transactions.Add(transferOut);
            _transactions.Add(transferIn);
        
        }
        private Account GetRequiredAccount(string accountNumber)
        {
            Account? account = GetAccountByNumber(accountNumber);
            if (account == null)
            {
                throw new KeyNotFoundException(
                    $"Hesap bulunamadı: {accountNumber}");
            }
            return account;
        }
    }
}