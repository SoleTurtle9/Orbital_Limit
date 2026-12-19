using UnityEngine;

public class StarMovement : MonoBehaviour
{
    private float speed;
    private float minY;

    public void Initialize(float starSpeed, float minimumY)
    {
        speed = starSpeed;
        minY = minimumY;
    }

    private void Update()
    {
        Move(transform, speed, minY, Time.deltaTime);
    }

    internal static void Move(Transform target, float speed, float minY, float delta)
    {
        Vector3 position = target.position;
        position.y -= speed * delta;
        if (position.y < minY)
            position.y = 5f;
        target.position = position;
    }
}
