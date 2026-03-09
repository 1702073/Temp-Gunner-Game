using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public string scene = "scene";

    public void SceneChange()
    {
        SceneManager.LoadScene(scene);
    }

}
