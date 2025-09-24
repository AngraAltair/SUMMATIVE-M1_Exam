using UnityEngine;

public class EnemyMovementRev : MonoBehaviour
{
    public float speed = 2f;
    public float spread = 3f;


    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;

    }

    void Update()
    {

        float x = Mathf.Sin(Time.time * speed) * spread;
        float y = Mathf.Sin(Time.time * speed) * spread;
        float z = -Mathf.Sin(Time.time * speed) * spread * 0.5f;
        transform.position = startPos + new Vector3(0, 0, z);
        transform.Rotate(0, 0, speed * Time.deltaTime * 90f);

    }
}