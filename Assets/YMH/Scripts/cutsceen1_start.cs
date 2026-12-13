using UnityEngine;
using UnityEngine.Playables;

public class cutsceen1_start : MonoBehaviour
{
    private PlayableDirector cutsceen1;
    public GameObject title;
    void Start()
    {
        cutsceen1 = GetComponent<PlayableDirector>();
    }

    public void cutsceen_start()
    {
        title.SetActive(false);
        cutsceen1.Play();
    }
}
