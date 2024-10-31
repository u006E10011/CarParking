using System.Collections.Generic;
using UnityEngine;
using System;

namespace Project
{
    public class EventBus
    {
        private static EventBus _instance;
        public static EventBus Instance { get => _instance ??= new(); }

        // Game
        public Action OnGameOver;
        public Action OnWinner;
        public Action OnNextLevel;
        public Action OnShowEnableEvaluationWindow;
        public Action<bool> OnPlaying;

        // Game technical event
        public Action OnActivatePlaytimeText;
        public Func<float> OnGetPlaytime;
        public Action<int> OnSetTheTimeOfPassed;

        public Action<bool> OnLineIgnoreColliderOnDraw;
        public Action<bool> OnIsActiveLineDrawer;

        // Car and Line to gametime event
        public Action<Route, List<Vector3>> OnParkingLikedToLine;
        public Action<Route> OnRegisterRoute;
        public Action<Route> OnCarEntrisParking;

        // Ads
        public Action OnSkipLevel;

        //UI
        public Action OnUpdateLevelState;

        // Sound
        public Action OnPlayMoveCarSound;
    }
}