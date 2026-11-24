using System.Collections;
using UnityEngine;

namespace Main_Menu
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("Main Menu Manager Settings")] 
        [SerializeField] private GameObject startText;
        [SerializeField] private UnityEngine.UI.Image fadePanel;
        [SerializeField] private float fadeDuration = 2f;
        
        [Header("Clouds Settings")]
        [SerializeField] private RectTransform[] clouds;

        [SerializeField] private float minCloudSpeed;
        [SerializeField] private float maxCloudSpeed; 
        [SerializeField] private float cloudDistance = 1000f;
        [SerializeField] private float cloudStopDistance = 10f;
        
        [Header("Game Title Settings")]
        [SerializeField] private RectTransform gameTitle;
        [SerializeField] private float titleDuration = 2f;
        
        private bool _hasStarted;

        private IEnumerator PlayIntro()
        {
            yield return StartCoroutine(MoveClouds());
            yield return StartCoroutine(MoveGameTitle());
            yield return new WaitForSeconds(titleDuration);
            yield return StartCoroutine(FadeOut());
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        }
        
        private IEnumerator MoveClouds()
        {
            bool cloudsMoving = true;

            Vector2[] targetPositions = new Vector2[clouds.Length];
            Vector2[] cloudVelocities = new Vector2[clouds.Length];
            float[] cloudSmoothTimes = new float[clouds.Length];

            for (int i = 0; i < clouds.Length; i++)
            {
                targetPositions[i] = clouds[i].anchoredPosition + Vector2.up * cloudDistance;
                cloudSmoothTimes[i] = Random.Range(minCloudSpeed, maxCloudSpeed);
            }

            while (cloudsMoving)
            {
                cloudsMoving = false;

                for (int i = 0; i < clouds.Length; i++)
                {
                    clouds[i].anchoredPosition = Vector2.SmoothDamp(clouds[i].anchoredPosition, targetPositions[i],ref cloudVelocities[i], cloudSmoothTimes[i]);
                                                                           
                    if (Vector2.Distance(clouds[i].anchoredPosition, targetPositions[i]) > cloudStopDistance)
                    {
                        cloudsMoving = true;
                    }
                }

                yield return null;
            }
        }

        private IEnumerator MoveGameTitle()
        {
            Vector2 startPosition = gameTitle.anchoredPosition;
            Vector2 targetPosition = new Vector2(startPosition.x, 0f);

            float elapsedTime = 0f;

            while (elapsedTime < titleDuration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = elapsedTime / titleDuration;
                progress = Mathf.SmoothStep(0f, 1f, progress);
                
                gameTitle.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, progress);
                
                yield return null;
            }
            
            gameTitle.anchoredPosition = targetPosition;
        }
        
        private IEnumerator FadeOut()
        {
            float elapsedTime = 0;
            Color panelColor = fadePanel.color;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = elapsedTime / fadeDuration;
                
                panelColor.a = Mathf.Lerp(0f, 1f, progress);
                fadePanel.color = panelColor;
                
                yield return null;
            }
            
            panelColor.a = 1f;
            fadePanel.color = panelColor;
        }
        
        public void OnClickPlay()
        {
            if (_hasStarted) return;
            _hasStarted = true;
            startText.SetActive(false);
            StartCoroutine(PlayIntro());
        }
    }
}

