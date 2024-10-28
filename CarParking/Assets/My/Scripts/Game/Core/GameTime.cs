using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

namespace Project
{
    public class GameTime : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private float _time;
        private int _index;
        private bool _isPlaying = true;

        private void OnEnable()
        {
            EventBus.Instance.OnWinner += SetTimeOfPassege;
            EventBus.Instance.OnPlaying += Playing;
            EventBus.Instance.OnGetPlaytime += Time;
            EventBus.Instance.OnActivatePlaytimeText += Activate;

            _index = SceneManager.GetActiveScene().buildIndex - OffsetScene.OFFSET_LOGICK;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnWinner -= SetTimeOfPassege;
            EventBus.Instance.OnPlaying -= Playing;
            EventBus.Instance.OnGetPlaytime -= Time;
            EventBus.Instance.OnActivatePlaytimeText -= Activate;
        }

        private void Update() => View();

        private void View()
        {
            if (_isPlaying)
            {
                _time += UnityEngine.Time.deltaTime;

                _text.text = Format.Time(_time, milliseconds: true);
            }
        }

        private void Playing(bool isPlaying) => _isPlaying = isPlaying;

        private float Time()
        {
            _text.enabled = false;

            return _time;
        }

        private void SetTimeOfPassege()
        {
            var timeOfPassed = YandexGame.savesData.TimeOfPassege[_index];

            if (timeOfPassed > _time || timeOfPassed < .1f)
                YandexGame.savesData.TimeOfPassege[_index] = _time;
        }

        private void Activate() => _text.enabled = true;
    }
}