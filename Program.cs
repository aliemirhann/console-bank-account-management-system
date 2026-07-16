using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Services;
using ConsoleBankAccountManagementSystem.Exceptions;

namespace ConsoleBankAccountManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBankService bankService = new BankService();
            Account sourceAccount = bankService.CreateAccount("Ali Emirhan Ugurlu", AccountType.Checking);
            Account targetAccount = bankService.CreateAccount("Samet Emek", AccountType.Savings);
            PrintBalances("Başlangıç bakiyeleri", sourceAccount, targetAccount);
            bankService.Deposit(sourceAccount.AccountNumber, 1000m);
            PrintBalances("Kaynak hesaba 1.000 TL yatırıldı",sourceAccount, targetAccount);
            bankService.Withdraw(sourceAccount.AccountNumber, 200m);
            PrintBalances("Kaynak hesaptan 200 TL çekildi", sourceAccount, targetAccount);
            bankService.Transfer(sourceAccount.AccountNumber, targetAccount.AccountNumber, 300m);
            PrintBalances("Kaynak hesaptan hedef hesaba 300 TL transfer edildi", sourceAccount, targetAccount);

            try
            {
                bankService.Withdraw(sourceAccount.AccountNumber, 1000m);
            }
            catch(InsufficientBalanceException exception)
            {
                Console.WriteLine();
             Console.WriteLine($"Hata: {exception.Message}");
            }

            try
            {
                bankService.Deposit(targetAccount.AccountNumber,0m);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine();
                Console.WriteLine($"Beklenen miktar hatası: {exception.Message}");
            }

            try
            {
                bankService.Transfer(sourceAccount.AccountNumber,sourceAccount.AccountNumber,100m);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine();
                Console.WriteLine($"Beklenen transfer hatası: {exception.Message}");
            }

            PrintBalances(
                "Başarısız işlemlerden sonra bakiyeler",
                sourceAccount, 
                targetAccount);

        }
        private static void PrintBalances(string title, Account sourceAccount, Account targetAccount)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
            Console.WriteLine(
               $"Kaynak: {sourceAccount.AccountNumber} | " +
               $"{sourceAccount.Balance:N2} TL");

            Console.WriteLine(
                $"Hedef:  {targetAccount.AccountNumber} | " +
                $"{targetAccount.Balance:N2} TL");
        }
    }
}