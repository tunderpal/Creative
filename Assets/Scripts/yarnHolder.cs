using System.Threading;
using UnityEditorInternal;
using UnityEngine;
using Yarn.Unity;

public class yarnHolder : MonoBehaviour
{
    public DialogueRunner dialogue;
    private string collideName;
    public static bool locked;
    public static bool canLock;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canLock)
        {
            Debug.Log("Hit " + collideName);
            locked = true;
            dialogue.StartDialogue(collideName);
        }
    }

    [YarnCommand("end_text")]
    public static void Interact()
    {
        locked = false;
        Debug.Log("Scene over");
    }

    void OnTriggerStay2D(Collider2D col)
    {
        collideName = col.name;
        //Debug.Log(collideName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        canLock = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canLock = false;
    }
}
