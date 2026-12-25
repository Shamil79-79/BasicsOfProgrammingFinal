using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public Transform target;
    public float parallaxFactor;

    private Vector3 startPosition;
    private float targetStartX;

    void Start()
    {
        startPosition = transform.position;

        if (target == null)
        {
            target = Camera.main.transform;
        }

        targetStartX = target.position.x;
    }

    void LateUpdate()
    {
        float distanceX = target.position.x - targetStartX;
        float newX = startPosition.x - (distanceX * parallaxFactor);

        transform.position = new Vector3(newX, startPosition.y, startPosition.z);
    }
}
