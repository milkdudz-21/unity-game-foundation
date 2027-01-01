using System;
using System.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Foundation.Systems
{
    public sealed class Lease<T> : IDisposable
    {
        readonly AsyncOperationHandle<T> handle;
        bool disposed;
        internal Lease(AsyncOperationHandle<T> handle) => this.handle = handle;
        public T Value => disposed ? throw new ObjectDisposedException(nameof(Lease<T>)) : handle.Result;
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Addressables.Release(handle);
        }
    }

    public sealed class AssetsService
    {
        public async Task<Lease<T>> Load<T>(string key)
        {
            var op = Addressables.LoadAssetAsync<T>(key);
            try
            {
                await op.Task;
                if (op.Status != AsyncOperationStatus.Succeeded)
                    throw op.OperationException ?? new InvalidOperationException(key);
                return new Lease<T>(op);
            }
            catch
            {
                if (op.IsValid()) Addressables.Release(op);
                throw;
            }
        }
    }
}
