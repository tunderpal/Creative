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

    public void Start()
    {
        player = GameObject.Find("Player");
        J = GameObject.Find("Julia");
        C = GameObject.Find("Charlie");
        S = GameObject.Find("Sam");

        fadeCall = GameObject.Find("fg").GetComponent<fade>();
        yarn = GameObject.Find("Player").GetComponent<yarnHolder>();
    }

    public void StartAct2()
    {
        fadeCall.forceFade = true;
        S.transform.position = new Vector3(-11.0f, 5.1f, 0.0f);
        S.transform.localScale = new Vector3(-4, 4, 0);
        C.transform.localScale = new Vector3(-4, 4, 0);
        dialogue.StartDialogue("Sam20");
    }

    public void StartAct3()
    {

    }
}
