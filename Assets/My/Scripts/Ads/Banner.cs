using System;
using Cysharp.Threading.Tasks;
using Mycom.Target.Unity.Ads;
using UnityEngine;

public class Banner : MonoBehaviour
{
    private MyTargetView _myTargetView;
    private InterstitialAd _interstitialAd;
    private readonly object _syncRoot = new object();

    private async void Start()
    {
        LoadBanner();

        await UniTask.Delay(TimeSpan.FromSeconds(5));

        InitAd();
    }

#region BannerMethods
    private void LoadBanner()
    {
        if (_myTargetView != null)
        {
            return;
        }
        lock (_syncRoot)
        {
            if (_myTargetView != null)
            {
                return;
            }

            _myTargetView = new MyTargetView(0);
            _myTargetView.AdLoadFailed += OnAdLoadFailed;
            _myTargetView.AdLoadCompleted += OnAdLoadCompleted;
            _myTargetView.Load();
        }
    }

    private void OnAdLoadCompleted(object sender, EventArgs eventArgs)
    {
        _myTargetView.X = 0;
        _myTargetView.Y = 0;
        _myTargetView.Start();
    }

    private void OnDestroy()
    {
        if (_myTargetView == null)
        {
            return;
        }
        lock (_syncRoot)
        {
            if (_myTargetView == null)
            {
                return;
            }
            _myTargetView.Dispose();
            _myTargetView = null;
        }
    }
#endregion

    private void InitAd()
    {
        _interstitialAd = new InterstitialAd(0);

        _interstitialAd.AdLoadCompleted += OnLoadCompleted;
        _interstitialAd.AdVideoCompleted += OnAdVideoCompleted;
        _interstitialAd.AdLoadFailed += OnAdLoadFailed;

        _interstitialAd.Load();
    }

    private void OnLoadCompleted(object sender, EventArgs e)
    {
        Debug.Log("[TEST] OnLoadCompleted");

        _interstitialAd.Show();
    }

    private void OnAdVideoCompleted(object sender, EventArgs e)
    {
        YTools.SaveSystem.Data.UnlockedLevel.ForEach(p => p = true);
        YTools.SaveSystem.Save();
        Debug.Log("[TEST] OnAdVideoCompleted");
    }

    private void OnAdLoadFailed(object sender, ErrorEventArgs e)
    {
        Debug.Log("OnAdLoadFailed: " + e.Message);
    }
}
