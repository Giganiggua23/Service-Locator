using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public class ServiceLocator : IServiceLocator
    {
        private readonly Dictionary<Type, object> services = new();

        public T GetService<T>()
        {
            if (!services.TryGetValue(typeof(T), out object objService))
                throw new KeyNotFoundException($"Service of type {typeof(T).FullName} was not found");

            return (T)objService;
        }

        public void AddService<T>(T service)
        {
            services.Add(typeof(T), service);
        }
    }
}
