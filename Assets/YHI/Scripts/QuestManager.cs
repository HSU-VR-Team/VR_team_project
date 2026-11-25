using UnityEngine;
namespace YHI
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager instance;
        public bool OnQuest{get; private set;}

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

        // 호출될 메서드
        public void CallTo(string callNumber)
        {
            // 일단은 조건없이 해보자.
            // switch (callNumber)
            // {
            //     case "119":

            //     default:
            // } 
            StartQuest();
            
        }

        // 스테이지 매니저로부터 환자 상황 받아옴.
        public void StartQuest()
        {
            // 통화 대사-> 해당 행동 수행확인(스테이지 매니져로부터 가져옴?)
            Debug.Log("퀘스트 시작");
        }
    }
    
}
