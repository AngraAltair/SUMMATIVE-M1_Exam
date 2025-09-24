using UnityEngine;

public class DeathRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    public Transform cameraDefaultTransform;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Respawn();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered trigger: " + other.name);
        if (other.CompareTag("FallZone"))
        {
            Respawn();
        }
    }

    void Respawn()
    {
        if (respawnPoint != null)
        {
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                transform.position = respawnPoint.position;
                transform.rotation = Quaternion.Euler(0, -87.815f, 0);
                cc.enabled = true;
            }
            else
            {
                transform.position = respawnPoint.position;
                transform.rotation = Quaternion.Euler(0, -87.815f, 0);
            }

            // Reset camera if reference is set
            if (cameraDefaultTransform != null)
            {
                Camera.main.transform.position = cameraDefaultTransform.position;
                Camera.main.transform.rotation = cameraDefaultTransform.rotation;
            }
        }
        else
        {
            Debug.LogWarning("Respawn Point not assigned in Inspector!");
        }
    }
}