using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

public class fade : MonoBehaviour
{
    public Image image;
    private string sceneName;
    public bool forceFade = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void FadeAndLoad(string sceneName, float duration)
    {
        StartCoroutine(Fade(sceneName, duration));
    }

    IEnumerator Fade(string sceneName, float duration)
    {
        float t = 0;
        Color c = image.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = t / duration;
            image.color = c;
            yield return null;
        }
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator FadeOut()
    {
        float t = 0;
        Color c = image.color;
        while (t < 1)
        {
            t += Time.deltaTime;
            c.a = 1f - (t / 1f);
            image.color = c;
            yield return null;
            forceFade = false;
        }
    }

    public void Start()
    {
        StartCoroutine(FadeOut());
        Scene scene = SceneManager.GetActiveScene();
        sceneName = scene.name;
        Debug.Log(sceneName);
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.E) && sceneName == "opening")
        {
            FadeAndLoad("House", 1);
        }

        if (forceFade)
        {
            StartCoroutine(FadeOut());
        }
    }

    [YarnCommand("smash_cut")]
    public void smashCut()
    {
        Color c = image.color;
        c.a = 255;
        image.color = c;
    }
}
