using UnityEngine;

public class interactable : MonoBehaviour
{
    public GameObject showcase;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        showcase.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            showcase.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        showcase.SetActive(false);
    }

    public void Update()
    {
        if (yarnHolder.locked)
        {
            showcase.SetActive(false);
        }
    }
}
