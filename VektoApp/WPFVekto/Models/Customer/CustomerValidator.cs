namespace WPFVekto.Models
{
    public static class CustomerValidator
    {
        public static string NormalizePhoneNumber(string phoneNumber)
        {
            return phoneNumber.Replace(" ", "");
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            string normalizedPhoneNumber = NormalizePhoneNumber(phoneNumber);

            if (normalizedPhoneNumber.Length != 8)
            {
                return false;
            }

            foreach (char character in normalizedPhoneNumber)
            {
                if (!char.IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
