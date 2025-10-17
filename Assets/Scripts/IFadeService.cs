using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ServiceLocatorTask
{
    public interface IFadeService
    {
        void FadeIn(CanvasGroup canvasGroup, float duration);
        void FadeOut(CanvasGroup canvasGroup, float duration);
    }
}
