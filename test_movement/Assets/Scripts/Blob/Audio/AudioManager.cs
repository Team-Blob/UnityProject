using UnityEngine;

namespace BlobGame.Audio
{
    /// <summary>
    /// Plays shared 2D sound effects. Created on the first playback request and
    /// kept between scenes so sounds can finish after their source object is destroyed.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        private AudioSource soundSource;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            instance = null;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            soundSource = GetComponent<AudioSource>();
            soundSource.playOnAwake = false;
            soundSource.loop = false;
            soundSource.spatialBlend = 0f;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Plays a clip once at the requested volume, allowing overlapping effects.</summary>
        public static void PlaySound(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
                return;

            if (instance == null)
                new GameObject(nameof(AudioManager)).AddComponent<AudioManager>();

            instance.soundSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }
}
