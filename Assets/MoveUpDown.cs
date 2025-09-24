using UnityEngine;

public class MoveUpDown : MonoBehaviour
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

        float y = Mathf.Sin(Time.time * speed) * spread;
        transform.position = startPos + new Vector3(0, y, 0);

    }
}