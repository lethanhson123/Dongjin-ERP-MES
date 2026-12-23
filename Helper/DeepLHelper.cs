namespace Helper
{
    public class DeepLHelper
    {
        private const string DeepLAPIURL = "https://api-free.deepl.com/v2/translate";
        private const string DeepLTargetLang = "KO";
        public static async Task<string> TranslateKoreanAsync(string text)
        {
            string result = text;
            if (string.IsNullOrEmpty(text))
            {
                return result;
            }
            try
            {
                HttpClient HttpClient = new HttpClient();
                HttpClient.DefaultRequestHeaders.Accept.Clear();
                HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpClient.DefaultRequestHeaders.Add("Authorization", "DeepL-Auth-Key " + GlobalHelper.DeepLAPIKey);

                var data = new List<KeyValuePair<string, string>>();
                data.Add(new KeyValuePair<string, string>("text", text));
                data.Add(new KeyValuePair<string, string>("target_lang", DeepLTargetLang));

                var task = HttpClient.PostAsync(DeepLAPIURL, new FormUrlEncodedContent(data));
                var ContentResult = await task.Result.Content.ReadAsStringAsync();
                DeepLRespond DeepLRespond = JsonConvert.DeserializeObject<DeepLRespond>(ContentResult);
                if (DeepLRespond != null && DeepLRespond.translations != null && DeepLRespond.translations.Count > 0
                    && !string.IsNullOrEmpty(DeepLRespond.translations[0].text))
                {
                    result = DeepLRespond.translations[0].text;
                }
            }
            catch (Exception e)
            {
                result = text;
            }
            return result;
        }

        private const int MaxTextPerRequest = 50;
        public static async Task<List<string>> TranslateKoreanListAsync(List<string> texts)
        {
            var results = new List<string>(texts);
            if (texts == null || texts.Count == 0)
            {
                return results;
            }

            var positions = new List<int>();
            var payload = new List<string>();
            for (int i = 0; i < texts.Count; i++)
            {
                if (!string.IsNullOrEmpty(texts[i]))
                {
                    positions.Add(i);
                    payload.Add(texts[i]);
                }
            }
            if (payload.Count == 0)
            {
                return results;
            }

            using var HttpClient = new HttpClient();
            HttpClient.DefaultRequestHeaders.Accept.Clear();
            HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpClient.DefaultRequestHeaders.Add("Authorization", "DeepL-Auth-Key " + GlobalHelper.DeepLAPIKey);

            for (int offset = 0; offset < payload.Count; offset += MaxTextPerRequest)
            {
                var payloadChunk = payload.GetRange(offset, Math.Min(MaxTextPerRequest, payload.Count - offset));
                var positionsChunk = positions.GetRange(offset, Math.Min(MaxTextPerRequest, positions.Count - offset));
                try
                {
                    var data = new List<KeyValuePair<string, string>>();
                    foreach (var text in payloadChunk)
                    {
                        data.Add(new KeyValuePair<string, string>("text", text));
                    }
                    data.Add(new KeyValuePair<string, string>("target_lang", DeepLTargetLang));

                    var response = await HttpClient.PostAsync(DeepLAPIURL, new FormUrlEncodedContent(data));
                    var contentResult = await response.Content.ReadAsStringAsync();
                    var deepLRespond = JsonConvert.DeserializeObject<DeepLRespond>(contentResult);
                    if (deepLRespond != null && deepLRespond.translations != null
                        && deepLRespond.translations.Count > 0)
                    {
                        int count = Math.Min(payloadChunk.Count, deepLRespond.translations.Count);
                        for (int i = 0; i < count; i++)
                        {
                            var translated = deepLRespond.translations[i].text;
                            results[positionsChunk[i]] = string.IsNullOrEmpty(translated) ? payloadChunk[i] : translated;
                        }
                    }
                }
                catch (Exception e)
                {
                    
                }
            }
            return results;
        }
    }
}
