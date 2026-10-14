using System.Threading;
using UnityEngine;
using Yarn.Unity;

public class yarnHolder : MonoBehaviour
{
    public DialogueRunner dialogue;
    private string collideName;
    public static bool locked;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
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
}
