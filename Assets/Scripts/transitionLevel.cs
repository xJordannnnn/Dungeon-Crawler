using Unity.Cinemachine;
using UnityEngine;

public class transitionLevel : MonoBehaviour
{
    [SerializeField] PolygonCollider2D boundaryCollider;
    CinemachineConfiner2D confiner;
    [SerializeField] Direction direction;
    enum Direction { Up, Down, Left, Right }

    private void Awake()
    {
        confiner = FindAnyObjectByType<CinemachineConfiner2D>();
        // the camera boundary stuff is kept in the transitionLevel script because it is only needed when the player enters the trigger, and not when the scene starts.
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            //COMMENTED OUT BY JORDAN. This part of the code causes the player to jump between some doorways
            //rather than fluidly walk through This is with CinemachineCamera disabled.
            //confiner.BoundingShape2D = boundaryCollider;
            //confiner.InvalidateBoundingShapeCache();
            //playerposUpdate(collision.gameObject);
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
