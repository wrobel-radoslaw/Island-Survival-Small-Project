using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
  private void Start() 
  {
    // Odblokowanie FPS
    Application.targetFrameRate = -1;
    QualitySettings.vSyncCount = 0;
  }

  public void OpenScene(int index)
    {
        SceneManager.LoadScene(index);   
    }
}
