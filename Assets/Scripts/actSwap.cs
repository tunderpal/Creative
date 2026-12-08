using UnityEngine;
using Yarn.Unity;

public class actSwap : MonoBehaviour
{
    public GameObject player;
    public GameObject J;
    public GameObject C;
    public GameObject S;
    public DialogueRunner dialogue;

    fade fadeCall;
    characterMovement face;
    door door1Check;
    door door2Check;
    yarnHolder yarn;

    public bool canQuit = false;

    public void Start()
    {
        player = GameObject.Find("Cherry");
        J = GameObject.Find("Julia");
        C = GameObject.Find("Charlie");
        S = GameObject.Find("Sam");

        fadeCall = GameObject.Find("fg").GetComponent<fade>();
        face = GameObject.Find("Cherry").GetComponent<characterMovement>();
        yarn = GameObject.Find("Cherry").GetComponent<yarnHolder>();
        door1Check = GameObject.Find("Door1").GetComponent<door>();
        door2Check = GameObject.Find("Door2").GetComponent<door>();
    }

    public void Update()
    {
        if (canQuit == true)
        {
            if (Input.GetKey(KeyCode.Q))
            {
                Application.Quit();
                Debug.Log("quit");
            }
            
        }
    }

    public void StartAct2()
    {
        yarn.locked = true;
        fadeCall.forceFade = true;
        face.isRight = false;
        player.transform.position = new Vector3(-7.2f, 5.18f, 0);
        player.transform.localScale = new Vector3(4, 4, 0);
        S.transform.position = new Vector3(-11.0f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.localScale = new Vector3(-4, 4, 0);
        dialogue.StartDialogue("Sam11");
    }

    [YarnCommand("act_2_jul")]
    public void Act2J()
    {
        Debug.Log("Berp");
        door1Check.canDoor = false;
        door2Check.canDoor = false;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-11f, 5.2f, 0);
        player.transform.localScale = new Vector3(4, 4, 0);
        S.transform.position = new Vector3(5f, 10f, 0.0f);
        C.transform.position = new Vector3(-18.85f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(4, 4, 0);
        J.transform.position = new Vector3(-3f, 5.1f, 0.0f);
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
        player.transform.localScale = new Vector3(4, 4, 0);
        S.transform.position = new Vector3(5f, 10f, 0.0f);
        C.transform.position = new Vector3(-18.85f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(-4, 4, 0);
        J.transform.position = new Vector3(3f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(-4, 4, 0);
    }

    public void Act3J1()
    {
        // julia good act
        Debug.Log("Werp");
        yarn.locked = true;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(0f, 5.1f, 0);
        player.transform.localScale = new Vector3(4, 4, 0);
        C.transform.position = new Vector3(-3f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(4, 4, 0);
        J.transform.position = new Vector3(-1.5f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(4, 4, 0);
        dialogue.StartDialogue("Julia30");
    }

    [YarnCommand("mid_act")]
    public void ending1()
    {
        fadeCall.forceFade = true;
        S.transform.position = new Vector3(-21f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.position = new Vector3(-1.5f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(-4, 4, 0);
        J.transform.position = new Vector3(-3f, 5.1f, 0.0f);
    }

    public void Act3J2()
    {
        // julia bad act
        Debug.Log("Herp");
        yarn.locked = true;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-15.5f, 5.1f, 0);
        player.transform.localScale = new Vector3(4, 4, 0);
        C.transform.position = new Vector3(-18f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(4, 4, 0);
        dialogue.StartDialogue("Julia40");
    }

    [YarnCommand("mid_act_2")]
    public void ending2()
    {
        fadeCall.forceFade = true;
        S.transform.position = new Vector3(-21f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.localScale = new Vector3(-4, 4, 0);
    }

    public void Act3S1()
    {
        // sam good act
        Debug.Log("Merp");
        yarn.locked = true;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-15f, 5.1f, 0);
        player.transform.localScale = new Vector3(-4, 4, 0);
        S.transform.position = new Vector3(-13f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.position = new Vector3(-8f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(4, 4, 0);
        J.transform.position = new Vector3(-6f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(4, 4, 0);
        dialogue.StartDialogue("Sam30");
    }

    public void Act3S2()
    {
        // sam bad act
        Debug.Log("Gerp");
        yarn.locked = true;

        fadeCall.forceFade = true;
        player.transform.position = new Vector3(-2f, 5.1f, 0);
        player.transform.localScale = new Vector3(-4, 4, 0);
        S.transform.position = new Vector3(100f, 100f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.position = new Vector3(1f, 5.1f, 0.0f);
        C.transform.localScale = new Vector3(4, 4, 0);
        J.transform.position = new Vector3(-3.5f, 5.1f, 0.0f);
        J.transform.localScale = new Vector3(4, 4, 0);
        dialogue.StartDialogue("Sam40");
    }

    [YarnCommand("mid_act_4")]
    public void ending4()
    {
        fadeCall.forceFade = true;
        S.transform.position = new Vector3(5.2f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(4, 4, 0);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.localScale = new Vector3(4, 4, 0);
    }

    [YarnCommand("game_close")]
    public void Quit()
    {
        canQuit = true;
    }
}
