using UnityEngine;

public class ParallaxBackground : HungMonoBehaviour
{
    [SerializeField] public float speedLayer;

    private Camera mainCam;
    private Vector3 startPos;
    protected override void Start()
    {
        mainCam = Camera.main;
        startPos = mainCam.transform.position;
    }

    private void FixedUpdate()
    {
        Vector3 position = startPos;
        position += speedLayer * (mainCam.transform.position - startPos);
        position.z = 0;
        transform.position = position;
    }
}
