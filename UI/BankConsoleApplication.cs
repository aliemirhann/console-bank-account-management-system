using System.Xml.Serialization;
using ConsoleBankAccountManagementSystem.Enums;
using ConsoleBankAccountManagementSystem.Extensions;
using ConsoleBankAccountManagementSystem.Helpers;
using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Models;

namespace ConsoleBankAccountManagementSystem.UI
{
    public class BankConsoleApplication
    {
        private readonly IBankService _bankService;

        public BankConsoleApplication(IBankService bankService)
        {
            _bankService = bankService
                ?? throw new ArgumentNullException(nameof(bankService));
        }
        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                PrintMenu();

                int choice = ConsoleInputHelper.ReadIntInRange(
                    "Seçiminiz: ",
                    1,
                    10);

                try
                {
                    switch (choice)
                    {
                        case 1:
                            HandleCreateAccount();
                            break;
                        case 2:
                            HandleListAccounts();
                            break;
                        case 3:
                            HandleDeposit();
                            break;
                        case 4:
                            HandleWithdraw();
                            break;
                        case 5:
                            HandleTransfer();
                            break;
                        case 6:
                            HandleTransactionHistory();
                            break;
                        case 7:
                            HandleCloseAccount();
                            break;
                        case 8:
                            HandleFiltering();
                            break;
                        case 9:
                            HandleBankStatistics();
                            break;
                        case 10:
                            isRunning = false;
                            Console.WriteLine(
                                "Uygulamadan güvenli şekilde çıkılıyor...");
                            break;

                        default:
                            Console.WriteLine(
                                "Bu menü seçeneğinin işlemi birazdan eklenecek.");
                            break;
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Hata: {exception.Message}");
                }

                Console.WriteLine();
            }
        }
        private void HandleCreateAccount()
        {
            Console.WriteLine();
            Console.WriteLine("--- HESAP AÇ ---");

            string ownerName =
                ConsoleInputHelper.ReadRequiredText(
                    "Hesap sahibinin adı: ");

            AccountType accountType = ReadAccountType();

            Account account =
                _bankService.CreateAccount(
                    ownerName,
                    accountType);

            Console.WriteLine();
            Console.WriteLine("Hesap başarıyla oluşturuldu.");
            Console.WriteLine(account.ToDisplayText());
        }
        private static AccountType ReadAccountType()
        {
            Console.WriteLine();
            Console.WriteLine("Hesap türleri:");
            Console.WriteLine("1 - Checking");
            Console.WriteLine("2 - Savings");

            int choice =
                ConsoleInputHelper.ReadIntInRange(
                    "Hesap türü seçiminiz: ",
                    1,
                    2);

            return choice switch
            {
                1 => AccountType.Checking,
                2 => AccountType.Savings,
                _ => throw new InvalidOperationException(
                    "Geçersiz hesap türü seçimi.")
            };
        }
        private Account GetAccountForDisplay(
    string accountNumber)
        {
            Account? account =
                _bankService.GetAccountByNumber(
                    accountNumber);

            if (account == null)
            {
                throw new InvalidOperationException(
                    "İşlem yapılan hesap tekrar bulunamadı.");
            }

            return account;
        }
        private static void PrintTransactions(
    string title,
    IReadOnlyCollection<Transaction> transactions)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");

            if (transactions.Count == 0)
            {
                Console.WriteLine(
                    "Bu hesaba ait işlem bulunmuyor.");

                return;
            }

            Console.WriteLine(
                $"İşlem sayısı: {transactions.Count}");

            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine(
                    $"Tarih: {transaction.Date:dd.MM.yyyy HH:mm:ss} | " +
                    $"Tür: {transaction.Type} | " +
                    $"Miktar: {transaction.Amount:N2} TL | " +
                    $"İşlem sonrası bakiye: " +
                    $"{transaction.BalanceAfter:N2} TL | " +
                    $"Açıklama: {transaction.Description}");
            }
        }
        private static void PrintMenu()
        {
            Console.WriteLine(
                "============================================");
            Console.WriteLine(
                "   BANKA HESAP YÖNETİM SİSTEMİ");
            Console.WriteLine(
                "============================================");
            Console.WriteLine("1 - Hesap Aç");
            Console.WriteLine("2 - Hesapları Listele");
            Console.WriteLine("3 - Para Yatır");
            Console.WriteLine("4 - Para Çek");
            Console.WriteLine("5 - Transfer Yap");
            Console.WriteLine("6 - İşlem Geçmişini Görüntüle");
            Console.WriteLine("7 - Hesap Kapat");
            Console.WriteLine("8 - İşlemleri Filtrele");
            Console.WriteLine("9 - İstatistikleri Görüntüle");
            Console.WriteLine("10 - Çıkış");
            Console.WriteLine(
                "============================================");
        }
        private void HandleListAccounts()
        {
            IReadOnlyCollection<Account> accounts =
                _bankService.GetAllAccounts();

            PrintAccounts(
                "HESAPLAR",
                accounts,
                "Henüz kayıtlı hesap bulunmuyor.");
        }
        private void HandleDeposit()
        {
            Console.WriteLine();
            Console.WriteLine("--- PARA YATIR ---");

            string accountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Hesap numarası: ");

            decimal amount =
                ConsoleInputHelper.ReadPositiveDecimal(
                    "Yatırılacak miktar: ");

            _bankService.Deposit(
                accountNumber,
                amount);

            Account account =
    GetAccountForDisplay(
        accountNumber);

            Console.WriteLine();
            Console.WriteLine("Para başarıyla yatırıldı.");
            Console.WriteLine(account.ToDisplayText());
        }
        private void HandleWithdraw()
        {
            Console.WriteLine();
            Console.WriteLine("--- PARA ÇEK ---");

            string accountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Hesap numarası: ");

            decimal amount =
                ConsoleInputHelper.ReadPositiveDecimal(
                    "Çekilecek miktar: ");

            _bankService.Withdraw(
                accountNumber,
                amount);

            Account account =
     GetAccountForDisplay(
         accountNumber);

            Console.WriteLine();
            Console.WriteLine("Para başarıyla çekildi.");
            Console.WriteLine(account.ToDisplayText());
        }
        private void HandleTransfer()
        {
            Console.WriteLine();
            Console.WriteLine("--- TRANSFER YAP ---");

            string sourceAccountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Kaynak hesap numarası: ");

            string targetAccountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Hedef hesap numarası: ");

            decimal amount =
                ConsoleInputHelper.ReadPositiveDecimal(
                    "Transfer miktarı: ");

            _bankService.Transfer(
                sourceAccountNumber,
                targetAccountNumber,
                amount);

            Account sourceAccount =
    GetAccountForDisplay(
        sourceAccountNumber);

            Account targetAccount =
                GetAccountForDisplay(
                    targetAccountNumber);

            Console.WriteLine();
            Console.WriteLine("Transfer başarıyla tamamlandı.");

            Console.WriteLine("Kaynak hesap:");
            Console.WriteLine(sourceAccount.ToDisplayText());

            Console.WriteLine("Hedef hesap:");
            Console.WriteLine(targetAccount.ToDisplayText());
        }
        private void HandleTransactionHistory()
        {
            Console.WriteLine();
            Console.WriteLine(
                "--- İŞLEM GEÇMİŞİNİ GÖRÜNTÜLE ---");

            string accountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Hesap numarası: ");

            IReadOnlyCollection<Transaction> transactions =
                _bankService.GetTransactionHistory(
                    accountNumber);

            PrintTransactions(
                "İŞLEM GEÇMİŞİ",
                transactions);
        }
        private void HandleCloseAccount()
        {
            Console.WriteLine();
            Console.WriteLine("--- HESAP KAPAT ---");

            string accountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Kapatılacak hesap numarası: ");

            Account account =
                GetAccountForDisplay(accountNumber);

            Console.WriteLine();
            Console.WriteLine("Kapatılacak hesap:");
            Console.WriteLine(account.ToDisplayText());

            bool isConfirmed =
                ConsoleInputHelper.ReadConfirmation(
                    "Bu hesabı kapatmak istediğinize emin misiniz? (E/H): ");

            if (!isConfirmed)
            {
                Console.WriteLine(
                    "Hesap kapatma işlemi iptal edildi.");

                return;
            }

            _bankService.CloseAccount(accountNumber);

            Console.WriteLine();
            Console.WriteLine("Hesap başarıyla kapatıldı.");
            Console.WriteLine(account.ToDisplayText());
        }
        private void HandleFiltering()
        {
            Console.WriteLine();
            Console.WriteLine("--- FİLTRELEME ---");
            Console.WriteLine("1 - Hesap türüne göre hesapları filtrele");
            Console.WriteLine("2 - Hesap durumuna göre hesapları filtrele");
            Console.WriteLine("3 - İşlemleri tür ve tarihe göre filtrele");
            Console.WriteLine("0 - Ana menüye dön");

            int choice = ConsoleInputHelper.ReadIntInRange(
                "Filtre seçiminiz: ",
                0,
                3);

            switch (choice)
            {
                case 0:
                    return;

                case 1:
                    HandleFilterAccountsByType();
                    break;

                case 2:
                    HandleFilterAccountsByStatus();
                    break;

                case 3:
                    HandleFilterTransactions();
                    break;
            }
        }
        private void HandleFilterAccountsByType()
        {
            Console.WriteLine();
            Console.WriteLine("--- HESAP TÜRÜNE GÖRE FİLTRELE ---");

            AccountType accountType = ReadAccountType();

            IReadOnlyCollection<Account> accounts =
                _bankService.FilterAccounts(accountType: accountType);

            PrintAccounts(
                $"{accountType} HESAPLARI",
                accounts);
        }
        private void HandleFilterAccountsByStatus()
        {
            Console.WriteLine();
            Console.WriteLine("--- HESAP DURUMUNA GÖRE FİLTRELE ---");
            Console.WriteLine("1 - Aktif hesaplar");
            Console.WriteLine("2 - Kapalı hesaplar");

            int choice = ConsoleInputHelper.ReadIntInRange(
                "Durum seçiminiz: ",
                1,
                2);

            bool isActive = choice == 1;

            IReadOnlyCollection<Account> accounts =
                _bankService.FilterAccounts(isActive: isActive);

            PrintAccounts(
                isActive ? "AKTİF HESAPLAR" : "KAPALI HESAPLAR",
                accounts);
        }
        private static void PrintAccounts(
    string title,
    IReadOnlyCollection<Account> accounts)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");

            if (accounts.Count == 0)
            {
                Console.WriteLine("Gösterilecek hesap bulunamadı.");
                return;
            }

            Console.WriteLine($"Toplam hesap sayısı: {accounts.Count}");

            foreach (Account account in accounts)
            {
                Console.WriteLine(account.ToDisplayText());
            }
        }
        private static TransactionType? ReadOptionalTransactionType()
        {
            Console.WriteLine();
            Console.WriteLine("İşlem türleri:");
            Console.WriteLine("0 - Tüm işlem türleri");
            Console.WriteLine("1 - Para yatırma");
            Console.WriteLine("2 - Para çekme");
            Console.WriteLine("3 - Gelen transfer");
            Console.WriteLine("4 - Giden transfer");

            int choice = ConsoleInputHelper.ReadIntInRange(
                "İşlem türü seçiminiz: ",
                0,
                4);

            return choice switch
            {
                0 => null,
                1 => TransactionType.Deposit,
                2 => TransactionType.Withdraw,
                3 => TransactionType.TransferIn,
                4 => TransactionType.TransferOut,
                _ => throw new InvalidOperationException(
                    "Beklenmeyen işlem türü seçimi.")
            };
        }
        private void HandleFilterTransactions()
        {
            Console.WriteLine();
            Console.WriteLine("--- İŞLEMLERİ FİLTRELE ---");

            string accountNumber =
                ConsoleInputHelper.ReadRequiredText(
                    "Hesap numarası: ");

            TransactionType? transactionType =
                ReadOptionalTransactionType();

            DateTime? startDate =
                ConsoleInputHelper.ReadOptionalDate(
                    "Başlangıç tarihi (gg.aa.yyyy, boş bırakılabilir): ");

            DateTime? endDate =
                ConsoleInputHelper.ReadOptionalDate(
                    "Bitiş tarihi (gg.aa.yyyy, boş bırakılabilir): ");

            IReadOnlyCollection<Transaction> transactions =
                _bankService.GetTransactionHistory(
                    accountNumber,
                    transactionType,
                    startDate,
                    endDate);

            PrintTransactions(
                "FİLTRELENEN İŞLEMLER",
                transactions);
        }
        private static void PrintAccounts(
    string title,
    IReadOnlyCollection<Account> accounts,
    string emptyMessage = "Filtreye uygun hesap bulunamadı.")
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");

            if (accounts.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            Console.WriteLine(
                $"Toplam hesap sayısı: {accounts.Count}");

            foreach (Account account in accounts)
            {
                Console.WriteLine(account.ToDisplayText());
            }
        }
        private void HandleBankStatistics()
        {
            BankStatistics statistics = _bankService.GetBankStatistics();

            PrintBankStatistics(
                "BANKA İSTATİSTİKLERİ",
                statistics);
        }
        private static void PrintBankStatistics(
    string title,
    BankStatistics statistics)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");

            Console.WriteLine(
                $"Toplam hesap sayısı: {statistics.TotalAccountCount}");

            Console.WriteLine("Hesap türüne göre dağılım:");

            foreach (KeyValuePair<AccountType, int> item
                in statistics.AccountTypeCounts)
            {
                Console.WriteLine(
                    $"- {item.Key}: {item.Value}");
            }

            Console.WriteLine(
                $"Toplam bakiye: {statistics.TotalBalance:N2} TL");

            Console.WriteLine(
                $"Ortalama hesap bakiyesi: {statistics.AverageBalance:N2} TL");

            Console.WriteLine(
                $"Toplam işlem sayısı: {statistics.TotalTransactionCount}");

            Console.WriteLine("İşlem türüne göre dağılım:");

            foreach (KeyValuePair<TransactionType, int> item
                in statistics.TransactionTypeCounts)
            {
                Console.WriteLine(
                    $"- {item.Key}: {item.Value}");
            }

            if (statistics.HighestBalanceAccount is null)
            {
                Console.WriteLine(
                    "En yüksek bakiyeli hesap: Hesap bulunmuyor.");

                return;
            }

            Console.WriteLine("En yüksek bakiyeli hesap:");

            Console.WriteLine(
                statistics.HighestBalanceAccount.ToDisplayText());
        }
    }
}