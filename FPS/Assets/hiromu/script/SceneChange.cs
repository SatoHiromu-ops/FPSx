using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void GoGame()
    {
        SceneManager.LoadScene("Game");
    }
}
