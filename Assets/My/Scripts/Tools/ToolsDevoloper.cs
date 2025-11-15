using UnityEngine;
using System.IO;
using System;

namespace Project
{
    public class ToolsDevoloper : MonoBehaviour
    {
        private const string PATH = "Assets/YandexGame/WorkingData/Editor/SavesEditorYG.json";

        [SerializeField] private bool _enableButton = true;

        [SerializeField] private Vector2 _position;
        [SerializeField] private Vector2 _size;
        [SerializeField] private Vector2 _offset;

//        void Update()
//        {
//#if UNITY_EDITOR
//            if (Input.GetKeyDown(KeyCode.O))
//            {
//                try
//                {
//                    string[] lines = File.ReadAllLines(PATH);

//                    foreach (var line in lines)
//                        Debug.Log(line);
//                }
//                catch (Exception e)
//                {
//                    Debug.Log(e);
//                }
//            }
//#endif
//            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.P))
//                ResetProgress();

//            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Alpha0))
//                PassedAllLevels();
//        }

//        private void ResetProgress()
//        {
//            YandexGame.ResetSaveProgress();
//            YandexGame.SaveProgress();
//        }

//        private void GetTimeOfPassege() => YandexGame.savesData.TimeOfPassege.ForEach(p => Debug.Log("Time of passege: " + p));
//        private void GetPassedLevel() => YandexGame.savesData.PassedLevel.ForEach(p => Debug.Log("Passed level: " + p));
//        private void GetUnlockLevel() => YandexGame.savesData.UnlockedLevel.ForEach(p => Debug.Log("Passed unlocked level: " + p));

//        private void PassedAllLevels()
//        {
//            for (int i = 0; i < YandexGame.savesData.PassedLevel.Count; i++)
//            {
//                YandexGame.savesData.PassedLevel[i] = true;
//                YandexGame.savesData.UnlockedLevel[i] = true;
//                YandexGame.savesData.TimeOfPassege[i] = 33 * 60 + 33;
//            }

//            YandexGame.SaveProgress();
//            EventBus.Instance.OnUpdateLevelState?.Invoke();
//        }

//        private void UnlockedAllLevel()
//        {
//            for (int i = 0; i < YandexGame.savesData.PassedLevel.Count; i++)
//                YandexGame.savesData.UnlockedLevel[i] = true;

//            YandexGame.SaveProgress();
//            EventBus.Instance.OnUpdateLevelState?.Invoke();
//            EventBus.Instance.OnShowEnableEvaluationWindow?.Invoke();
//        }

//        private void OnGUI()
//        {
//            if (!_enableButton)
//                return;

//            if (GUI.Button(new Rect(new Vector2(_position.x + _offset.x, _position.y + _offset.y), _size), "ResetProgress"))
//                ResetProgress();

//            if (GUI.Button(new Rect(new Vector2(_position.x + (_offset.x * 2), _position.y + _offset.y), _size), "PassedAllLevels"))
//                PassedAllLevels();

//            if (GUI.Button(new Rect(new Vector2(_position.x + (_offset.x * 3), _position.y + _offset.y), _size), "UnlockedAllLevel"))
//                UnlockedAllLevel();

//            if (GUI.Button(new Rect(new Vector2(_position.x + (_offset.x * 4), _position.y + _offset.y), _size), "GetTimeOfPassege"))
//                GetTimeOfPassege();

//            if (GUI.Button(new Rect(new Vector2(_position.x + (_offset.x * 5), _position.y + _offset.y), _size), "GetPassedLevel"))
//                GetPassedLevel();

//            if (GUI.Button(new Rect(new Vector2(_position.x + (_offset.x * 6), _position.y + _offset.y), _size), "GetUnlockLevel"))
//                GetUnlockLevel();
//        }
    }
}