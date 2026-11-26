using System.Collections;
using UnityEngine;

namespace Main_Menu
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("Main Menu Manager Settings")] 
        [SerializeField] private GameObject startButton;
        [SerializeField] private CanvasGroup startButtonGroup;
        [SerializeField] private float buttonFadeDuration = 0.4f;
        [SerializeField] private UnityEngine.UI.Image fadePanel;
        [SerializeField] private float fadeDuration = 2f;
        
        [Header("Audio")]
        [SerializeField] private AudioSource titleSwooshAudio;
        
        [Header("Clouds Settings")]
        [SerializeField] private RectTransform[] clouds;

        [SerializeField] private float minCloudSpeed;
        [SerializeField] private float maxCloudSpeed; 
        [SerializeField] private float cloudDistance = 1000f;
        [SerializeField] private float cloudStopDistance = 10f;
        
        [Header("Game Title Settings")]
        [SerializeField] private RectTransform gameTitle;
        [SerializeField] private float titleSpeed = 2f;
        [SerializeField] private float titleDuration = 3f;
        
        private bool _hasStarted;

        private IEnumerator PlayIntro()
        {
            StartCoroutine(StartButtonFade());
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
            bool swooshPlayed = false;
            
            while (elapsedTime < titleSpeed)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = elapsedTime / titleSpeed;
                
                progress = Mathf.SmoothStep(0f, 1f, progress);
                
                gameTitle.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, progress);
                
                if (!swooshPlayed && progress >= 0.2f)
                {
                    if (titleSwooshAudio)
                        titleSwooshAudio.Play();

                    swooshPlayed = true;
                }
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

        private IEnumerator StartButtonFade()
        {
            float elapsedTime = 0f;

            startButtonGroup.interactable = false;

            while (elapsedTime < buttonFadeDuration)
            {
                elapsedTime += Time.deltaTime;

                float progress = elapsedTime / buttonFadeDuration;

                startButtonGroup.alpha = Mathf.Lerp(1f, 0f, progress);

                yield return null;
            }

            startButtonGroup.alpha = 0f;
        }
        public void OnClickPlay()
        {
            if (_hasStarted) return;
            _hasStarted = true;
            StartCoroutine(PlayIntro());
        }
    }
}

