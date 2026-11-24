using System.Collections;
using Player;
using Quest;
using UI;
using UnityEngine;

namespace World_Behaviour
{
    public class RevealManager : MonoBehaviour
    {
        [Header("Reveal Manager Settings")]
        [SerializeField] private QuestData requiredQuest;
        [SerializeField] private PlayerControls playerControls;
        [SerializeField] private CameraReveal cameraReveal;
        
        private void Start()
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
            StartCoroutine(ShowMonologue());
        }

        private IEnumerator ShowMonologue()
        {
            yield return new WaitForSeconds(4f);
            
            UIManager.Instance.ShowDialog("Čo sa tu deje?");
            
            yield return new WaitForSeconds(3f);
            
            playerControls.enabled = false; 
            
            yield return new WaitForSeconds(1.5f);
            
            UIManager.Instance.HideDialog();

            cameraReveal.PlayRevealAnimation();
        }
    }
}
