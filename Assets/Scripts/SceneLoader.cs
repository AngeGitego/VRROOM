using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Called when Start button is clicked
    public void LoadMainScene()
    {
        SceneManager.LoadScene("MainScene");
    }
}
