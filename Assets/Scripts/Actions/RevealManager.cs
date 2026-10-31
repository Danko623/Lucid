using Quest;
using UnityEngine;

namespace Actions
{
    public class RevealManager : MonoBehaviour
    {
        [Header("Quest Settings")]
        [SerializeField] private QuestData requiredQuest;
        
        private void OnEnable()
        {
            if (QuestManager.Instance) QuestManager.Instance.QuestClosed += OnQuestClosed;
        }

        private void OnDisable()
        {
            if (QuestManager.Instance) QuestManager.Instance.QuestClosed -= OnQuestClosed;
        }

        private void OnQuestClosed(string questID)
        {
            if (requiredQuest && requiredQuest.questID == questID)
            {
                StartReveal();
            }
        }
        
        private void StartReveal()
        {
            Debug.Log("Revealing");
        }
    }
}
