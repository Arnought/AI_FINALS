using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{

    public void PlayGame()
    {
        SceneManager.LoadScene("Stage");
    }

    public void Quit()
    {
        Debug.Log("Game Closes.");
        Application.Quit();
    }
}