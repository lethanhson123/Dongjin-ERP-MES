using Microsoft.Extensions.Caching.Memory;
using System;

namespace Helper
{
    public static class CacheHelper
    {
        private static IMemoryCache _cache;

        // Khởi tạo CacheHelper (gọi trong Startup.cs hoặc Program.cs)
        public static void Initialize(IMemoryCache cache)
        {
            _cache = cache;
        }

        // Lấy dữ liệu từ cache
        public static T Get<T>(string key)
        {
            if (_cache == null)
                throw new InvalidOperationException("CacheHelper chưa được khởi tạo. Gọi CacheHelper.Initialize() trước khi sử dụng.");

            return _cache.TryGetValue(key, out T value) ? value : default(T);
        }

        // Lưu dữ liệu vào cache
        public static void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            if (_cache == null)
                throw new InvalidOperationException("CacheHelper chưa được khởi tạo. Gọi CacheHelper.Initialize() trước khi sử dụng.");

            var options = new MemoryCacheEntryOptions();

            if (expiration.HasValue)
            {
                options.SetAbsoluteExpiration(expiration.Value);
            }
            else
            {
                // Mặc định 30 phút
                options.SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
            }

            _cache.Set(key, value, options);
        }

        // Kiểm tra key có tồn tại không
        public static bool Exists(string key)
        {
            if (_cache == null)
                throw new InvalidOperationException("CacheHelper chưa được khởi tạo.");

            return _cache.TryGetValue(key, out _);
        }

        // Xóa dữ liệu khỏi cache
        public static void Remove(string key)
        {
            if (_cache == null)
                throw new InvalidOperationException("CacheHelper chưa được khởi tạo.");

            _cache.Remove(key);
        }

        // Xóa tất cả cache (cẩn thận khi dùng)
        public static void Clear()
        {
            if (_cache == null)
                throw new InvalidOperationException("CacheHelper chưa được khởi tạo.");

            if (_cache is MemoryCache memoryCache)
            {
                memoryCache.Compact(1.0); // Xóa 100%
            }
        }
    }
}
