using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ServiceLocatorTask
{
    public class JsonSaver : ISaver
    {
        private readonly ScoreModel scoreModel;

        public void Save(string path = null)
        {
            File.WriteAllText(path, JsonUtility.ToJson(scoreModel.Value));
        }
    }
}
