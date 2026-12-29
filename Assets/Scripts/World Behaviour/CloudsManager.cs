using UnityEngine;

namespace World_Behaviour
{
    public class CloudsManager : MonoBehaviour
    {
        [Header("Clouds Manager Settings")]
        [SerializeField] private GameObject cloudsParent; 
        [SerializeField] private float driftSpeed = 0.25f;  
        [SerializeField] private float driftDistance = 12f; 

        [Header("Camera Reveal")]
        [SerializeField] private float partDistance = 250f; 
        [SerializeField] private bool disableAfterReveal = true;

        private Transform[] _clouds;
        private Vector3[] _basePos;
        private Vector3[] _revealStartPos;
        private Vector3[] _revealEndPos;
        private bool _isRevealing;

        private void Awake()
        {
            if (!cloudsParent) return;
            
            int count = cloudsParent.transform.childCount;
            _clouds = new Transform[count];
            _basePos = new Vector3[count];
            _revealStartPos = new Vector3[count];
            _revealEndPos = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                _clouds[i] = cloudsParent.transform.GetChild(i);
                _basePos[i] = _clouds[i].position;
            }
        }

        private void Update()
        {
            if (_isRevealing || _clouds == null) return;

            for (int i = 0; i < _clouds.Length; i++)
            {
                float wave = Mathf.Sin(Time.time * driftSpeed + i);
                float offset = wave * driftDistance;
     
                Vector3 direction = (i % 2 == 0) ? Vector3.right : Vector3.forward;

                _clouds[i].position = _basePos[i] + direction * offset;
            }
        }

        public void PrepareReveal()
        {
            if (!cloudsParent || _clouds == null) return;

            _isRevealing = true; 
            float centerX = cloudsParent.transform.position.x;

            for (int i = 0; i < _clouds.Length; i++)
            {
                Transform cloud = _clouds[i];
                float side = cloud.position.x < centerX ? -1f : 1f;

                _revealStartPos[i] = cloud.position;
                _revealEndPos[i] = cloud.position + Vector3.forward * (side * partDistance);
            }
        }

        public void SetRevealProgress(float progress)
        {
            if (_clouds == null) return;

            for (int i = 0; i < _clouds.Length; i++)
            {
                _clouds[i].position = Vector3.Lerp(_revealStartPos[i], _revealEndPos[i], progress);
            }
        }

        public void FinishReveal()
        {
            SetRevealProgress(1f);
            _isRevealing = false;

            if (disableAfterReveal && cloudsParent)
            {
                cloudsParent.SetActive(false);
            }
        }
    }
}