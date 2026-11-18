using UnityEngine;
using Yarn.Unity;

public class enviroment : MonoBehaviour
{
    public string title;
    public DialogueRunner dialogue;

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player" && Input.GetKey(KeyCode.E))
        {
            yarnHolder.locked = true;
            dialogue.StartDialogue(title);
            Debug.Log("hit");
        }
    }
}
