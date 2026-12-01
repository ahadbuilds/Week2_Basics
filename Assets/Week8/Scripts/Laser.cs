using UnityEngine;

namespace CSC391.Week8
{
    public class Laser : MonoBehaviour
    {
        public float speed = 25f;

        void Update()
        {
            transform.Translate(0f, 0f, speed * Time.deltaTime, Space.World);
            if (transform.position.z > 12f)
            {
                Destroy(gameObject);
            }
        }
    }
}
