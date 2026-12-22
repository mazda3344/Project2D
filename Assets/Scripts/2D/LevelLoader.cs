using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void LoadFirstLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
