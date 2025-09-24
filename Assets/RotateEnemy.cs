using UnityEngine;

public class RotateEnemy : MonoBehaviour
{
    public float speed = 2f;
    private Vector3 startPos;
    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime * 90f, 0);
    }
}