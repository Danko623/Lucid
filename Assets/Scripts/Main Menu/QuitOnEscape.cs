using UnityEngine;
using UnityEngine.InputSystem;

namespace Main_Menu
{
    public class QuitOnEscape : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Application.Quit();
            }
        }
    }
}