using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    public class UpgradesWindow : Window
    {
        [SerializeField] private RectTransform scrollContent; 
        [SerializeField] private SkillItemUI skillPrefab;   

        public override void Initialize()
        {
            base.Initialize();
            PopulateSkills();
        }

        private void PopulateSkills()
        {
            foreach (Transform child in scrollContent)
            {
                Destroy(child.gameObject);
            }

            // Используем английские названия, чтобы не было "квадратиков" из-за шрифта
            CreateSkill("Attack Power", "Increases your damage by 10%", 100);
            CreateSkill("Max Health", "Adds +20 extra HP points", 150);
            CreateSkill("Move Speed", "Increases running speed by 15%", 200);
            CreateSkill("Energy Shield", "Gives temporary invulnerability", 500);
            CreateSkill("Double Jump", "Allows you to jump in mid-air", 1000);
            CreateSkill("Vampirism", "Heals you when attacking enemies", 750);
            CreateSkill("Critical Strike", "Chance to deal double damage", 600);
        }

        private void CreateSkill(string title, string description, int cost)
        {
            SkillItemUI skill = Instantiate(skillPrefab, scrollContent);
            skill.Setup(title, description, cost);
        }
    }
}
