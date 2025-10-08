using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{
    GameObject canvas;
    private float timeLeft;
    private float timeToDo = 5f;
    private void Awake()
    {
        canvas = GameObject.FindGameObjectWithTag("UI");
        canvas.SetActive(false);
        timeLeft = timeToDo;
    }
    private void GameEnd()
    {
        

        if (GameOverScript1.Status.GameOver)
        {   
            timeLeft -= Time.deltaTime;
            if (timeLeft < 0) {  
                SceneManager.LoadScene("EndScene");
                GameOverScript1.Status.GameOver = false;
            }
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (GameOverScript1.Status.GameOver == true) canvas.SetActive(true);

        GameEnd();
    }
    
}
