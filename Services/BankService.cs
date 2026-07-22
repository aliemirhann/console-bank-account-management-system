using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Helpers;
using System.Threading.Tasks.Dataflow;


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
        public void CloseAccount(string accountNumber)
        {
            Account account = GetRequiredAccount(accountNumber);
            account.Close();
        }
        public IReadOnlyCollection<Transaction> GetTransactionHistory(string accountNumber, TransactionType? transactionType = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            Account account = GetRequiredAccount(accountNumber);
            if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
            {
                throw new ArgumentException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
            }
            IEnumerable<Transaction> query = _transactions.Where(transaction => transaction.AccoundId == account.Id);
            if (transactionType.HasValue)
            {
                query = query.Where(transaction => transaction.Type == transactionType.Value);
            }
            if (startDate.HasValue)
            {
                query = query.Where(transaction => transaction.Date.Date >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                query = query.Where(transaction => transaction.Date.Date <= endDate.Value.Date);
            }
            return query.OrderByDescending(transaction => transaction.Date).ToList();
        }
        public IReadOnlyCollection<Account> FilterAccounts(AccountType? accountType = null, bool? isActive = null)
        {
            if (accountType.HasValue && !Enum.IsDefined(typeof(AccountType), accountType.Value))
            {
                throw new ArgumentException("Geçersiz hesap türü", nameof(accountType));
            }
            IEnumerable<Account> query = _accounts.Values;
            if (accountType.HasValue)
            {
                query = query.Where(account => account.AccountType == accountType.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(account => account.IsActive == isActive.Value);
            }
            return query.OrderBy(account => account.AccountNumber).ToList();
        }
        public BankStatistics GetBankStatistics()
        {
            List<Account> accounts = _accounts.Values.ToList();
            int totalAccountCount = accounts.Count;
            decimal totalBalance = accounts.Sum(account => account.Balance);
            decimal averageBalance = totalAccountCount == 0 ? 0m : accounts.Average(account => account.Balance);
            Dictionary<AccountType, int> accountTypeCounts = Enum.GetValues<AccountType>().ToDictionary(
                accountType => accountType, accountType => accounts.Count(account => account.AccountType == accountType));
            int totalTransactionCount = _transactions.Count;
            Dictionary<TransactionType, int> transactionTypeCounts = Enum.GetValues<TransactionType>().ToDictionary(
                transactionType => transactionType, transactionType => _transactions.Count(transaction => transaction.Type == transactionType));
            Account? highestBalanceAccount = accounts.OrderByDescending(account => account.Balance).FirstOrDefault();
            return new BankStatistics
            {
                TotalAccountCount = totalAccountCount,
                TotalBalance = totalBalance,
                AverageBalance = averageBalance,
                AccountTypeCounts = accountTypeCounts,
                TotalTransactionCount = totalTransactionCount,
                TransactionTypeCounts = transactionTypeCounts,
                HighestBalanceAccount = highestBalanceAccount
            };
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