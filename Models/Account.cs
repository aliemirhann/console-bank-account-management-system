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
    
    public Account(string accountNumber, string ownerNumber, AccountType accountType)
        {
            Id= Guid.NewGuid();
            AccountNumber= accountNumber;
            OwnerName= ownerNumber;
            Balance = 0m;
            AccountType = accountType;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }
        }
}
