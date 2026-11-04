using UnityEngine;

public class pickup : MonoBehaviour
{
    // Token is used to check what character an object is related to
    // 1 = Julia, 2 = Charlie, 3 = Sam
    public int token;
    public bool canPick = false;
    yarnHolder count;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = GameObject.Find("Player").GetComponent<yarnHolder>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.E) && canPick)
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
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            canPick = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canPick = false;
    }
}
