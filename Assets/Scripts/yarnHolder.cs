using UnityEngine;
using Yarn.Unity;

public class yarnHolder : MonoBehaviour
{
    public DialogueRunner dialogue;

    private bool isCollide;
    private string collideName;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Hit " + collideName);
            dialogue.StartDialogue(collideName);
        }
    }

    [YarnCommand("Interact")]
    public void Interact()
    {
        Debug.Log("Hit");
    }

    void OnTriggerStay2D(Collider2D col)
    {
        collideName = col.name;
        //Debug.Log(collideName);
    }
}
