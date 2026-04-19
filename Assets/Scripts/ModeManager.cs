using UnityEngine;

public class ModeManager : MonoBehaviour
{
    public GameObject mode1UI;
    public GameObject mode2UI;

    void Start()
    {
        int mode = PlayerPrefs.GetInt("mode", 1);

        if (mode == 1)
        {
            mode1UI.SetActive(true);
            mode2UI.SetActive(false);
        }
        else
        {
            mode1UI.SetActive(false);
            mode2UI.SetActive(true);
        }
    }
}