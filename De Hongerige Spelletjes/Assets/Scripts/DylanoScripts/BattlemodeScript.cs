using UnityEngine;
using UnityEngine.UIElements;

public class BattlemodeScript : MonoBehaviour
{
    public Camera MainCamera;

    private Vector3 MainCameraPosition;
    private Vector3 PlayerPosition;




    private void Start()
    {
        Vector3 mainCameraPosition = MainCameraPosition;
    }

    private void Update()
    {
        Vector3 playerPosition = PlayerPosition;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // move the 2 people as if against eachother

        // move camera to zoom in, after battle zoom it out
        MainCamera.transform.position = new Vector3(PlayerPosition.x, PlayerPosition.y, -10);


        Debug.Log("test " +this);
    }
}