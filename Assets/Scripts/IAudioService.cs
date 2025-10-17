using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public interface IAudioService
    {
        void PlayOneShot(AudioClip clip);
    }
}
