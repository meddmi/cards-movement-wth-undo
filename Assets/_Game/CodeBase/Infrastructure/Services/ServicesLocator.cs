using System;
using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Infrastructure.Services
{
    public class ServicesLocator
    {
        private readonly Dictionary<Type, IService> _services = new();

        private static ServicesLocator _container;

        public static ServicesLocator Container => _container ??= new ServicesLocator();

        public bool IsInitialized => _services.Count > 0;

        public void RegisterSingle<TService>(TService implementation) where TService : IService
        {
            Type type = typeof(TService);
            _services[type] = implementation;
        }

        public TService Single<TService>() where TService : IService
        {
            if (_services.TryGetValue(typeof(TService), out IService service))
            {
                return (TService)service;
            }

            Debug.LogError($"Service of type {typeof(TService)} has not registered yet.");
            return default;
        }

        public void DisposeAll()
        {
            Debug.Log("Dispose all services");
            
            foreach (KeyValuePair<Type, IService> kv in _services)
            {
                if (kv.Value is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            _services.Clear();
        }
    }
}