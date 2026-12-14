using UnityEngine;

public class PixelPerfectTestScript : MonoBehaviour
{
    private float speed = 1f;
    void Update()
    {
        transform.position += new Vector3(1,-1,0) * speed * Time.deltaTime;
    }
}
