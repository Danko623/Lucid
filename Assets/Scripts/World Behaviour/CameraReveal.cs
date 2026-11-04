using System.Collections;
using UI;
using UnityEngine;

namespace World_Behaviour
{
    public class CameraReveal : MonoBehaviour
    {
        [Header("Camera Settings")] 
        [SerializeField] private UICrosshair uiCrosshair;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform endPosition;
        [SerializeField] private float duration = 8f;
        
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        public void PlayRevealAnimation()
        {
            SaveStartTransform();
            StartCoroutine(MoveCamera());
        }
        
        private void SaveStartTransform()
        {
            _startPosition = playerCamera.transform.position;
            _startRotation = playerCamera.transform.rotation;
        }

        private IEnumerator MoveCamera()
        {
            uiCrosshair.gameObject.SetActive(false);
            
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                
                float progress = elapsedTime / duration;
                
                progress = Mathf.SmoothStep(0f, 1f, progress);
                
                playerCamera.transform.position = Vector3.Lerp(_startPosition, endPosition.position, progress);
                
                playerCamera.transform.rotation = Quaternion.Slerp(_startRotation, endPosition.rotation, progress);
                
                yield return null;
            }
            
            playerCamera.transform.position = endPosition.position;
            playerCamera.transform.rotation = endPosition.rotation;
        }
    }
}