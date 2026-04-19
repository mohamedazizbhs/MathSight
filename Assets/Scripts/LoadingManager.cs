using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    IEnumerator Start()
    {
        // Ne tourne QUE dans la scène Loading
        if (SceneManager.GetActiveScene().name != "Loading")
            yield break;

        Debug.Log("LOADING...");
        yield return new WaitForSeconds(2f);
        Debug.Log("GO MENU");
        SceneManager.LoadScene("Menu"); // mieux que l'index
    }
}