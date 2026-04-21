using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.CacheService
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IConnectionMultiplexer _connection;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public CacheService(IDistributedCache cache, IConnectionMultiplexer connection = null)
        {
            _cache = cache;
            _connection = connection;
        }

        /// <summary>
        /// 获取缓存数据
        /// </summary>
        public T Get<T>(string key)
        {
            try
            {
                var data = _cache.GetString(key);
                if (string.IsNullOrEmpty(data))
                    return default(T);

                return JsonSerializer.Deserialize<T>(data, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"缓存读取失败 [{key}]: {ex.Message}");
                return default(T);
            }
        }

        /// <summary>
        /// 设置缓存数据
        /// </summary>
        public void Set<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var options = new DistributedCacheEntryOptions();
                if (expiry.HasValue)
                {
                    options.AbsoluteExpirationRelativeToNow = expiry;
                }
                else
                {
                    options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                }

                var data = JsonSerializer.Serialize(value, _jsonOptions);
                _cache.SetString(key, data, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"缓存写入失败 [{key}]: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取或创建缓存（Redis故障时降级到数据库）
        /// </summary>
        public T GetOrCreate<T>(string key, Func<T> factory, TimeSpan? expiry = null)
        {
            // 尝试读缓存
            try
            {
                var cached = Get<T>(key);
                if (cached != null && !cached.Equals(default(T)))
                    return cached;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"缓存读取失败 [{key}]: {ex.Message}");
            }

            // 缓存未命中或读取失败 → 直接查数据库
            var result = factory();

            // 尝试写缓存（失败也不影响返回）
            if (result != null)
            {
                try
                {
                    Set(key, result, expiry);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"缓存写入失败 [{key}]: {ex.Message}");
                }
            }

            return result;
        }

        /// <summary>
        /// 移除单个缓存
        /// </summary>
        public void Remove(string key)
        {
            try
            {
                _cache.Remove(key);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"缓存删除失败 [{key}]: {ex.Message}");
            }
        }

        /// <summary>
        /// 判断缓存是否存在
        /// </summary>
        public bool Exists(string key)
        {
            try
            {
                var data = _cache.GetString(key);
                return !string.IsNullOrEmpty(data);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 批量移除缓存（异步执行，不阻塞主线程）
        /// </summary>
        public void RemoveByPattern(string pattern)
        {
            if (_connection == null) return;

            // 异步执行，不阻塞主线程
            Task.Run(async () =>
            {
                try
                {
                    var server = _connection.GetServer(_connection.GetEndPoints()[0]);
                    var keys = server.Keys(pattern: pattern);
                    var db = _connection.GetDatabase();
                    foreach (var key in keys)
                    {
                        await db.KeyDeleteAsync(key);
                    }
                    Console.WriteLine($"批量删除缓存成功: {pattern}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"批量删除缓存失败 [{pattern}]: {ex.Message}");
                }
            });
        }
    }
}