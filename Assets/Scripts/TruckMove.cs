using UnityEngine;

public class TruckMove : MonoBehaviour
{
    void Update()
    {
        transform.position += Vector3.forward * 3f * Time.deltaTime;
        if (transform.position.z > 17f)
            transform.position = new Vector3(2f, 0f, -14f);
    }
}
