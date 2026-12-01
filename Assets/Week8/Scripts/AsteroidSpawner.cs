using System.Collections.Generic;
using UnityEngine;

namespace CSC391.Week8
{
    public class AsteroidSpawner : MonoBehaviour
    {
        public GameObject asteroidPrefab;
        public GameManager manager;
        public float interval = 0.7f;
        public float limit = 12f;
        public int poolSize = 15;

        List<Asteroid> pool = new List<Asteroid>();
        float timer = 0f;

        void Start()
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject a = Instantiate(asteroidPrefab, transform);
                a.SetActive(false);
                Asteroid rock = a.GetComponent<Asteroid>();
                rock.manager = manager;
                pool.Add(rock);
            }
        }

        void Update()
        {
            if (manager.gameOver)
            {
                return;
            }
            timer = timer - Time.deltaTime;
            if (timer <= 0f)
            {
                timer = interval;
                Spawn();
            }
        }

        void Spawn()
        {
            foreach (Asteroid rock in pool)
            {
                if (!rock.gameObject.activeSelf)
                {
                    rock.transform.position = new Vector3(Random.Range(-limit, limit), 0f, 11f);
                    rock.speed = Random.Range(4f, 8f);
                    rock.gameObject.SetActive(true);
                    return;
                }
            }
        }
    }
}
