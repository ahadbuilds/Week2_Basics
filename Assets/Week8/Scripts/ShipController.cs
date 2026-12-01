using UnityEngine;
using UnityEngine.InputSystem;

namespace CSC391.Week8
{
    public class ShipController : MonoBehaviour
    {
        public float speed = 12f;
        public float limit = 12f;
        public float fireDelay = 0.25f;
        public GameObject laserPrefab;
        public Transform firePoint;
        public GameManager manager;
        public AudioSource sfx;
        public AudioClip laserClip;

        float cooldown = 0f;

        void Update()
        {
            if (manager.gameOver || manager.paused)
            {
                return;
            }
            if (Keyboard.current == null)
            {
                return;
            }

            float x = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) { x = -1f; }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) { x = 1f; }

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + x * speed * Time.deltaTime, -limit, limit);
            transform.position = pos;

            cooldown = cooldown - Time.deltaTime;
            if (Keyboard.current.spaceKey.isPressed && cooldown <= 0f)
            {
                cooldown = fireDelay;
                Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
                if (sfx != null && laserClip != null)
                {
                    sfx.PlayOneShot(laserClip);
                }
            }
        }
    }
}
