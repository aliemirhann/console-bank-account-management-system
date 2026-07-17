using System.Security.Cryptography.X509Certificates;
using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Exceptions;

namespace ConsoleBankAccountManagementSystem.Models
{
    public class Account
    {
        public Guid Id { get; }
        public string AccountNumber { get; }
        public string OwnerName { get; }
        public decimal Balance { get; private set; }
        public AccountType AccountType { get; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; }

        public Account(string accountNumber, string ownerName, AccountType accountType)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Hesap numarası boş olamaz.", nameof(accountNumber));
            }
            if (string.IsNullOrWhiteSpace(ownerName))
            {
                throw new ArgumentException("Hesap sahibi adı boş olamaz", nameof(ownerName));
            }
            string normalizedOwnerName = ownerName.Trim();
            if (normalizedOwnerName.Length < 3 || normalizedOwnerName.Length > 100)
            {
                throw new ArgumentException("Hesap sahibi adı 3 ile 100 karakter arasında olmalıdır.", nameof(ownerName));
            }
            if (!Enum.IsDefined(typeof(AccountType), accountType))
            {
                throw new ArgumentException("Geçersiz hesap türü", nameof(accountType));
            }
            Id = Guid.NewGuid();
            AccountNumber = accountNumber.Trim();
            OwnerName = normalizedOwnerName;
            Balance = 0m;
            AccountType = accountType;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }
        public void Deposit(decimal amount)
        {
            ValidateAmount(amount);
            EnsureActive();
            Balance += amount;
        }
        public void Withdraw(decimal amount)
        {
            ValidateAmount(amount);
            EnsureActive();
            if (Balance < amount)
            {
                throw new InsufficientBalanceException(Balance, amount);
            }
            Balance -= amount;
        }
        public void TransferTo(Account targetAccount, decimal amount)
        {
            if (targetAccount == null)
            {
                throw new ArgumentNullException(nameof(targetAccount));
            }
            if (Id == targetAccount.Id)
            {
                throw new InvalidOperationException("Kaynak ve hedef hesap aynı olamaz. ");
            } 
        
        
            ValidateAmount(amount);
            EnsureActive();
            targetAccount.EnsureActive();
            if (Balance < amount)
            {
                throw new InsufficientBalanceException(Balance, amount);
            }
            Balance -= amount;
            targetAccount.Balance += amount;
        }
        public void Close()
        {
            EnsureActive();
            if (Balance != 0m)
            {
                throw new InvalidOperationException("Bakiyesi sıfır olmayan hesap kapatılamaz.");
            }
            IsActive = false;
        }
        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "İşlem miktarı sıfırdan büyük olmalıdır.");
            }
        }
        private void EnsureActive()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("Kapalı hesap üzerinde işlem yapılamaz.");
            }
        }
    }
}