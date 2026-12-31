using System.ComponentModel.Design.Serialization;
using TMPro;
using UnityEngine;

namespace TeamTen
{
    public class DisplayText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tmp;
        [SerializeField] private Conductor con;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            tmp.text = "Crack the nuts!";
        }


        public void showScore(int score, int scoreNeeded)
        {
            tmp.text = $"Crack the nuts!\nNuts cracked: {score}/{scoreNeeded}";
        }

        public void showWin()
        {
            tmp.text = "Congrats!";
        }

        public void showLose()
        {
            tmp.text = "Too bad!";
        }
    }

}
