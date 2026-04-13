using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OmniumLessons
{
    public class SkillItemUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Button buyButton;

        public void Setup(string title, string description, int cost)
        {
            titleText.text = title;
            descriptionText.text = description;
            costText.text = cost.ToString() + " XP";
            
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(() => OnBuyClick());
        }

        private void OnBuyClick()
        {
            Debug.Log("Покупаем навык: " + titleText.text);
            // Тут позже добавим логику покупки
        }
    }
}
