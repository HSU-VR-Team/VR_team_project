using UnityEngine;

public class cable : MonoBehaviour
{
    public Transform cableStart;
    public Transform cableEnd;
    private LineRenderer aed_cable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aed_cable = GetComponent<LineRenderer>();
        aed_cable.positionCount = 2;
        aed_cable.useWorldSpace = true;
    }

    // Update is called once per frame
    void Update()
    {
        aed_cable.SetPosition(0, cableStart.position);
        aed_cable.SetPosition(1, cableEnd.position);
    }
}
