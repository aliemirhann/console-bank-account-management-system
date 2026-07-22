using System.Text;
using ConsoleBankAccountManagementSystem.Models;

namespace ConsoleBankAccountManagementSystem.Extensions
{
    public static class AccountExtensions
    {
        public static string ToDisplayText(this Account account)
        {
            ArgumentNullException.ThrowIfNull(account);
            string status = account.IsActive ? "Aktif" : "Kapalı";
            StringBuilder builder = new StringBuilder();

            builder.Append("Hesap No: ")
                .Append(account.AccountNumber)
                .Append(" | Sahibi: ")
                .Append(account.OwnerName)
                .Append(" | Türü: ")
                .Append(account.AccountType)
                .Append(" | Durumu: ")
                .Append(status)
                .Append(" | Bakiye: ")
                .Append(account.Balance.ToString("N2"))
                .Append(" TL");
            return builder.ToString();
        }
    }
}
