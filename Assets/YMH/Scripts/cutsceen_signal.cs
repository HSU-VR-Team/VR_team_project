using UnityEngine;

public class cutsceen_signal : MonoBehaviour
{
    public Animator anim;
    public GameObject middle_age;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        middle_age.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void gamestart()
    {
        anim.SetTrigger("gamestart");
        middle_age.SetActive(true);
    }
}
