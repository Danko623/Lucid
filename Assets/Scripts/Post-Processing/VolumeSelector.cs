using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Post_Processing
{
    public class VolumeSwitcher : MonoBehaviour
    {
        public Volume globalVolume;
        public VolumeProfile[] profiles;

        private int _currentIndex;
        private void Update()
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                _currentIndex = (_currentIndex + 1) % profiles.Length;
                globalVolume.profile = profiles[_currentIndex];
            }
        }
    }
}
