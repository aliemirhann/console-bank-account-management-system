using ConsoleBankAccountManagementSystem.Interfaces;
using ConsoleBankAccountManagementSystem.Services;
using ConsoleBankAccountManagementSystem.UI;

namespace ConsoleBankAccountManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBankService bankService = new BankService();

            BankConsoleApplication application =
                new BankConsoleApplication(bankService);

            application.Run();
        }
    }
}