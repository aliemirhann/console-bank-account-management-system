using ConsoleBankAccountManagementSystem.Enums;

namespace ConsoleBankAccountManagementSystem.Models
{
    public class Transaction
    {
        public Guid Id { get; }
        public Guid AccoundId { get; }
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public DateTime Date {  get; }
        public string Description { get; }

        public Transaction(Guid accountId, TransactionType type, decimal amount, decimal balanceAfter, string description)
        {
            Id= Guid.NewGuid();
            AccoundId= accountId;
            Type= type;
            Amount= amount;
            BalanceAfter= balanceAfter;
            Date= DateTime.Now;
            Description= description;
        }

    }
}
