using System.Text;

namespace ASP.NET_Core_Web_API.Services
{
    public static class PasswordGenerator
    {
        public static string GenerateRandomPassword(int length = 12)
        {
            const string upper = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string number = "0123456789";
            const string special = "@#$%";

            var random = new Random();
            var password = new StringBuilder();

            password.Append(upper[random.Next(upper.Length)]);
            password.Append(lower[random.Next(lower.Length)]);
            password.Append(number[random.Next(number.Length)]);
            password.Append(special[random.Next(special.Length)]);

            const string chars = upper + lower + number + special;
            while (password.Length < length)      
            {
                password.Append(chars[random.Next(chars.Length)]);
            }

            return new string(password.ToString().ToCharArray().OrderBy(x => random.Next()).ToArray());
        }
    }
}
