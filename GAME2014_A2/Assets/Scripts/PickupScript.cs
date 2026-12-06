using UnityEngine;

public class PickupScript : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.5f, bobSpeed = 1f;
    [System.NonSerialized] public bool canBump = true;
    Vector2 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        if (!canBump)
            return;

        float newYPos = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector2(transform.localPosition.x, newYPos);
    }
}
