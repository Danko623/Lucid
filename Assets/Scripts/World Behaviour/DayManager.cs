using System.Collections;
using Player;
using Quest;
using UnityEngine;
using UnityEngine.Rendering;
namespace World_Behaviour
{
    public class DayManager : MonoBehaviour
    {
        [Header("Day Manager Settings")]
        [SerializeField] PlayerControls playerControls;
        [SerializeField] private RectTransform topEyelid;
        [SerializeField] private RectTransform bottomEyelid;
        [SerializeField] private CanvasGroup uiCanvasGroup;
        [SerializeField] private float uiFadeDuration = 0.5f;
        
        [Header("Quest Settings")]
        [SerializeField] private QuestData firefighterQuest;
        [SerializeField] private QuestData postmanQuest;
        [SerializeField] private Transform day2Spawn;
        [SerializeField] private Transform day3Spawn;

        [Header("Wake Up Settings")] 
        [SerializeField] private AnimationCurve wakeUpCurve;
        [SerializeField] private float wakeUpDuration = 3.5f;
        [SerializeField] private float wakeUpDelay = 0.5f;
        
        [Header("Day Transition Settings")]
        [SerializeField] private AnimationCurve sleepCurve;
        [SerializeField] private float sleepDuration = 2f;
        [SerializeField] private AnimationCurve dayWakeUpCurve;
        [SerializeField] private float dayWakeUpDuration = 1.5f;
        [SerializeField] private float delayBetweenDays = 1f;
        
        [Header("Atmosphere Settings")]
        [SerializeField] private Volume wakeUpVolume;
        [SerializeField] private Light sunLight;
        
        [SerializeField] private Vector3 day2SunRotation = new Vector3(10f, 45f, 0f);
        [SerializeField] private Color day2SunColor = new Color(0.95f, 0.72f, 0.55f);
        [SerializeField] private float day2SunIntensity = 0.8f;
        
        [SerializeField] private Vector3 day3SunRotation = new Vector3(5f, 95f, 0f);
        [SerializeField] private Color day3SunColor = new Color(0.68f, 0.74f, 0.85f);
        [SerializeField] private float day3SunIntensity = 0.55f;
        
        [SerializeField] private CharacterController controller;

        private void Start()
        {
            if (QuestManager.Instance) QuestManager.Instance.QuestClosed += TransitionToNextDay;
            
            StartCoroutine(WakeUp());
        }

        private void OnDestroy()
        {
            if (QuestManager.Instance) QuestManager.Instance.QuestClosed -= TransitionToNextDay;
        }

        private IEnumerator WakeUp()
        {
            if (topEyelid && bottomEyelid)
            {
                topEyelid.localScale = new Vector3(1f, 1f, 1f);
                bottomEyelid.localScale = new Vector3(1f, 1f, 1f);
            }

            if (playerControls) playerControls.enabled = false;

            if (uiCanvasGroup) uiCanvasGroup.alpha = 0f;
            
            yield return new WaitForSeconds(wakeUpDelay);

            yield return StartCoroutine(Fade(wakeUpCurve, wakeUpDuration));
            
            StartCoroutine(FadeUI(1f, uiFadeDuration));

            if (playerControls) playerControls.enabled = true;
        }
        
        private void TransitionToNextDay(string questID)
        {
            if (firefighterQuest && questID == firefighterQuest.questID) StartCoroutine(Transition(day2Spawn));
            else if (postmanQuest && questID == postmanQuest.questID) StartCoroutine(Transition(day3Spawn));
        }

        private IEnumerator Transition(Transform spawnPoint)
        {
            yield return new WaitForSeconds(delayBetweenDays);

            if (playerControls) playerControls.enabled = false;

            StartCoroutine(FadeUI(0f, uiFadeDuration));
            
            yield return StartCoroutine(Fade(sleepCurve, sleepDuration));

            if (playerControls && spawnPoint)
            {
                if (controller) controller.enabled = false;

                playerControls.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

                if (controller) controller.enabled = true;

                playerControls.ResetControls();
            }
            
            if (sunLight)
            {
                if (spawnPoint == day2Spawn)
                {
                    sunLight.transform.rotation = Quaternion.Euler(day2SunRotation);
                    sunLight.color = day2SunColor;
                    sunLight.intensity = day2SunIntensity;
                }
                else if (spawnPoint == day3Spawn)
                {
                    sunLight.transform.rotation = Quaternion.Euler(day3SunRotation);
                    sunLight.color = day3SunColor;
                    sunLight.intensity = day3SunIntensity;
                }
            }
            
            yield return new WaitForSeconds(delayBetweenDays);
            
            yield return StartCoroutine(Fade(dayWakeUpCurve, dayWakeUpDuration));
            
            StartCoroutine(FadeUI(1f, uiFadeDuration));
            
            if (playerControls) playerControls.enabled = true;
        }
        
        public IEnumerator Fade(AnimationCurve curve, float duration)
        {
            if (!topEyelid || !bottomEyelid) yield break;
            
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = Mathf.Clamp01(elapsedTime / duration);
                float currentScale = curve.Evaluate(progress);
                
                topEyelid.localScale = new Vector3(1f, currentScale, 1f);
                bottomEyelid.localScale = new Vector3(1f, currentScale, 1f);
                if (wakeUpVolume) wakeUpVolume.weight = currentScale;

                yield return null;
            }
            
            float finalScale = curve.Evaluate(1f);
            topEyelid.localScale = new Vector3(1f, finalScale, 1f);
            bottomEyelid.localScale = new Vector3(1f, finalScale, 1f);
            if (wakeUpVolume) wakeUpVolume.weight = finalScale;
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
