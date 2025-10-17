using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public interface IServiceLocator
    {
        T GetService<T>();
        void AddService<T>(T service);
    }
}
