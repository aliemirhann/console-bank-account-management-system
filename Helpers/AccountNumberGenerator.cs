
namespace ConsoleBankAccountManagementSystem.Helpers
{
    public static class AccountNumberGenerator
    {
        private static int _lastNumber;
        public static string Generate()
        {
            _lastNumber++;
            return $"ACC{_lastNumber:D6}"; 
        }
    }
}
