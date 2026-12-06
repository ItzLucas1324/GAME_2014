using UnityEngine;

public class MovingPlatformScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f, maxDistance = 10.0f, waitTime = 0.5f;
    [SerializeField] private bool isMovingUp = false;
    Rigidbody2D rb;
    Vector2 startPos, endPos, targetPos;
    private float waitTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = rb.position;

        if (isMovingUp)
        {
            endPos = startPos + Vector2.up * maxDistance;
        }
        else
        {
            endPos = startPos + Vector2.down * maxDistance;
        }

        targetPos = endPos;
    }

    void FixedUpdate()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 newPos = Vector2.MoveTowards(rb.position, targetPos, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        if (Vector2.Distance(newPos, targetPos) < 0.01f)
        {
            if (targetPos == endPos)
            {
                targetPos = startPos;
            }
            else
            {
                targetPos = endPos;
            }

            waitTimer = waitTime;
        }
    }
}
