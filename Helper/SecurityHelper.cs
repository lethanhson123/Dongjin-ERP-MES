namespace Helper
{
    public class SecurityHelper
    {
        public static string Encrypt(string code, string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(code));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    using (var transform = tdes.CreateEncryptor())
                    {
                        byte[] textBytes = UTF8Encoding.UTF8.GetBytes(input);
                        byte[] bytes = transform.TransformFinalBlock(textBytes, 0, textBytes.Length);
                        return Convert.ToBase64String(bytes, 0, bytes.Length);
                    }
                }
            }
        }

        public static string Decrypt(string code, string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(code));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    using (var transform = tdes.CreateDecryptor())
                    {
                        byte[] cipherBytes = Convert.FromBase64String(input);
                        byte[] bytes = transform.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                        return UTF8Encoding.UTF8.GetString(bytes);
                    }
                }
            }
        }

        /// <summary>
        /// Băm mật khẩu người dùng, sử dụng BCrypt để mã hóa mật khẩu trước khi lưu vào cơ sở dữ liệu
        /// </summary>
        /// <param name="password">Mật khẩu cần băm</param>
        /// <returns>Mật khẩu đã được băm</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty", nameof(password));

            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Kiểm tra mật khẩu đã mã hóa có khớp với mật khẩu người dùng nhập vào hay không
        /// </summary>
        /// <param name="password">Chuỗi mật khẩu của người dùng</param>
        /// <param name="hashedPassword">Chuỗi hash được lưu trong Database</param>
        /// <returns>True nếu khớp, False nếu không</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Kiểm tra null hoặc empty
            if (string.IsNullOrEmpty(password))
                return false;

            if (string.IsNullOrEmpty(hashedPassword))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch (Exception)
            {
                // Nếu có lỗi (ví dụ: hash không phải BCrypt format), trả về false
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra xem một chuỗi hash có phải là BCrypt hash không
        /// </summary>
        public static bool IsBCryptHash(string hash)
        {
            if (string.IsNullOrEmpty(hash)) return false;
            // BCrypt hash bắt đầu bằng $2a$, $2b$, $2y$
            return hash.StartsWith("$2a$") || hash.StartsWith("$2b$") || hash.StartsWith("$2y$");
        }
    }
}