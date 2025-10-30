using System;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TESTDOAN.Utils
{
    public static class PasswordBreachChecker
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<int> CheckPasswordAsync(string password)
        {
            using (var sha1 = SHA1.Create())
            {
                var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(password));
                string hash = BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();

                string prefix = hash.Substring(0, 5);
                string suffix = hash.Substring(5);

                var response = await client.GetStringAsync($"https://api.pwnedpasswords.com/range/{prefix}");
                var lines = response.Split('\n');

                var match = lines.FirstOrDefault(l => l.StartsWith(suffix, StringComparison.OrdinalIgnoreCase));
                if (match != null)
                {
                    int count = int.Parse(match.Split(':')[1].Trim());
                    return count;
                }

                return 0;
            }
        }
    }
}
