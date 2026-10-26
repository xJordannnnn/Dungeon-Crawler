using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class PointToCursor : MonoBehaviour
{
    
    private Camera cam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(Input.mousePosition);
        float angleRadiant = Mathf.Atan2(mousePos.y - transform.position.y, mousePos.x - transform.position.x);
        float angleDegree = (180 / Mathf.PI) * angleRadiant - 90; // deducting by 90 > Won't point North of the Cursor Origin if you dont keep this in

        transform.rotation = Quaternion.Euler(0f, 0f, angleDegree);

        //debugging just in case, can remove this if not needed
        Debug.DrawLine(transform.position, mousePos, Color.pink, Time.deltaTime);

    }
}
