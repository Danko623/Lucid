using Interfaces;
using Quest;
using UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Actions
{
    public class HydrantInspection : MonoBehaviour, IInteractable
    {
        [Header("Quest Settings")]
        [SerializeField] private QuestData requiredQuest;
        [SerializeField] private QuestData nextQuest;
        
        [Header("Hydrant Settings")]
        [SerializeField] private bool isBroken;

        private bool _hasBeenInspected;

        public void Interact()
        {
            if (_hasBeenInspected) return;
            
            QuestManager questManager = QuestManager.Instance;
            
            if (!questManager) return;
            
            if (!questManager.IsQuestActive(requiredQuest.questID))
                return;
            
            UIManager uiManager = UIManager.Instance;

            if (isBroken)
            {
                bool completed = questManager.CompleteQuest(requiredQuest.questID);

                if (!completed) return;
                
                questManager.CloseQuest(requiredQuest.questID);
                
                _hasBeenInspected = true;
                
                questManager.StartQuest(nextQuest.questID);

                if (uiManager)
                {
                    uiManager.ShowNotification("Našiel si pokazený hydrant!");
                }
            }
            else
            {
                if (uiManager)
                {
                    uiManager.ShowNotification("Tento hydrant sa zdá byť v poriadku.");
                }
            }
        }
    }
}