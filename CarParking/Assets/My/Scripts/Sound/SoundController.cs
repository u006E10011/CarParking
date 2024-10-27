using UnityEngine;

namespace Project
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundController : MonoBehaviour
    {
        public static SoundController Instance { get; private set; }

        [SerializeField] private AudioSource _source;

        private void OnValidate() => _source = _source != null ? _source : GetComponent<AudioSource>();

        private void Awake()
        {
            transform.parent = null;

            if (!Instance)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);

                return;
            }

            Destroy(gameObject);
        }

        public void Play(AudioClip clip) => _source?.PlayOneShot(clip);

        public void Play(AudioClip clip, float pitch = 1)
        {
            _source.pitch = pitch;
            _source?.PlayOneShot(clip);
        }
    }
}