using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Models;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Services;
using ConsoleBankAccountManagementSystem.Exceptions;
using System.Runtime.InteropServices;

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

            Account emptyAccount = bankService.CreateAccount("Kapatılacak Hesap",AccountType.Checking);
            bankService.CloseAccount(emptyAccount.AccountNumber);
            Console.WriteLine();
            Console.WriteLine(
                $"Sıfır bakiyeli hesap kapatıldı. Aktif mi: {emptyAccount.IsActive}");
            try
            {
                bankService.CloseAccount(sourceAccount.AccountNumber);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"Beklenen bakiye nedeniyle kapatma hatası: {exception.Message}");
            }
            try
            {
                bankService.CloseAccount(emptyAccount.AccountNumber);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"Beklenen tekrar kapatma hatası: {exception.Message}");
            }

            Console.WriteLine();
            Console.WriteLine(
                $"Bakiyesi olan kaynak hesap hâlâ aktif mi: {sourceAccount.IsActive}");



            IReadOnlyCollection<Transaction> sourceHistory = bankService.GetTransactionHistory(sourceAccount.AccountNumber);
            PrintTransaction("Kaynak hesabın tüm işlem geçmişi", sourceHistory);

            IReadOnlyCollection<Transaction> depositHistory = bankService.GetTransactionHistory(sourceAccount.AccountNumber, TransactionType.Deposit);
            PrintTransaction("Kaynak hesabın para yatırma işlemleri", depositHistory);

            IReadOnlyCollection<Transaction> targetHistory = bankService.GetTransactionHistory(targetAccount.AccountNumber);
            PrintTransaction("Hedef hesabın tüm işlem geçmişi", targetHistory);

            DateTime today = DateTime.Today;
            IReadOnlyCollection<Transaction> todayHistory = bankService.GetTransactionHistory(sourceAccount.AccountNumber, startDate: today, endDate: today);
            PrintTransaction("Kaynak hesabın bugünkü işlemleri", todayHistory);

            try
            {
                bankService.GetTransactionHistory(
                    sourceAccount.AccountNumber,
                    startDate: today.AddDays(1),
                    endDate: today);
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"Beklenen tarih aralığı hatası: {exception.Message}");
            }
            PrintAccounts(
    "Bütün hesaplar",
    bankService.FilterAccounts());

            PrintAccounts(
                "Checking hesapları",
                bankService.FilterAccounts(
                    accountType: AccountType.Checking));

            PrintAccounts(
                "Savings hesapları",
                bankService.FilterAccounts(
                    accountType: AccountType.Savings));

            PrintAccounts(
                "Aktif hesaplar",
                bankService.FilterAccounts(
                    isActive: true));

            PrintAccounts(
                "Kapalı hesaplar",
                bankService.FilterAccounts(
                    isActive: false));

            PrintAccounts(
                "Kapalı Checking hesapları",
                bankService.FilterAccounts(
                    accountType: AccountType.Checking,
                    isActive: false));

            try
            {
                bankService.FilterAccounts(
                    accountType: (AccountType)999);
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"Beklenen hesap türü hatası: {exception.Message}");
            }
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
        private static void PrintTransaction(string title, IReadOnlyCollection<Transaction> transactions)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
            Console.WriteLine($"İşlem sayısı: {transactions.Count}");
            if (transactions.Count == 0)
            {
                Console.WriteLine("İşlem bulunamadı.");
              return;
            }
            foreach(Transaction transaction in transactions)
            {
                Console.WriteLine(
                       $"Tarih: {transaction.Date:dd.MM.yyyy HH:mm:ss} | " +
                       $"Tür: {transaction.Type} | " +
                       $"Miktar: {transaction.Amount:N2} TL | " +
                       $"İşlem sonrası bakiye: {transaction.BalanceAfter:N2} TL | " +
                       $"Açıklama: {transaction.Description}");
            }

        }
        private static void PrintAccounts(string title, IReadOnlyCollection<Account> accounts)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
            Console.WriteLine($"Hesap sayısı: {accounts.Count}");
            if (accounts.Count == 0)
            {
                Console.WriteLine("Hesap bulunamadı.");
                return;
            }

            foreach (Account account in accounts)
            {
                Console.WriteLine(
                    $"Hesap No: {account.AccountNumber} | " +
                    $"Sahibi: {account.OwnerName} | " +
                    $"Türü: {account.AccountType} | " +
                    $"Durumu: {(account.IsActive ? "Aktif" : "Kapalı")} | " +
                    $"Bakiye: {account.Balance:N2} TL");
            }

        }
    }
}