using System;
using System.Text;
using System.Text.RegularExpressions;

namespace TESTDOAN.Utils
{
    public static class EncryptionHelper
    {
        /// <summary>
        /// Mã hóa chuỗi sang Base64 (để lưu vào DB)
        /// </summary>
        public static string Encode(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
                return "";

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(data);
        }

        /// <summary>
        /// Giải mã chuỗi Base64 (để hiển thị lại)
        /// </summary>
        public static string Decode(string base64Input)
        {
            if (string.IsNullOrWhiteSpace(base64Input))
                return "";

            try
            {
                base64Input = base64Input.Trim();

                // Kiểm tra xem có phải Base64 hợp lệ không
                if (!IsBase64String(base64Input))
                    return base64Input; // Trả nguyên văn nếu không hợp lệ

                byte[] data = Convert.FromBase64String(base64Input);
                return Encoding.UTF8.GetString(data);
            }
            catch
            {
                return base64Input; // Nếu lỗi, trả lại nguyên văn
            }
        }

        /// <summary>
        /// Kiểm tra chuỗi có hợp lệ Base64 hay không
        /// </summary>
        private static bool IsBase64String(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length % 4 != 0)
                return false;

            return Regex.IsMatch(s, @"^[A-Za-z0-9\+/]*={0,2}$", RegexOptions.None);
        }
    }
}
