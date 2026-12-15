using UnityEngine;
using UnityEngine.SceneManagement;

public class GameInitManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        ApplicationManager.Reset();

        SceneManager.LoadScene(SceneName.UI);
    }
}