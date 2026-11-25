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
    public int countJ = 10;
    public static bool actJ = false;
    public int countC = 10;
    public static bool actC = false;
    public int countS = 10;
    public static bool actS = false;
    public int counter;
    public int actCounter = 1;

    actSwap actor;

    public void Start()
    {
        actor = GameObject.Find("gameManager").GetComponent<actSwap>();
    }

    [YarnCommand("end_text")]
    public static void Interact()
    {
        locked = false;
        Debug.Log("Scene over");
    }

    [YarnCommand("finishJ")]
    public static void J()
    {
        actJ = true;
    }

    [YarnCommand("finishC")]
    public static void C()
    {
        actC = true;
    }
    [YarnCommand("finishS")]
    public static void S()
    {
        actS = true;
    }

    [YarnCommand("force_lock")]
    public void forceLock()
    {
        locked = true;
    }

    public void Act2()
    {
        actCounter = 2;
        actJ = false;
        actC = false;
        actS = false;

        countJ = 20;
        countC = 20;
        countS = 20;
        actor.StartAct2();
    }

    public void Act3()
    {
        actCounter = 3;
        actJ = false;
        actC = false;
        actS = false;

        countJ = 30;
        countC = 30;
        countS = 30;
        actor.StartAct3();
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.P))
        {
            Act2();
        }

        if (collideName == "Julia")
            counter = countJ;
        else if (collideName == "Charlie")
            counter = countC;
        else if (collideName == "Sam")
            counter = countS;

        if (Input.GetKeyDown(KeyCode.E) && !locked && canLock)
        {
            Debug.Log("Hit " + collideName);
            Debug.Log("Now playing " + collideName + counter);
            locked = true;
            dialogue.StartDialogue(collideName + counter);
        }

        if (actJ && actC && actCounter == 1)
        {
            Debug.Log("Act 2");
            Act2();
        }

        if (actS || actJ && actCounter == 2)
        {
            Debug.Log("Act 3");
            Act3();
        }
    }

    void OnTriggerStay2D(Collider2D col)
    {
        collideName = col.name;
        //Debug.Log(collideName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Char")
        {
            canLock = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canLock = false;
    }
}
