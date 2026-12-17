using UnityEngine;

public class cutscene_signal : MonoBehaviour
{
    public Animator anim; //방관자 애니메이션
    public GameObject middle_age; //게임플레이용 중년남성 모델
    public GameObject aed; //AED 모델
    public GameObject phone; //휴대폰 모델
    public Transform playerPosition; //플레이어 위치
    public Transform gamePosition; //게임플레이 위치
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //심정지 컷씬 후 게임 시작 이벤트 발생
    public void gamestart()
    {
        anim.SetTrigger("gamestart"); //방관자 겁먹는 애니메이션 실행
        middle_age.SetActive(true);
        aed.SetActive(true);
        phone.SetActive(true);
        playerPosition.position = gamePosition.position;
        StageManager stageManager = FindFirstObjectByType<StageManager>();
        if (stageManager != null)
            stageManager.BeginStage();
        else
            Debug.LogError("StageManager가 없어 플레이 시간을 시작할 수 없습니다.", this);
    }
    //구급차 도착 컷씬 후 게임 시작 이벤트 발생
    public void gameover()
    {
        //게임 오버 코드 작성
    }
    
}
