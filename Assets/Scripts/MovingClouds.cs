using System.Collections.Generic;
using UnityEngine;

public class CloudMover2D : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private bool pingPong = false;
    [SerializeField] private float bob = 0.05f;

    [SerializeField] private List<Transform> waypoints = new List<Transform>();

    private int currentIndex = 0;
    private int direction = 1;

    private Vector3 basePosition;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (waypoints.Count < 2)
        {
            enabled = false;    
            return;
        }

        // Initialize position using Rigidbody2D if present to avoid physics conflicts
        if (rb != null)
        {
            rb.position = waypoints[0].position;
            basePosition = (Vector3)rb.position;
        }
        else
        {
            transform.position = waypoints[0].position;
            basePosition = transform.position;
        }
    }

    private void Update()
    {
        // When there's no Rigidbody2D, move in Update using transform
        if (rb == null)
        {
            Move(Time.deltaTime);
            ApplyBob(Time.time);
        }
    }

    private void FixedUpdate()
    {
        // When Rigidbody2D exists, move with MovePosition in FixedUpdate
        if (rb != null)
        {
            Move(Time.fixedDeltaTime);
            ApplyBobFixed(Time.fixedTime);
        }
    }

    private void Move(float delta)
    {
        Vector3 target = waypoints[currentIndex].position;

        basePosition = Vector3.MoveTowards(
            basePosition,
            target,
            speed * delta
        );

        // Tolerance for arrival
        if (Vector3.Distance(basePosition, target) <= 0.001f)
        {
            if (pingPong)
            {
                currentIndex += direction;

                if (currentIndex >= waypoints.Count || currentIndex < 0)
                {
                    direction *= -1;
                    currentIndex += direction * 2;
                }
            }
            else
            {
                currentIndex = (currentIndex + 1) % waypoints.Count;
            }
        }
    }

    private void ApplyBob(float time)
    {
        Vector3 pos = basePosition;
        pos.y += Mathf.Sin(time * 2f) * bob;
        transform.position = pos;
    }

    private void ApplyBobFixed(float fixedTime)
    {
        Vector3 pos = basePosition;
        pos.y += Mathf.Sin(fixedTime * 2f) * bob;
        rb.MovePosition((Vector2)pos);
    }
}
