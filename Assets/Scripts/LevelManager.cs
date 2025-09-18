using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class LevelManager : MonoBehaviour
{
    public float levelDuration = 10.0f;
    public static bool isGameOver = false;
    public Text timerText;
    public Text gameText;
    public Text scoreText;
    public AudioClip gameOverSFX;
    public AudioClip gameWonSFX;
    public string nextLevel;
    float countDown;
    float levelScore = 0.0f;
    void Start()
    {
        isGameOver = false;
        countDown = levelDuration;
        SetTimerText();
    }
    void Update()
    {
        if (!isGameOver)
        {
            if (countDown > 0.0f)
            {
                countDown -= Time.deltaTime;
            }
            else
            {
                countDown = 0.0f;
                isGameOver = true;
                LevelLost();
            }
            SetTimerText();
        }
    }

    void SetTimerText()
    {
        timerText.text = countDown.ToString("f2");
    }

    public void LevelLost()
    {
        isGameOver = true;
        gameText.text = "GAME OVER!";
        gameText.gameObject.SetActive(true);

        Camera.main.GetComponent<AudioSource>().pitch = 1;
        AudioSource.PlayClipAtPoint(gameOverSFX, Camera.main.transform.position);
        Invoke("LoadCurrentLevel", 2);
        
    }

    public void incrementScore(float pickupValue)
    {
        if(countDown > levelDuration / 2)
        {
            levelScore += pickupValue * 2;
        } else
        {
            levelScore += pickupValue;
        }
        scoreText.text = "Score: " + levelScore.ToString("f2");
    }

    public void LevelBeat()
    {
        isGameOver = true;
        gameText.text = "YOU WIN!";
        gameText.gameObject.SetActive(true);

        Camera.main.GetComponent<AudioSource>().pitch = 2;
        AudioSource.PlayClipAtPoint(gameWonSFX, Camera.main.transform.position);

        if(!string.IsNullOrEmpty(nextLevel))
        {
            Invoke("LoadNextLevel", 2);
        }
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }

    void LoadCurrentLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

