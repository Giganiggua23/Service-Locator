using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public interface ISaver
    {
        void Save(string path = null);
    }
}
