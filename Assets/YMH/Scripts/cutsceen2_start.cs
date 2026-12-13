using UnityEngine;
using UnityEngine.Playables;

public class cutsceen2_start : MonoBehaviour
{
    private PlayableDirector cutsceen2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cutsceen2 = GetComponent<PlayableDirector>();
    }

    public void cutsceen_start()
    {
        cutsceen2.Play();
    }
}
