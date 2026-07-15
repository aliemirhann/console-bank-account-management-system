using ConsoleBankAccountManagementSystem.Enums;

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
    }
}
