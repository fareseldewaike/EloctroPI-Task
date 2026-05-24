using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Caching
{
    internal class RedisService : IRedisService
    {
        private readonly StackExchange.Redis.IDatabase _database;

        public RedisService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task SetDataAsync<T>(
            string key,
            T value)
        {
            var jsonData = JsonSerializer.Serialize(value);

            await _database.StringSetAsync(
                key,
                jsonData,
                TimeSpan.FromMinutes(1));
        }

        public async Task<T?> GetDataAsync<T>(string key)
        {
            var value = await _database.StringGetAsync(key);

            if (value.IsNullOrEmpty)
                return default;

            return JsonSerializer.Deserialize<T>(value!);
        }

        public async Task RemoveDataAsync(string key)
        {
            await _database.KeyDeleteAsync(key);
        }
    }
}
