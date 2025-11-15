using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using YG;

using static UnityEngine.SceneManagement.SceneManager;

namespace Project
{
    public enum Scene
    {
        Next = -2,
        Current = -1,
        Lobby = 0,
        MainMenu = 1,
    }

    public static class SceneLoader
    {
        public static CancellationTokenSource Cts = new();
        public static CancellationToken Token = Cts.Token;

        public static async UniTask LoadAsync(Scene scene, float delay = 0)
        {
            Cancel();

            Cts = new();
            Token = Cts.Token;

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: Token);

                if (scene == Scene.Current)
                {
                    LoadScene(GetActiveScene().buildIndex);
                    return;
                }
                else if (scene == Scene.Next)
                {
                    int index = 0;

                    if (YandexGame.savesData.PassedLevel[^1] != true)
                        index = YandexGame.savesData.PassedLevel[0] == true ? YandexGame.savesData.PassedLevel.FindIndex(p => p == false) : 0;

                    LoadScene(index + OffsetScene.OFFSET_LOGICK);

                    return;
                }

                LoadScene((int)scene);
            }
            catch (OperationCanceledException) { }
        }

        public static async UniTask LoadAsync(int index, float delay = 0)
        {
            Cancel();

            Cts = new();
            Token = Cts.Token;

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: Token);
                LoadScene(index);
            }
            catch (OperationCanceledException) { }
        }

        public static async UniTask LoadNextSceneAsync(float delay = 0)
        {
            Cancel();

            Cts = new();
            Token = Cts.Token;

            try
            {
                int next = GetActiveScene().buildIndex + 1;

                if (next < sceneCountInBuildSettings)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: Token);

                    LoadScene(next);
                }
                else
                    await LoadAsync(Scene.MainMenu, LoaderConfig.DelayLoadSceneConfig.DelayToWin);
            }
            catch (OperationCanceledException) { }

        }

        private static void Cancel()
        {
            if (Cts != null && Cts.IsCancellationRequested == false)
            {
                Cts.Cancel();
                Cts.Dispose();
                Cts = null;
            }
        }

        public static void LoadSceneToIndex(int index) => LoadScene(index);
    }

    public static class OffsetScene
    {
        public const int OFFSET_VIEW = 1;
        public const int OFFSET_LOGICK = 2;
    }
}