using UnityEngine;

public class cutsceen_signal : MonoBehaviour
{
    public Animator anim; //방관자 애니메이션
    public GameObject middle_age; //게임플레이용 중년남성 모델
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        middle_age.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //심정지 컷씬 후 게임 시작 이벤트 발생
    public void gamestart()
    {
        anim.SetTrigger("gamestart");
        middle_age.SetActive(true);
    }
    //구급차 도착 컷씬 후 게임 시작 이벤트 발생
    public void gameover()
    {
        //게임 오버 코드 작성
    }
}
