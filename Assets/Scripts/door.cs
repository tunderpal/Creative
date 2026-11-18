using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class door : MonoBehaviour
{
    private HashSet<GameObject> doorObjects = new HashSet<GameObject>();
    public bool canDoor = true;
    [SerializeField] private Transform destination;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canDoor)
        {
            if (doorObjects.Contains(collision.gameObject))
            {
                return;
            }

            if (destination.TryGetComponent(out door destinationDoor))
            {
                destinationDoor.doorObjects.Add(collision.gameObject);
            }

            collision.transform.position = destination.position;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        doorObjects.Remove(collision.gameObject);
    }
}
