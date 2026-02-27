using UnityEngine;

public class QuitTheGame : MonoBehaviour
{
    public void QuitGame()
    {
        // W edytorze Unity:
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Jeśli to zbudowana gra:
            Application.Quit();
        #endif
    }
}