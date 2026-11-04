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
    public int countJ = 1;
    public int countC = 1;
    public int countS = 1;
    public int actCount;

    [YarnCommand("end_text")]
    public static void Interact()
    {
        locked = false;
        Debug.Log("Scene over");
    }
    public void Update()
    {
        if (collideName == "Julia")
            actCount = countJ;
        else if (collideName == "Charlie")
            actCount = countC;
        else if (collideName == "Sam")
            actCount = countS;

        if (Input.GetKeyDown(KeyCode.E) && canLock)
        {
            Debug.Log("Hit " + collideName);
            Debug.Log("Now playing " + collideName + actCount);
            locked = true;
            dialogue.StartDialogue(collideName + actCount);
        }
    }

    void OnTriggerStay2D(Collider2D col)
    {
        collideName = col.name;
        //Debug.Log(collideName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Marker")
        {
            canLock = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canLock = false;
    }
}
