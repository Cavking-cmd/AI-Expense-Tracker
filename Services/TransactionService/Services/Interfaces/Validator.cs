namespace TransactionService.Services.Interfaces
{
    public static class Validator
    {
        public static bool CheckString(string? str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        public static bool CheckNegativeOrZero(decimal value)
        {
            return value <= 0m;
        }

        /// <summary>True when the amount has more than two decimal places, such as 12.345.</summary>
        public static bool CheckTooManyDecimals(decimal value)
        {
            return decimal.Round(value, 2) != value;
        }

        public static bool CheckTooLong(string? str, int maxLength)
        {
            return str != null && str.Trim().Length > maxLength;
        }
    }
}
