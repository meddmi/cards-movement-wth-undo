using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CodeBase.Infrastructure.Services.AssetsManagement
{
    public class AssetsProvider : IAssetsProvider
    {
        public T Load<T>(string path) where T : Object
        {
            return Resources.Load<T>(path);
        }

        public GameObject Instantiate(string path)
        {
            return Object.Instantiate(Load<GameObject>(path));
        }

        public GameObject Instantiate(string path, Vector3 at)
        {
            return Object.Instantiate(Load<GameObject>(path), at, Quaternion.identity);
        }

        public GameObject Instantiate(string path, Transform parent)
        {
            return Object.Instantiate(Load<GameObject>(path), parent);
        }

        public GameObject Instantiate(string path, Vector3 at, Transform parent)
        {
            return Object.Instantiate(Load<GameObject>(path), at, Quaternion.identity, parent);
        }

        public T Instantiate<T>(string path)
        {
            return GetComponent<T>(path, Instantiate(path));
        }

        public T Instantiate<T>(string path, Vector3 at)
        {
            return GetComponent<T>(path, Instantiate(path, at));
        }

        public T Instantiate<T>(string path, Transform parent)
        {
            return GetComponent<T>(path, Instantiate(path, parent));
        }

        public T Instantiate<T>(string path, Vector3 at, Transform parent)
        {
            return GetComponent<T>(path, Instantiate(path, at, parent));
        }

        private static T GetComponent<T>(string path, GameObject instance)
        {
            if (instance.TryGetComponent(out T component))
                return component;

            throw new Exception($"Can't find component of type {typeof(T)} on object from {path}");
        }
    }
}