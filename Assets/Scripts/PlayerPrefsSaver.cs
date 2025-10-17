using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public class PlayerPrefsSaver : ISaver
    {
        private readonly ScoreModel scoreModel;

        public PlayerPrefsSaver(ScoreModel scoreModel)
        {
            this.scoreModel = scoreModel;
        }

        public void Save(string path = null)
        {
            PlayerPrefs.SetInt("score", scoreModel.Value);
        }
    }
}
