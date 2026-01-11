#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_MAIN
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using Project.Base;
using Project.Dodge;

using UnityEngine;

namespace Project.Content.Main
{
    public class Main : ViewProgram<MainView>
    {
        [SerializeField] Simulator simulator;

        void Setup()
        {
            if (null != this.simulator)
            {
                this.simulator.OnFault += this.OnGameOver;
                this.simulator.OnDodge += this.OnDodge;
            }
        }

        void OnDodge(UnityObjectPool<MovableObject>.Element elem)
        {
            if (!this.simulator)
                return;

            var view = this.View;
            if (!view)
                return;

            view.ScoreText = $"Score: {this.simulator.DodgeCount}";
#if LOG_MAIN
            Debug.Log($"MAIN.ON_DODGE:SCORE: {this.simulator.DodgeCount}");
#endif// LOG_MAIN
        }

        void OnGameOver(UnityObjectPool<MovableObject>.Element elem)
        {
#if LOG_MAIN
            Debug.Log($"MAIN.ON_GAMEOVER");
#endif// LOG_MAIN
        }

        void Start() => this.Setup();

        protected override void OnDestroy()
        {
 

            base.OnDestroy();
        }
    }
}

