using UnityEngine;


public class PointToCursor : MonoBehaviour
{
    
    private Camera cam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        cam = Camera.main;
    }

    //UPDATED BY JORDAN. Changed to stop the player spinning with the mouse position
    //It does not look right with the sprite on
    // Update is called once per frame
    private void Update()
    {
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - transform.position;
        float angleRadiant = Mathf.Atan2(direction.y, direction.x);
        float angleDegree = angleRadiant * Mathf.Rad2Deg -90f;

        transform.rotation = Quaternion.Euler(0f, 0f, angleDegree);

    }
}
