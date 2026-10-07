using UnityEngine;

public class distanceScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.forward, transform.position);
            float distance = 0;
            if (plane.Raycast(ray, out distance))
            {
                Vector2 pos = ray.GetPoint(distance);
                Debug.Log(pos);
                float dist = Vector2.Distance(this.transform.position, pos);
                Debug.Log(dist);
            }
        }
    }
}
