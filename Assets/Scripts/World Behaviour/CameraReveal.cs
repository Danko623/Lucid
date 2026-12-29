using System.Collections;
using Post_Processing;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace World_Behaviour
{
    public class CameraReveal : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform endPosition;
        [SerializeField] private float duration = 8f;

        [Header("Final Sun Settings")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Vector3 revealSunRotation = new Vector3(25f, 20f, 0f);
        [SerializeField] private Color revealSunColor = new Color(0.98f, 0.83f, 0.56f); // #FAD390
        [SerializeField] private float revealSunIntensity = 1f;

        [Header("Atmosphere Cleanup")]
        [SerializeField] private VolumeSwitcher volumeSwitcher;
        [SerializeField] private Volume globalVolume;
        [SerializeField] private GameObject fogWalls;
        [SerializeField] private float fogSinkDistance = 20f;
        [SerializeField] private CloudsManager cloudsManager;
        [SerializeField] private float fogDensity = 0.0015f;

        [Header("Blink & Look Down")]
        [SerializeField] private DayManager dayManager;
        [SerializeField] private float blinkDuration = 0.7f;
        [SerializeField] private float lookDownDuration = 1.8f;
        [SerializeField] private float delayBetweenReveal = 2f;
        [SerializeField] private GameObject revealWalls;
        [SerializeField] private float lookDownPitch = 25f;
        [SerializeField] private AnimationCurve blinkCurve = new();

        [Header("Blur Settings")]
        [SerializeField] private float blurInDuration = 0.5f;
        [SerializeField] private float blurStart;
        [SerializeField] private float blurEnd = 10f;

        // Camera
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        // Sun
        private Quaternion _startSunRotation;
        private Quaternion _targetSunRotation;
        private Color _startSunColor;
        private float _startSunIntensity;

        // Fog Walls
        private Vector3 _fogStartPos;
        private Vector3 _fogEndPos;

        // Volume Effects
        private DepthOfField _dof;
        private ChromaticAberration _chromatic;
        private Vignette _vignette;
        private float _startDofStart;
        private float _startDofEnd;
        private float _startChromatic;
        private float _startVignette;

        public void PlayRevealAnimation()
        {
            if (volumeSwitcher) volumeSwitcher.enabled = false;
            SaveStartTransform();
            StartCoroutine(MoveCamera());
        }

        private void SaveStartTransform()
        {
            if (sunLight)
            {
                _startSunRotation = sunLight.transform.rotation;
                _targetSunRotation = Quaternion.Euler(revealSunRotation);
                _startSunColor = sunLight.color;
                _startSunIntensity = sunLight.intensity;
            }

            if (fogWalls)
            {
                _fogStartPos = fogWalls.transform.position;
                _fogEndPos = _fogStartPos + Vector3.down * fogSinkDistance;
            }

            if (globalVolume && globalVolume.profile)
            {
                globalVolume.profile = Instantiate(globalVolume.profile);

                if (globalVolume.profile.TryGet(out _dof))
                {
                    _startDofStart = _dof.active ? _dof.gaussianStart.value : 500f;
                    _startDofEnd = _dof.active ? _dof.gaussianEnd.value : 1000f;
                }

                if (globalVolume.profile.TryGet(out _chromatic) && _chromatic.active)
                    _startChromatic = _chromatic.intensity.value;

                if (globalVolume.profile.TryGet(out _vignette) && _vignette.active)
                    _startVignette = _vignette.intensity.value;
            }

            if (cloudsManager) cloudsManager.PrepareReveal();
        }

        private IEnumerator MoveCamera()
        {
            if (dayManager)
                StartCoroutine(dayManager.Fade(blinkCurve, blinkDuration));

            Quaternion startLocalRot = playerCamera ? playerCamera.transform.localRotation : Quaternion.identity;
            Quaternion targetLocalRot = Quaternion.Euler(lookDownPitch, 0f, 0f);

            float elapsed = 0f;
            float totalDuration = Mathf.Max(lookDownDuration, blurInDuration);

            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;
                
                if (playerCamera)
                {
                    float lookProgress= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / lookDownDuration));
                    playerCamera.transform.localRotation = Quaternion.Slerp(startLocalRot, targetLocalRot, lookProgress);
                }

                yield return null;
            }

            if (playerCamera)
            {
                playerCamera.transform.localRotation = targetLocalRot;
                _startPosition = playerCamera.transform.position;
                _startRotation = playerCamera.transform.rotation;
            }
            
            yield return new WaitForSeconds(delayBetweenReveal);
            
            if (revealWalls) revealWalls.SetActive(true);

            bool hadFog = RenderSettings.fog;
            float startFogDensity = RenderSettings.fogDensity;
            float startFogEnd = RenderSettings.fogEndDistance;
            
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsedTime / duration));

                if (playerCamera && endPosition)
                {
                    playerCamera.transform.position = Vector3.Lerp(_startPosition, endPosition.position, progress);
                    playerCamera.transform.rotation = Quaternion.Slerp(_startRotation, endPosition.rotation, progress);
                }

                if (sunLight)
                {
                    sunLight.transform.rotation = Quaternion.Slerp(_startSunRotation, _targetSunRotation, progress);
                    sunLight.color = Color.Lerp(_startSunColor, revealSunColor, progress);
                    sunLight.intensity = Mathf.Lerp(_startSunIntensity, revealSunIntensity, progress);
                }

                if (fogWalls) fogWalls.transform.position = Vector3.Lerp(_fogStartPos, _fogEndPos, progress);

                if (hadFog)
                {
                    RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, fogDensity, progress);
                    RenderSettings.fogEndDistance = Mathf.Lerp(startFogEnd, 1000f, progress);
                }

                if (_chromatic) _chromatic.intensity.value = Mathf.Lerp(_startChromatic, 0f, progress);
                if (_vignette) _vignette.intensity.value = Mathf.Lerp(_startVignette, 0f, progress);

                if (_dof)
                {
                    _dof.gaussianStart.value = Mathf.Lerp(blurStart, 500f, progress);
                    _dof.gaussianEnd.value = Mathf.Lerp(blurEnd, 1000f, progress);
                }

                if (cloudsManager) cloudsManager.SetRevealProgress(progress);

                yield return null;
            }

            if (playerCamera && endPosition)
                playerCamera.transform.SetPositionAndRotation(endPosition.position, endPosition.rotation);

            if (sunLight)
            {
                sunLight.transform.rotation = _targetSunRotation;
                sunLight.color = revealSunColor;
                sunLight.intensity = revealSunIntensity;
            }

            if (fogWalls) fogWalls.SetActive(false);

            if (hadFog)
            {
                RenderSettings.fogDensity = fogDensity;
                RenderSettings.fogEndDistance = 1000f;
            }

            if (_dof) _dof.active = false;
            if (_chromatic) _chromatic.active = false;
            if (_vignette) _vignette.active = false;
            if (cloudsManager) cloudsManager.FinishReveal();
        }
    }
}