using Oculus.Interaction;
using UnityEngine;

public class AED_Pad : MonoBehaviour
{
    [Tooltip("패드를 붙일 자리의 레이어.")]
    public LayerMask whatIsAttach;
    public bool isAttached { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        if (isAttached || (whatIsAttach.value & (1 << other.gameObject.layer)) == 0)
            return;

        Attach(other.transform);
    }

    // 붙인 자리에 고정한다. 다시 잡히지 않게 잡기를 끈다.
    void Attach(Transform point)
    {
        isAttached = true;

        foreach (var b in GetComponentsInChildren<MonoBehaviour>())
            if (b is IInteractable || b is Grabbable)
                b.enabled = false;

        GetComponent<Rigidbody>().isKinematic = true;
        transform.SetPositionAndRotation(point.position, point.rotation);

        // AED 자식으로 두면 AED를 들어 옮길 때 붙은 패드도 끌려간다. 붙인 자리를 따라가게 옮긴다.
        transform.SetParent(point, true);
    }
}
