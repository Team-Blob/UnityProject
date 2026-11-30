using System.Collections;
using TMPro;
using UnityEngine;

namespace BlobGame.UI
{
    /// <summary>Shows a non-blocking screen message, then fades it out without pausing gameplay.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class TutorialMessageUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageLabel;

        private Coroutine displayRoutine;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        /// <summary>Replaces the displayed text and restarts its hold and fade timing.</summary>
        public bool Show(string message, float displayDuration, float fadeDuration)
        {
            if (messageLabel == null || string.IsNullOrWhiteSpace(message))
                return false;

            if (displayRoutine != null)
                StopCoroutine(displayRoutine);

            messageLabel.text = message;
            canvasGroup.alpha = 1f;
            displayRoutine = StartCoroutine(DisplayAndFade(
                Mathf.Max(0f, displayDuration), Mathf.Max(0f, fadeDuration)));
            return true;
        }

        private IEnumerator DisplayAndFade(float displayDuration, float fadeDuration)
        {
            float elapsed = 0f;
            while (elapsed < displayDuration)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }

            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                yield return null;
                elapsed += Time.deltaTime;
                canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            }

            canvasGroup.alpha = 0f;
            displayRoutine = null;
        }

        private void OnDisable()
        {
            if (displayRoutine != null)
                StopCoroutine(displayRoutine);

            displayRoutine = null;
            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
        }
    }
}
