using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Services;

namespace ConsoleBankAccountManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBankService bankService = new BankService();
            Account firstAccount = bankService.CreateAccount("Ali Emirhan Ugurlu", AccountType.Checking);
            Account secondAccount = bankService.CreateAccount("Samet Emek", AccountType.Savings);
            Console.WriteLine("OLUŞTURULAN HESAPLAR");
            Console.WriteLine("--------------------");
            foreach (Account account in bankService.GetAllAccounts())
            {
                Console.WriteLine($"Hesap No: {account.AccountNumber} | " +
                                  $"Sahibi: {account.OwnerName} | " +
                                  $"Türü: {account.AccountType} | " +
                                  $"Bakiye: {account.Balance:N2} TL");
            }
            Console.WriteLine();
            Account? foundAccount = bankService.GetAccountByNumber(firstAccount.AccountNumber);
            if (foundAccount != null)
            {
                Console.WriteLine($"Bulunan hesap: {foundAccount.AccountNumber} - " + $"{foundAccount.OwnerName}");
            }
            Console.WriteLine();
            IReadOnlyCollection<Account> allAccounts = bankService.GetAllAccounts();
            Console.WriteLine($"Toplam hesap sayısı: {allAccounts.Count}");
        }
    }
}