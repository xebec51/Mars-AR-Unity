using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class backtomenu : MonoBehaviour
{

    // Variabel ini akan diisi nama scene tujuan di Inspector
    public string SceneName;

    public void BackToMenu()
    {
        SceneManager.LoadScene(SceneName);
    }
}