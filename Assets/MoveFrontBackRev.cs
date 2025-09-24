using UnityEngine;

public class MoveFrontBackRev : MonoBehaviour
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

        float x = -Mathf.Sin(Time.time * speed) * spread;
        float z = Mathf.Cos(Time.time * speed) * spread * 0.5f;
        transform.position = startPos + new Vector3(x, 0, 0);

    }
}