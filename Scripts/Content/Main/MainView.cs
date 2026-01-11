using Project.Base;
using UnityEngine;

using TMPro;

namespace Project.Content.Main
{
    public class MainView : BaseView
    {
        [SerializeField] TMP_Text scoreText;
        public string ScoreText
        {
            set
            {
                if (this.scoreText)
                    this.scoreText.text = value;
            }
            get => this.scoreText ? this.scoreText.text : default;
        }
    }
}
