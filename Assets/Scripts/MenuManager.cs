using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void Mode1()
    {
        PlayerPrefs.SetInt("mode", 1);
        SceneManager.LoadScene("ARScene");
    }

    public void Mode2()
    {
        PlayerPrefs.SetInt("mode", 2);
        SceneManager.LoadScene("ARScene");
    }
    public void QuizMode()
    {
        PlayerPrefs.SetInt("mode", 3);
        SceneManager.LoadScene("ARScene");
    }
}