using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;

public class crouchScript : MonoBehaviour
{
    [Header("Bools")]
    public bool canCrouch = false;

    [Header("Vectors")]
    private Vector2 normalHeight = new Vector2(7, 7f);
    private Vector2 crouchHeight = new Vector2(3.5f, 7);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (canCrouch)
        {
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                transform.localScale = crouchHeight;
                transform.position = new Vector2(transform.position.x, transform.position.y - 0.5f);
            }
            else if (Input.GetKeyUp(KeyCode.LeftControl))
            {
                transform.localScale = normalHeight;
                transform.position = new Vector2(transform.position.x, transform.position.y + 0.5f);
            }
        }

    }
}
