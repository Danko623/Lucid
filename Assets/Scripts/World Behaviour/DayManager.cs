using System.Collections;
using Player;
using Quest;
using UnityEngine;
using UnityEngine.UI;

namespace World_Behaviour
{
    public class DayManager : MonoBehaviour
    {
        [Header("Day Manager Settings")]
        [SerializeField] PlayerControls playerControls;
        [SerializeField] private Image fadePanel;
        [SerializeField] private float fadeDuration = 2f;
        [SerializeField] private QuestData firefighterQuest;
        [SerializeField] private QuestData postmanQuest;
        [SerializeField] private Transform day2Spawn;
        [SerializeField] private Transform day3Spawn;

        private void OnEnable()
        {
            QuestManager.Instance.QuestClosed += TransitionToNextDay;
        }
        
        private void TransitionToNextDay(string questID)
        {
            if (questID == firefighterQuest.questID) StartCoroutine(Transition(day2Spawn));
            else if (questID == postmanQuest.questID) StartCoroutine(Transition(day3Spawn));
        }

        private IEnumerator Transition(Transform spawnPoint)
        {
            yield return new WaitForSeconds(5f);
            
            playerControls.enabled = false;
            
            yield return StartCoroutine(Fade(1f));
            
            CharacterController controller = playerControls.GetComponent<CharacterController>();
            
            controller.enabled = false;
            
            playerControls.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            
            controller.enabled = true;
            
            playerControls.ResetControls();
            
            yield return StartCoroutine(Fade(0f));
            
            playerControls.enabled = true;
        }
        
        private IEnumerator Fade(float targetAlpha)
        {
            float elapsedTime = 0f;

            Color panelColor = fadePanel.color;
            float startAlpha = panelColor.a;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress =  elapsedTime / fadeDuration;
                
                panelColor.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
                fadePanel.color = panelColor;
                
                yield return null;
            }
            
            panelColor.a = targetAlpha;
            fadePanel.color = panelColor;
        }
    }
}
