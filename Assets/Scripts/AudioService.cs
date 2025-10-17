using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public class AudioService : IAudioService
    {
        private readonly AudioSource audioSource;

        public AudioService(AudioSource audioSource)
        {
            this.audioSource = audioSource;
        }

        public void PlayOneShot(AudioClip clip)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
