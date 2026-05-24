using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Interfaces
{
    public interface IRedisService
    {
        Task SetDataAsync<T>(string key, T value);

        Task<T?> GetDataAsync<T>(string key);

        Task RemoveDataAsync(string key);
    }
}
