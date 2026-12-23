using Image = SixLabors.ImageSharp.Image;

namespace Helper
{
    public class ImageHelper
    {
        public static double GetImageDifferencePercentage(string base64Str1, string base64Str2)
        {
            // 1. Làm sạch chuỗi Base64 (bỏ header)
            string cleanBase64Str1 = CleanBase64(base64Str1);
            string cleanBase64Str2 = CleanBase64(base64Str2);

            // 2. Chuyển đổi thành mảng byte
            byte[] bytes1 = Convert.FromBase64String(cleanBase64Str1);
            byte[] bytes2 = Convert.FromBase64String(cleanBase64Str2);

            // 3. Load ảnh vào bộ nhớ bằng ImageSharp
            using Image<Rgb24> img1 = Image.Load<Rgb24>(bytes1);
            using Image<Rgb24> img2 = Image.Load<Rgb24>(bytes2);

            // 4. Nếu kích thước khác nhau, resize ảnh 2 theo ảnh 1 để so sánh
            if (img1.Width != img2.Width || img1.Height != img2.Height)
            {
                img2.Mutate(x => x.Resize(img1.Width, img1.Height));
            }

            long diffPixels = 0;
            long totalPixels = img1.Width * img1.Height;

            // .NET 8 tối ưu vòng lặp bộ nhớ với ProcessPixelRows
            img1.ProcessPixelRows(img2, (accessor1, accessor2) =>
            {
                for (int y = 0; y < accessor1.Height; y++)
                {
                    Span<Rgb24> row1 = accessor1.GetRowSpan(y);
                    Span<Rgb24> row2 = accessor2.GetRowSpan(y);

                    for (int x = 0; x < row1.Length; x++)
                    {
                        // So sánh màu sắc pixel (Đỏ, Xanh lá, Xanh dương)
                        if (row1[x].R != row2[x].R ||
                            row1[x].G != row2[x].G ||
                            row1[x].B != row2[x].B)
                        {
                            diffPixels++;
                        }
                    }
                }
            });

            // Tính toán phần trăm khác biệt (0% là giống nhau hoàn toàn)
            var differencePercentage = (double)diffPixels / totalPixels * 100;
            var similarityPercentage = 100 - differencePercentage;
            return similarityPercentage;
        }

        private static string CleanBase64(string base64)
        {
            int commaIndex = base64.IndexOf(',');
            return commaIndex >= 0 ? base64[(commaIndex + 1)..] : base64;
        }
        public static void SaveBase64Image(string base64Data, string outputPath)
        {            
            if (base64Data.Contains(","))
            {
                base64Data = base64Data.Split(',')[1];
            }         
            byte[] imageBytes = Convert.FromBase64String(base64Data);            
            File.WriteAllBytes(outputPath, imageBytes);
        }
    }
}
