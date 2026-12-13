using System.Collections;
using UnityEngine;
namespace YHI
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager instance;
        public bool OnQuest{get; private set;}
        public QuestSO questSO;
        // 핸드폰에 연결된 UI를 가져와서 메시지 표시해야함.
        [SerializeField] private QuestUI questUI;
        // 핸드폰 상호작용(통화) 내용은 시야 UI에 표시.
        [SerializeField] private ViewUI viewUI;
        // 이미 한 행동 조회용. 테스트 씬에 없으면 자동 완료만 건너뛴다.
        [SerializeField] private StageManager stageManager;
        public bool QuestComplete{get; private set;}

        // 지금 퀘스트에서 이 행동을 할 차례인지.
        public bool IsCurrentStep(Action action) =>
            OnQuest && currentLineIndex < questSO.quests.Length
            && questSO.quests[currentLineIndex].action == action;

        private void Awake()
        {
            // 중복 생성 방지
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            
        }

        void Start()
        {
            // 인스펙터에 연결한 게 있으면 그대로 쓰고, 비어 있을 때만 찾는다.
            // 퀘스트 UI는 퀘스트 전에 꺼 두므로 꺼진 것까지 찾는다.
            if (questUI == null) questUI = FindAnyObjectByType<QuestUI>(FindObjectsInactive.Include);
            if (viewUI == null) viewUI = FindAnyObjectByType<ViewUI>();
            if (stageManager == null) stageManager = FindAnyObjectByType<StageManager>();


            hand.OnActionDone += (target) =>
            {
                if (IsCurrentStep(target.action))
                    NextStep();
            };
        }

        // 손 상호작용이 아닌 곳(AED 패드 등)에서 끝낸 행동. 지금 차례일 때만 기록하고 다음 단계로 넘긴다.
        public bool CompleteAction(Action action)
        {
            if (!IsCurrentStep(action))
                return false;

            if (stageManager != null)
                stageManager.RecordAction(action);
            NextStep();
            return true;
        }

        void NextStep()
        {
            currentLineIndex++;
            StartCoroutine(WaitForAction());
        }

        // 호출될 메서드
        public void CallTo(string callNumber)
        {
            if(callNumber == "119")
            {
                viewUI.ShowContectMsg("119 호출");
                Debug.Log("119 호출");
                // 119 신고와 AED 요청은 같은 통화에서 기록한다(SimulationScore 채점 규칙).
                if (stageManager != null)
                {
                    stageManager.RecordAction(Action.Call119);
                    stageManager.RecordAction(Action.RequestAed);

                    questUI.gameObject.SetActive(true);
                }
            }
            else if(callNumber == "112")
            {
                viewUI.ShowContectMsg("112 호출");
                Debug.Log("112 호출");
            }
            else
            {
                viewUI.ShowContectMsg("잘못된 번호 호출");
                Debug.Log("잘못된 번호 호출");
                return;
            }
            StartQuest();
            
        }

        // 스테이지 매니저로부터 환자 상황 받아옴.
        public void StartQuest()
        {
            // 통화 대사-> 해당 행동 수행확인(스테이지 매니져로부터 가져옴?)
            Debug.Log("퀘스트 시작");
            OnQuest = true;
            QuestComplete = false;
            currentLineIndex = 0;
            StartCoroutine(WaitForAction());
        }
        public void DoneQuest()
        {
            OnQuest = false;
            QuestComplete = true;
            questUI.ShowQuestMessage("조치 완료");
            // 퀘스트 완료 = 스테이지 종료. 결과는 StageManager.LastResult에 남는다.
            if (stageManager != null)
                stageManager.EndStage();
        }
        [SerializeField] private HandAction_Interactor hand;
        private int currentLineIndex = 0;
        
        private IEnumerator WaitForAction()
        {
            // 퀘스트 전에 이미 한 행동은 자동 완료.
            while(stageManager != null && currentLineIndex < questSO.quests.Length
                && stageManager.HasDone(questSO.quests[currentLineIndex].action))
            {
                questUI.ShowQuestMessage("이미 조치함. 다음단계로 넘어감.");
                yield return new WaitForSeconds(0.5f);
                currentLineIndex++;
            }

            if(currentLineIndex >= questSO.quests.Length)
            {
                DoneQuest();
                yield break;
            }
            // AED 사용 차례가 되면 AED가 도착한 것으로 본다. 도착 전 UseAed는 기록되지 않는다.
            // 아래 대기 중에도 이미 차례이므로 대기 전에 알린다.
            if (stageManager != null && questSO.quests[currentLineIndex].action == Action.UseAed)
                stageManager.NotifyAedArrived();

            // 이번 라인 완료.
            // 완료 효과.
            questUI.DoneEffect();
            yield return new WaitForSeconds(0.5f);

            // 다음 라인 표시
            questUI.ShowQuestMessage(questSO.quests[currentLineIndex].questDescription);         
        }


        


    }
    
}
