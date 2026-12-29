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
        [SerializeField] private CanvasGroup uiCanvasGroup;
        [SerializeField] private float uiFadeDuration = 1.5f;
        [SerializeField] private float pauseBeforeReveal = 1.5f;
        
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
            
            if (playerControls) playerControls.enabled = false;
            
            UIManager.Instance.HideDialog();
            
            yield return StartCoroutine(FadeUI(0f, uiFadeDuration));
            
            yield return new WaitForSeconds(pauseBeforeReveal);
            
            cameraReveal.PlayRevealAnimation();
        }
        
        private IEnumerator FadeUI(float targetAlpha, float duration)
        {
            if (!uiCanvasGroup) yield break;

            float startAlpha = uiCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                uiCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            uiCanvasGroup.alpha = targetAlpha;
        }
    }
}
