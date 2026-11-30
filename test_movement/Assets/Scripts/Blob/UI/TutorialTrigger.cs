using BlobGame.Player;
using UnityEngine;

namespace BlobGame.UI
{
    /// <summary>
    /// Shows this instance's tutorial on the first player entry. Reloading the
    /// scene resets the trigger; text and timing can be overridden per instance.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class TutorialTrigger : MonoBehaviour
    {
        [TextArea(2, 6)]
        [SerializeField] private string message =
            "Move with A/D or the arrow keys.\nPress Space to jump. Hold Left Shift to sprint.";
        [Tooltip("Seconds to keep the message fully visible before fading.")]
        [SerializeField, Min(0f)] private float displayDuration = 5f;
        [Tooltip("Seconds for the message and its background to fade out.")]
        [SerializeField, Min(0f)] private float fadeDuration = 0.5f;
        [Tooltip("Shared screen-message prefab. A view is created only when the scene needs one.")]
        [SerializeField] private TutorialMessageUI messageUIPrefab;

        private bool consumed;

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (consumed || string.IsNullOrWhiteSpace(message))
                return;

            BlobController player = other.attachedRigidbody != null
                ? other.attachedRigidbody.GetComponentInParent<BlobController>()
                : other.GetComponentInParent<BlobController>();
            if (player == null)
                return;

            TutorialMessageUI view = FindFirstObjectByType<TutorialMessageUI>();
            if (view == null && messageUIPrefab != null)
                view = Instantiate(messageUIPrefab);

            if (view != null)
                consumed = view.Show(message, displayDuration, fadeDuration);
        }
    }
}
