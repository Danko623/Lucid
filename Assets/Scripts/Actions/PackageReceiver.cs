using Quest;
using UnityEngine;
using UnityEngine.Serialization;

namespace Actions
{
    public class PackageReceiver : MonoBehaviour
    {
        [FormerlySerializedAs("deliveryQuest")]
        [Header("Quest Settings")]
        [SerializeField] private QuestData requiredQuest;
        public QuestData RequiredQuest => requiredQuest;
        
        [Header("Required Equipment")]
        [SerializeField] private Equipment package;
        public bool HasCorrectPackage => package && package.IsEquipped;

        public bool CompleteDelivery()
        {
            if (!package || !requiredQuest) return false;
            
            if (!package.IsEquipped) return false;
            
            QuestManager questManager = QuestManager.Instance;
            
            if (!questManager) return false;
            
            if (!questManager.IsQuestActive(requiredQuest.questID)) return false;
            
            bool questCompleted = questManager.CompleteQuest(requiredQuest.questID);

            if (questCompleted)
            {
                Destroy(package.gameObject);
                return true;
            }
            
            return false;
        }
    }
}