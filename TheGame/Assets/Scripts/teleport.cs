using UnityEngine;

public class teleport : MonoBehaviour
{
    public GameObject teleportPoint;

    private void OnTriggerEnter(Collider other)
    {
        other.transform.position = teleportPoint.transform.position;
    }


}
