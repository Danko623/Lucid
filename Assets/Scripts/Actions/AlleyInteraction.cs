using Interfaces;
using Quest;
using UnityEngine;

namespace Actions
{
    public class AlleyInteraction : MonoBehaviour, IInteractable
    {
        [Header("Quest Settings")]
        [SerializeField] private QuestData requiredQuest;
        
        [Header("Alley Settings")]
        [SerializeField] private Light alleyLight;
        [SerializeField] private AudioSource alleyAudio;

        public void Interact()
        {
            if (!requiredQuest) return;

            QuestManager questManager = QuestManager.Instance;
            
            if (!questManager) return;
            
            if (!questManager.IsQuestActive(requiredQuest.questID)) return;

            if (alleyLight)
            {
                alleyLight.enabled = false;
            }

            if (alleyAudio)
            {
                alleyAudio.Stop();
            }

            questManager.CompleteQuest(requiredQuest.questID);
        }
    }
}