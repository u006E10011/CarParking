using System.Collections.Generic;
using UnityEngine;
using YG;

namespace Project
{
    public class GameController : MonoBehaviour
    {
        public List<Route> ReadyRoute { get; private set; } = new();

        private int _countRoute;
        private int _successesFullPark;

        private void Awake()
        {
            _countRoute = GetComponentsInChildren<Route>().Length;
        }

        private void OnEnable()
        {
            EventBus.Instance.OnRegisterRoute += RegisterRoute;
            EventBus.Instance.OnCarEntrisParking += OnCarEntrisParkingHandler;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnRegisterRoute -= RegisterRoute;
            EventBus.Instance.OnCarEntrisParking -= OnCarEntrisParkingHandler;
        }

        private void RegisterRoute(Route route)
        {
            ReadyRoute.Add(route);

            if (ReadyRoute.Count == _countRoute)
                MoveAllCars();
        }

        private void OnCarEntrisParkingHandler(Route route)
        {
            route.Car.Animation.StopDancingAnimation();
            _successesFullPark++;

            if (_successesFullPark == _countRoute)
                Winner();
        }

        private void MoveAllCars()
        {
            ReadyRoute.ForEach(p => p.Car.Animation.Move(p.LinePoints));

            EventBus.Instance.OnIsActiveLineDrawer?.Invoke(false);
            EventBus.Instance.OnPlayMoveCarSound?.Invoke();
        }
        private void Winner()
        {
            EventBus.Instance.OnWinner?.Invoke();
            EventBus.Instance.OnLineIgnoreColliderOnDraw?.Invoke(true);

            SoundController.Instance.Play(LoaderConfig.SoundConfig.Win);

            Leaderboard.SetAllTimeOfPasseg();
            YandexGame.SaveProgress();
        }
    }
}