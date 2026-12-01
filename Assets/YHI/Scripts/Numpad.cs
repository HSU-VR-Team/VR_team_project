using System.Linq;
using TMPro;
using UnityEngine;
using YHI;

public class Numpad : MonoBehaviour
{
    private string callNumber="";
    [SerializeField] private TextMeshPro numDisplay;

    void Start()
    {
        callNumber="";
        UpdatePanal();
    }

    [ContextMenu("000")]
    public void AddNum0() => AddNum("0");
    [ContextMenu("지우기")]
    public void AddNumDel() => AddNum("Del");
    [ContextMenu("통화하기")]
    public void AddNumCall() => AddNum("Call");

    public void AddNum(string selfNumber)
    {
        string num = selfNumber;

        switch (num)
        {
            case "Call":
                QuestManager.instance.CallTo(callNumber);
                callNumber="";
                UpdatePanal();
                break;
            case "Del":
            // 맨 뒤 글자 빼기
                if(callNumber.Length==0) break;
                callNumber=callNumber.Substring(0,callNumber.Length-1);
                UpdatePanal();
                break;
            default:
                if(callNumber.Length>10) break;
                callNumber+=num;
                UpdatePanal();
                break;
        }
    }

    private void UpdatePanal()
    {
        string displayText = callNumber;
        if(callNumber.Length>5)
            displayText = displayText.Insert(3,"-");
        if(callNumber.Length>8)
            displayText = displayText.Insert(8,"-");

        numDisplay.text = $"<mark=#80808080>{displayText}</mark>";
    }
}
