using UnityEngine;

public class GateTrigger : MonoBehaviour
{
    public Animator gate;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            gate.SetBool("IsOpen", true);
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            gate.SetBool("IsOpen", false);
    }
}
