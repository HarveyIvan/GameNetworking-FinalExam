using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MatchEnd : MonoBehaviour
{
    void Start()
    {
        
        Time.timeScale = 1f;

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    
    public void OnReturnToTitlePressed()
    {
        
        SceneManager.LoadScene("TitleScene");
    }
}