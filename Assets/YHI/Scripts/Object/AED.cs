using System.Linq;
using UnityEngine;
using YHI;

public class AED : MonoBehaviour
{
    public AED_Pad[] pads;
    public GameObject AED_Cover;
    public Vector3 openDeg = new(-120, 0, 0);
    [Tooltip("열면 켤 패드 잡기 빌딩블록. 처음엔 꺼 둔다.")]
    public GameObject[] padGrabs;
    bool isOpened;

    // 패드가 다 붙으면 퀘스트 AED 차례에 완료한다. 차례 전에 붙여 둬도 차례가 오면 완료된다.
    void Update()
    {
        if (pads.All(p => p.isAttached) && QuestManager.instance != null
            && QuestManager.instance.CompleteAction(Action.UseAed))
            enabled = false;
    }

    // AED를 잡으면 부른다. 열기만 한다.
    [ContextMenu("열기")]
    public void Open()
    {
        if (isOpened)
            return;

        isOpened = true;
        AED_Cover.transform.Rotate(openDeg);
        foreach (var g in padGrabs)
            g.SetActive(true);
    }
}
