using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PressPlayButton()
    {
        SceneManager.LoadSceneAsync(2);
    }

    public void PressBackButton()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void PressAccountButton()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void PressMenuButton()
    {
        SceneManager.LoadSceneAsync(0);
    }
}
