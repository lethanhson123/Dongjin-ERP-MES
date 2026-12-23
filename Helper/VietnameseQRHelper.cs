namespace Helper
{
    public static class VietnameseQRHelper
    {
        
        public static string FixVietnameseQrEncoding(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return searchString;
            }
            if (searchString.Contains("|") && !IsMojibake(searchString))
            {
                return searchString;
            }
            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                byte[] bytes = Encoding.GetEncoding(1252).GetBytes(searchString);
                string correctedText = Encoding.UTF8.GetString(bytes);
                if (!IsMojibake(correctedText))
                {
                    return correctedText;
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return searchString;
        }

        public static bool IsMojibake(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            if (value.Contains('�'))
            {
                return true;
            }
            int questionMarkCount = 0;
            foreach (char c in value)
            {
                if (c == '?')
                {
                    questionMarkCount++;
                }
            }
            return questionMarkCount > 0;
        }
    }
}
