using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeManager : MonoBehaviour
{
    public void HardMode()
    {
        PlayerPrefs.SetFloat("fallTime", 0.1f);
        PlayerPrefs.SetFloat("fastFallTime", 0.05f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);

    }

    public void NormalMode()
    {
        PlayerPrefs.SetFloat("fallTime", 1f);
        PlayerPrefs.SetFloat("fastFallTime", 0.5f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }

    public void EasyMode()
    {
        PlayerPrefs.SetFloat("fallTime", 2f);
        PlayerPrefs.SetFloat("fastFallTime", 1f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);

    }
    
}
