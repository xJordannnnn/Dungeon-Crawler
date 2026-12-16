/*
 * Reference
 * Adapted from: "Player Tracking and Camera Bounds - Top Down Unity 2D #4" by Game Code Library (YouTube)
 * URL: https://youtu.be/kV9rVinFyAk
 * 
 * Modifications: Cinemachine Confiner 2D adjusts its Lens size based on the room the player enters, changing it so the screen fills the room full without cutting out.
 * Many of the camera boundary code was adapted from the original tutorial, but adjusted to fit the new Cinemachine version and the new camera boundary system.
 */

using Unity.Cinemachine;
using UnityEngine;

public class transitionLevel : MonoBehaviour
{
    [SerializeField] PolygonCollider2D boundaryCollider;
    [SerializeField] Direction direction;
    [SerializeField] float lensSize = 9f;
    [SerializeField] CinemachineCamera cin_camera;
    enum Direction { Up, Down, Left, Right }
    CinemachineConfiner2D confiner2D;

    private void Awake()
    {
        confiner2D = FindAnyObjectByType<CinemachineConfiner2D>();

        if (confiner2D != null)
        {
            cin_camera = confiner2D.GetComponent<CinemachineCamera>();
        }

        if (cin_camera == null)
        {
            cin_camera = FindAnyObjectByType<CinemachineCamera>();
        }
        // the camera boundary stuff is kept in the transitionLevel script because it is only needed when the player enters the trigger, and not when the scene starts.
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        { 
            if (cin_camera != null && lensSize > 0f)
            {
                var lens = cin_camera.Lens;
                lens.OrthographicSize = lensSize;
                cin_camera.Lens = lens;
            }

            if (confiner2D != null)
            {
                confiner2D.BoundingShape2D = boundaryCollider;
                confiner2D.InvalidateLensCache();
                confiner2D.InvalidateBoundingShapeCache();
            }

            // JORDAN'S COMMENTING WAS REMOVED AND ADJUSTED FOR THE NEW CINEMACHINE VERSION, BUT THE CODE BELOW IS WHAT WAS USED BEFORE AND MAY BE USEFUL FOR REFERENCE
            //confiner.BoundingShape2D = boundaryCollider;
            //confiner.InvalidateBoundingShapeCache();
            playerposUpdate(collision.gameObject);
            // a lot of this code is to update the camera boundary (unity changed some things and it was a pain to get this working)
        }
    }

    private void playerposUpdate(GameObject player)
    {
        Vector3 newPosition = player.transform.position;

        switch (direction)
        {
            case Direction.Up:
                newPosition.y += 2;
                break;
            case Direction.Down:
                newPosition.y -= 2;
                break;
            case Direction.Left:
                newPosition.x -= 2;
                break;
            case Direction.Right:
                newPosition.x += 2;
                break;
        }
        player.transform.position = newPosition;
        // the code above is to push the character ahead to the next room without triggering the boundary collider on accident from the room opposite they just entered in
    }
}
