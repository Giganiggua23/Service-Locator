using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ServiceLocatorTask
{
    public class DOTweenFadeService : IFadeService
    {
        public void FadeIn(CanvasGroup canvasGroup, float duration)
        {
            canvasGroup.DOFade(1f, duration);
        }

        public void FadeOut(CanvasGroup canvasGroup, float duration)
        {
            canvasGroup.DOFade(0f, duration);
        }
    }
}