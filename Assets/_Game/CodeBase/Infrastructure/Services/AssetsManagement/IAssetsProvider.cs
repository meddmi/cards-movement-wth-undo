using UnityEngine;

namespace CodeBase.Infrastructure.Services.AssetsManagement
{
    public interface IAssetsProvider : IService
    {
        T Load<T>(string path) where T : Object;
        GameObject Instantiate(string path);
        GameObject Instantiate(string path, Vector3 at);
        GameObject Instantiate(string path, Transform parent);
        GameObject Instantiate(string path, Vector3 at, Transform parent);
        T Instantiate<T>(string path);
        T Instantiate<T>(string path, Vector3 at);
        T Instantiate<T>(string path, Transform parent);
        T Instantiate<T>(string path, Vector3 at, Transform parent);
    }
}