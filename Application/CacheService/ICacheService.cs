using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CacheService
{
    public interface ICacheService
    {
        /// <summary>
        /// 获取缓存数据
        /// </summary>
        T Get<T>(string key);

        /// <summary>
        /// 设置缓存数据
        /// </summary>
        void Set<T>(string key, T value, TimeSpan? expiry = null);

        /// <summary>
        /// 获取或创建缓存
        /// </summary>
        T GetOrCreate<T>(string key, Func<T> factory, TimeSpan? expiry = null);

        /// <summary>
        /// 移除缓存
        /// </summary>
        void Remove(string key);

        /// <summary>
        /// 判断缓存是否存在
        /// </summary>
        bool Exists(string key);

        /// <summary>
        /// 批量移除缓存
        /// </summary>
        void RemoveByPattern(string pattern);
    }
}
