# VR_team_project
돌발응급상황 행동 매뉴얼 VR 시뮬레이션
<img width="1076" height="483" alt="image" src="https://github.com/user-attachments/assets/f599b8dd-ac2d-4b67-8f09-6a35ba344596" />
심정지 중년 남자 프리팹 추가
-> 머리, 가슴 상호작용 콜리전 추가
-> 해당 프리팹을 통해 vr 기능, 심폐소생술 기능 추가하시면 되고, 수정사항 있으면 별도 프리팹으로 생성하셔도 됩니다.


<img width="1361" height="532" alt="image" src="https://github.com/user-attachments/assets/e7e2c4a5-a3e6-4f97-ae6b-814f241a016a" />
시작 위치 추가
빈 오브젝트로 시작 위치에 배치했고, 약속대로 Player Start Position 이름의 빈 스크립트 달아놨습니다.

나머지 추가 사항
<img width="572" height="744" alt="image" src="https://github.com/user-attachments/assets/cf94b3f0-f49e-41d2-b994-7b40142ea931" />

cutsceen_signal이라는 스크립트에서 
 public void gamestart()
 {
     anim.SetTrigger("gamestart");
     middle_age.SetActive(true);
 }
 이라는 함수를 통해 컷씬이 종료되는 타이밍에 이 함수를 불러서 게임 시작 신호를 보냅니다. 나중에 제한 시간 시작 같은 기능을 추가할 때 참고하시면 됩니다.

 <img width="808" height="476" alt="image" src="https://github.com/user-attachments/assets/0a406c5e-4e06-4252-8a73-69e5ab1b7987" />
심정지 중년 남자 쓰러지는 컷씬 실행 후 게임 시작

<img width="518" height="360" alt="image" src="https://github.com/user-attachments/assets/9131052d-129e-417e-a001-5c06f7025b81" />
제한 시간 후 앰뷸런스 도착 컷씬 추가
