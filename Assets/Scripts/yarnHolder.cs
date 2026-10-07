using UnityEngine;
using Yarn.Unity;

public class yarnHolder : MonoBehaviour
{
    [YarnCommand("Interact")]
    public void Interact()
    {
        Debug.Log("Hit");
    }
}
