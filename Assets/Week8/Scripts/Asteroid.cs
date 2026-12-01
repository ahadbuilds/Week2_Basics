using UnityEngine;

namespace CSC391.Week8
{
    public class Asteroid : MonoBehaviour
    {
        public float speed = 6f;
        public GameManager manager;

        void Update()
        {
            transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
            if (transform.position.z < -11f)
            {
                gameObject.SetActive(false);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Laser"))
            {
                manager.AddScore(1);
                Destroy(other.gameObject);
                gameObject.SetActive(false);
            }
            else if (other.CompareTag("Player"))
            {
                manager.LoseLife();
                gameObject.SetActive(false);
            }
        }
    }
}
