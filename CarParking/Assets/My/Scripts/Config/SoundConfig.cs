using UnityEngine;
using UnityEngine.Audio;

namespace Project
{
    [CreateAssetMenu(fileName = "SoundConfig", menuName = "Config/SoundConfig")]
    public class SoundConfig : ScriptableObject
    {
        [Header("Snapshot")]
        public float Smoothing = .5f;
        public AudioMixerSnapshot GameSnapshot;
        public AudioMixerSnapshot UISnapshot;

        [Header("Mixer")]
        public AudioMixerGroup UIMixer;
        public AudioMixerGroup GameMixer;

        public AudioMixerGroup CarMixer;
        public AudioMixerGroup LineDrawerMixer;

        [Header("Global")]
        public AudioClip MenuMusic;
        public AudioClip GameMusic;

        [Header("UI")]
        public AudioClip ButtonClick;

        [Header("Game")]
        public AudioClip GameOver;
        public AudioClip Win;
        public AudioClip LineDraw;

        [Header("Car")]
        public AudioClip Motor;
        public AudioClip Stop;
        public AudioClip ImmersionInWater;

        [Space(5)] public AudioClip StartIdle;
        public AudioClip Idle;

        [Space(5)] public AudioClip StartMove;
        public AudioClip Move;

        [Header("Conflict", order = 1)]
        public AudioClip ConflictCar;
        public AudioClip ConflictOther;

        [Space(5)] public AudioClip LoudGlass;
        public AudioClip QuietGlass;
    }
}