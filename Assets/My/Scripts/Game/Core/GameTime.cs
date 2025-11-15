using TMPro;
using UnityEngine;

namespace Project
{
    public class GameTime : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private float _time;
        private bool _isPlaying = true;

        private void OnEnable()
        {
            EventBus.Instance.OnSetTheTimeOfPassed += SetTimeOfPassege;
            EventBus.Instance.OnPlaying += Playing;
            EventBus.Instance.OnGetPlaytime += Time;
            EventBus.Instance.OnActivatePlaytimeText += Activate;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnSetTheTimeOfPassed -= SetTimeOfPassege;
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

        private void SetTimeOfPassege(int index)
        {
            var timeOfPassed = YTools.SaveSystem.Data.TimeOfPassege[index];

            if (timeOfPassed > _time || timeOfPassed < .1f)
                YTools.SaveSystem.Data.TimeOfPassege[index] = _time;
        }

        private void Activate() => _text.enabled = true;
    }
}