using UnityEngine;

public class StartMenuController : MonoBehaviour
{
    public void OnStartClick()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("level1Exam");
    }

    public void OnExitClick()
    {
        Application.Quit();
    }
}
