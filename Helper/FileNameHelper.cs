using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Helper
{
    public static class FileNameHelper
    {

        /// <summary>
        /// hàm tạo tên file an toàn vói trình duyệt web
        /// </summary>
        /// <param name="rawName"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static string GetSafeFileName(string rawName, string extension = ".html")
        {
            if (string.IsNullOrWhiteSpace(rawName))
                rawName = "download";

            foreach (char c in Path.GetInvalidFileNameChars())
                rawName = rawName.Replace(c, '_');

            rawName = rawName.Trim();

            if (string.IsNullOrEmpty(rawName))
                rawName = "download";

            if (!string.IsNullOrEmpty(extension) &&
                !rawName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                rawName += extension;

            return rawName;
        }

        // Encode an toàn cho HTTP Content-Disposition (RFC 5987)       
        /// <summary>
        /// chuẩn hóa tên file hỗ trợ chính xác cho URL trên trình duyệt web
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string EncodeFileNameForUrl(string fileName)
        {
            throw new NotImplementedException();
        }

        public static async Task<string> SyncSafeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return string.Empty;

            using var client = new HttpClient();
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(JsonConvert.SerializeObject(new { SearchString = fileName })), "BaseParameter");


            var apiUrl = $"{GlobalHelper.APISite?.TrimEnd('/')}/Membership/APISyncFileName";
            using var response = await client.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }

}
