using BlobGame.Player;
using UnityEngine;

namespace BlobGame.Audio
{
    /// <summary>
    /// Plays a configured sound when a player enters an existing 2D trigger.
    /// Clip and volume belong to the prefab or its individual scene instance.
    /// </summary>
    public sealed class TriggerAudio : MonoBehaviour
    {
        [Tooltip("Sound played when a player enters this object's 2D trigger.")]
        [SerializeField] private AudioClip audioClip;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<BlobController>() != null)
                Play();
        }

        /// <summary>Also available to a pickup script when it confirms a successful pickup.</summary>
        public void Play()
        {
            AudioManager.PlaySound(audioClip, volume);
        }
    }
}
