using Interfaces;
using Quest;
using UnityEngine;

namespace Actions
{
    public class HydrantInteraction : MonoBehaviour, IInteractable
    {
        [Header("Quest Settings")]
        [SerializeField] private QuestData requiredQuest;
        
        [Header("Hydrant Interaction")]
        [SerializeField] private Equipment requiredEquipment;

        private bool _isRepaired;
        
        public void Interact()
        {
            if (_isRepaired) return;
            
            if (!requiredQuest) return;
            
            if (!requiredEquipment) return;
            
           QuestManager questManager = QuestManager.Instance;
           
           if (!questManager) return;

           if (!questManager.IsQuestActive(requiredQuest.questID)) return;
           
           if (!requiredEquipment.IsEquipped) return;
           
           bool questCompleted = questManager.CompleteQuest(requiredQuest.questID);
           
           if (questCompleted)
           {
               _isRepaired = true;
               Destroy(requiredEquipment.gameObject);
           }
        }
    }
}
