using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

namespace CSC391.Week8
{
    public class GameManager : MonoBehaviour
    {
        public int lives = 3;
        public TMP_Text scoreText;
        public TMP_Text livesText;
        public GameObject endPanel;
        public TMP_Text endText;
        public GameObject pausePanel;
        public bool gameOver = false;
        public bool paused = false;

        public AudioSource sfx;
        public AudioClip hitClip;
        public AudioClip hurtClip;
        public AudioClip loseClip;

        int score = 0;

        void Start()
        {
            Time.timeScale = 1f;
            endPanel.SetActive(false);
            pausePanel.SetActive(false);
            UpdateHud();
        }

        void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }
            if (gameOver)
            {
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    Restart();
                }
                return;
            }
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (paused)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }
        }

        public void Pause()
        {
            paused = true;
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
        }

        public void Resume()
        {
            paused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }

        void Play(AudioClip clip)
        {
            if (sfx != null && clip != null)
            {
                sfx.PlayOneShot(clip);
            }
        }

        public void AddScore(int points)
        {
            score = score + points;
            Play(hitClip);
            UpdateHud();
        }

        public void LoseLife()
        {
            lives = lives - 1;
            Play(hurtClip);
            UpdateHud();
            if (lives <= 0)
            {
                EndGame("GAME OVER");
            }
        }

        void EndGame(string message)
        {
            if (gameOver)
            {
                return;
            }
            gameOver = true;
            Play(loseClip);
            endText.text = message + "\nScore: " + score;
            endPanel.SetActive(true);
        }

        void UpdateHud()
        {
            scoreText.text = "Score: " + score;
            livesText.text = "Lives: " + lives;
        }
    }
}
