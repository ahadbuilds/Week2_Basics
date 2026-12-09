using UnityEngine;
using UnityEngine.InputSystem;

public class RiderMove : MonoBehaviour
{
    Rigidbody rb;
    void Awake() { rb = GetComponent<Rigidbody>(); }
    void FixedUpdate()
    {
        var k = Keyboard.current;
        if (k == null) return;
        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        Vector3 v = new Vector3(x, 0, z).normalized * 5f;
        rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
    }
}
