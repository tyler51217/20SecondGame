using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    const string sceneToLoad = "Assets/Scenes/SampleScene.unity";
    public void RestartButton()
    {
        PlayerController.timeRemaining = 20f;
        BossController.bossHealth = 10;
        SceneManager.LoadScene(sceneToLoad);
    }

}
