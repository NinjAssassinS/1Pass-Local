using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace TESTDOAN.Utils
{
    public static class CloudService
    {
        private static readonly HttpClient client = new HttpClient();

        // Supabase config
        private const string SUPABASE_URL = "https://voggqikxhqmkemqegxjf.supabase.co/rest/v1/";
        private const string SUPABASE_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InZvZ2dxaWt4aHFta2VtcWVneGpmIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjA5NTczMDEsImV4cCI6MjA3NjUzMzMwMX0.uTEqhcuvUlhUG6zeUGd0niWwXYDSKyV_YtHV0ZB9Qio"; // ⚠️ anon public key, KHÔNG dùng service_role

        public static async Task<(bool success, string message)> UploadAccountAsync(object account)
        {
            try
            {
                // Luôn reset header trước mỗi request
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("apikey", SUPABASE_KEY);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + SUPABASE_KEY);

                string json = JsonConvert.SerializeObject(account);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // ⚠️ Chú ý: bảng "accounts" phải đúng tên trong Supabase (chữ thường)
                var response = await client.PostAsync(SUPABASE_URL + "accounts", content);

                string body = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                    return (true, "✅ Thành công");
                else
                    return (false, $"❌ Lỗi {response.StatusCode}: {body}");
            }
            catch (Exception ex)
            {
                return (false, "⚠️ Lỗi: " + ex.Message);
            }
        }
    }
}
