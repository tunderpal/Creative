using UnityEngine;
using UnityEngine.UIElements;
using Yarn.Unity;

public class pickup : MonoBehaviour
{
    // Token is used to check what character an object is related to
    // 1 = Julia, 2 = Charlie, 3 = Sam
    public int token;
    public bool canPick = false;
    public bool active = false;
    yarnHolder count;

    public GameObject showcase;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = GameObject.Find("Player").GetComponent<yarnHolder>();
        showcase.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.E) && canPick && active)
        {
            if (token == 1)
            {
                count.countJ = count.countJ + 1;
            }
            else if (token == 2)
            {
                count.countC = count.countC + 1;
            }
            else if (token == 3)
            {
                count.countS = count.countS + 1;
            }
            gameObject.SetActive(false);
        }
    }

    [YarnCommand("can_pick")]
    public void pickable(string target)
    {
        if (target == gameObject.name)
        {
            active = true;
            Debug.Log("Set " + gameObject.name + " to active.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && active)
        {
            canPick = true;
            showcase.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canPick = false;
        showcase.SetActive(false);
    }
}
