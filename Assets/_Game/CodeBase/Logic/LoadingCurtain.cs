using System.Collections;
using UnityEngine;

namespace CodeBase.Logic
{
    public class LoadingCurtain : MonoBehaviour
    {
        private const float FadeInStep = 0.03f;
        public CanvasGroup curtain;

        private void Awake()
        {
            DontDestroyOnLoad(this);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            curtain.alpha = 1;
        }

        public void Hide()
        {
            StartCoroutine(DoFadeIn());
        }

        private IEnumerator DoFadeIn()
        {
            WaitForSeconds fadeInDelay = new WaitForSeconds(0.03f);
            while (curtain.alpha > 0)
            {
                curtain.alpha -= FadeInStep;
                yield return fadeInDelay;
            }

            gameObject.SetActive(false);
        }
    }
}