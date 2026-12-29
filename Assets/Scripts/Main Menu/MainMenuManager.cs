using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Main_Menu
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("Main Menu Manager Settings")] 
        [SerializeField] private CanvasGroup startButtonGroup;
        [SerializeField] private float buttonFadeDuration = 0.4f;
        [SerializeField] private UnityEngine.UI.Image fadePanel;
        [SerializeField] private float fadeDuration = 2f;
        [SerializeField] private int nextSceneIndex = 1;
        
        [Header("Audio")]
        [SerializeField] private AudioSource titleSwooshAudio;
        [SerializeField] private AudioSource[] ambientSounds = Array.Empty<AudioSource>();
        
        [Header("Clouds Settings")]
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private RectTransform[] clouds;
        [SerializeField] private float minCloudDuration = 1.5f;
        [SerializeField] private float maxCloudDuration = 2.8f; 
        [SerializeField] private float offscreenPadding = 100f;
        
        [Header("Game Title Settings")]
        [SerializeField] private RectTransform gameTitle;
        [SerializeField] private float titleMoveDuration = 2f;
        [SerializeField] private float titleHoldDuration = 3f;
        [SerializeField] private float titleDelayAfterClouds = 0.8f;
        
        private bool _hasStarted;
        private float[] _initialVolumes;

        private void Start()
        {
            SaveInitialVolumes();
            SetScreenAndAudio(1f, 0f);
            StartCoroutine(FadeScreenAndAudio(0f, 1f, fadeDuration));
        }
        
        public void OnClickPlay()
        {
            if (_hasStarted) return;
            _hasStarted = true;
            Cursor.visible = false;
            StartCoroutine(PlayIntro());
        }
        private IEnumerator PlayIntro()
        {
            StartCoroutine(StartButtonFade());
            StartCoroutine(MoveClouds());
            yield return new WaitForSeconds(titleDelayAfterClouds);
            yield return StartCoroutine(MoveGameTitle());
            yield return new WaitForSeconds(titleHoldDuration);
            yield return StartCoroutine(FadeScreenAndAudio(1f, 0f, fadeDuration));
            SceneManager.LoadScene(nextSceneIndex);
        }
        private IEnumerator StartButtonFade()
        {
            if(!startButtonGroup) yield break;
            
            startButtonGroup.blocksRaycasts = false;
            
            float elapsedTime = 0f;

            while (elapsedTime < buttonFadeDuration)
            {
                elapsedTime += Time.deltaTime;
                startButtonGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / buttonFadeDuration);
                yield return null;
            }

            startButtonGroup.alpha = 0;
            startButtonGroup.interactable = false;
        }
        private IEnumerator MoveClouds()
        {
            if (clouds == null || clouds.Length == 0) yield break;
            
            Vector2[] startPositions = new Vector2[clouds.Length];
            Vector2[] targetPositions = new Vector2[clouds.Length];
            float[] durations = new float[clouds.Length];

            float maxDuration = 0f;
            float canvasHeight = canvasRect ? canvasRect.rect.height : Screen.height;
            float halfCanvasHeight = canvasHeight * 0.5f;

            for (int i = 0; i < clouds.Length; i++)
            {
                if (!clouds[i]) continue;
                
                float cloudHeight = clouds[i].rect.height * Mathf.Abs(clouds[i].localScale.y);
                float offscreenY = halfCanvasHeight + cloudHeight + offscreenPadding;
                
                startPositions[i] = clouds[i].anchoredPosition;
                targetPositions[i] = new Vector2(startPositions[i].x, offscreenY);
                durations[i] = Random.Range(minCloudDuration, maxCloudDuration);
                
                if (durations[i] > maxDuration) maxDuration = durations[i];
            }

            float elapsedTime = 0f;
            while (elapsedTime < maxDuration)
            {
                elapsedTime += Time.deltaTime;

                for (int i = 0; i < clouds.Length; i++)
                {
                    if (!clouds[i]) continue;
                    
                    float progress = Mathf.Clamp01(elapsedTime / durations[i]);
                    progress = Mathf.SmoothStep(0f, 1f, progress);
                    clouds[i].anchoredPosition = Vector2.Lerp(startPositions[i], targetPositions[i], progress);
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
            
            while (elapsedTime < titleMoveDuration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = Mathf.Clamp01(elapsedTime / titleMoveDuration);
                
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
        private IEnumerator FadeScreenAndAudio(float targetAlpha, float targetVolume, float duration)
        {
            float startAlpha = fadePanel.color.a;
            float[] startVolumes = new float[ambientSounds.Length];

            for (int i = 0; i < ambientSounds.Length; i++)
            {
                if (ambientSounds[i])
                    startVolumes[i] = ambientSounds[i].volume;
            }

            if (fadePanel) fadePanel.raycastTarget = true;

            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsedTime / duration);
                progress = Mathf.SmoothStep(0f, 1f, progress);

                if (fadePanel)
                {
                    Color color = fadePanel.color;
                    color.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
                    fadePanel.color = color;
                }

                for (int i = 0; i < ambientSounds.Length; i++)
                {
                    if (ambientSounds[i])
                        ambientSounds[i].volume = Mathf.Lerp(startVolumes[i], _initialVolumes[i] * targetVolume, progress);
                }

                yield return null;
            }

            SetScreenAndAudio(targetAlpha, targetVolume);
        }
        
        private void SaveInitialVolumes()
        {
            _initialVolumes = new float[ambientSounds.Length];
            for (int i = 0; i < ambientSounds.Length; i++)
            {
                if (ambientSounds[i])
                    _initialVolumes[i] = ambientSounds[i].volume;
            }
        }
        
        private void SetScreenAndAudio(float alpha, float volume)
        {
            if (fadePanel)
            {
                Color color = fadePanel.color;
                color.a = alpha;
                fadePanel.color = color;
                fadePanel.raycastTarget = alpha > 0f;
            }

            for (int i = 0; i < ambientSounds.Length; i++)
            {
                if (ambientSounds[i])
                    ambientSounds[i].volume = _initialVolumes[i] * volume;
            }
        }
    }
}

