using UnityEngine;
using Yarn.Unity;

public class enviroment : MonoBehaviour
{
    public string title;
    public DialogueRunner dialogue;
    yarnHolder yarn;

    public void Start()
    {
        yarn = GameObject.Find("Cherry").GetComponent<yarnHolder>();
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Cherry" && Input.GetKey(KeyCode.E))
        {
            if (!yarn.locked)
            {
                yarn.locked = true;
                dialogue.StartDialogue(title);
                Debug.Log("hit");
            }
        }
    }
}
