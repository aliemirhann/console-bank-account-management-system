using System.Globalization;
namespace ConsoleBankAccountManagementSystem.Helpers
{
    public static class ConsoleInputHelper
    {
        public static string ReadRequiredText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine(
                    "Bu alan boş bırakılamaz. Lütfen tekrar deneyin.");
            }
        }

        public static int ReadIntInRange(
            string prompt,
            int minimum,
            int maximum)
        {
            if (minimum > maximum)
            {
                throw new ArgumentException(
                    "Minimum değer maksimum değerden büyük olamaz.");
            }

            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                bool isNumber = int.TryParse(
                    input,
                    out int value);

                if (isNumber &&
                    value >= minimum &&
                    value <= maximum)
                {
                    return value;
                }

                Console.WriteLine(
                    $"Lütfen {minimum} ile {maximum} arasında " +
                    "geçerli bir tam sayı girin.");
            }
        }
        public static decimal ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                bool isNumber = decimal.TryParse(
                    input,
                    out decimal value);

                if (isNumber && value > 0m)
                {
                    return value;
                }

                Console.WriteLine(
                    "Lütfen sıfırdan büyük geçerli bir para miktarı girin.");
            }
        }
        public static bool ReadConfirmation(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine()?.Trim();

                if (string.Equals(
                    input,
                    "E",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(
                    input,
                    "H",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                Console.WriteLine("Lütfen E veya H girin.");
            }
        }
        public static DateTime? ReadOptionalDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }

                bool isValid = DateTime.TryParseExact(
                    input,
                    "dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("tr-TR"),
                    DateTimeStyles.None,
                    out DateTime date);

                if (isValid)
                {
                    return date.Date;
                }

                Console.WriteLine(
                    "Lütfen tarihi gg.aa.yyyy biçiminde girin " +
                    "veya filtre uygulamamak için boş bırakın.");
            }
        }

    }
}