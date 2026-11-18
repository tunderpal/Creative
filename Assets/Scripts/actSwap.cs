using UnityEngine;
using Yarn;
using Yarn.Unity;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class actSwap : MonoBehaviour
{
    public GameObject player;
    public GameObject J;
    public GameObject C;
    public GameObject S;
    public DialogueRunner dialogue;

    fade fadeCall;
    yarnHolder yarn;
    door door1Check;
    door door2Check;

    public void Start()
    {
        player = GameObject.Find("Player");
        J = GameObject.Find("Julia");
        C = GameObject.Find("Charlie");
        S = GameObject.Find("Sam");

        fadeCall = GameObject.Find("fg").GetComponent<fade>();
        yarn = GameObject.Find("Player").GetComponent<yarnHolder>();
        door1Check = GameObject.Find("Door1").GetComponent<door>();
        door2Check = GameObject.Find("Door2").GetComponent<door>();
    }

    public void StartAct2()
    {
        yarnHolder.locked = true;
        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-6.7f, 5.18f, 0);
        S.transform.position = new Vector3(-11.0f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        player.transform.localScale = new Vector3(4, 4, 0);
        C.transform.localScale = new Vector3(-4, 4, 0);
        dialogue.StartDialogue("Sam20");
    }

    [YarnCommand("act_2_jul")]
    public void Act2J()
    {
        Debug.Log("Berp");
        door1Check.canDoor = false;
        door2Check.canDoor = false;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-11f, 5.2f, 0);
        S.transform.position = new Vector3(5f, 10f, 0.0f);
        C.transform.position = new Vector3(-12.5f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(-4, 4, 0);
        J.transform.position = new Vector3(-15.5f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(-4, 4, 0);
    }

    [YarnCommand("act_2_sam")]
    public void Act2S()
    {
        Debug.Log("Berp");
        door1Check.canDoor = false;
        door2Check.canDoor = false;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-20.5f, 10.2f, 0);
        S.transform.position = new Vector3(5f, 10f, 0.0f);
        C.transform.position = new Vector3(-12.5f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(-4, 4, 0);
        J.transform.position = new Vector3(-15.5f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(-4, 4, 0);
    }

    public void StartAct3()
    {

    }
}
