using UnityEngine;

namespace YHI
{
    /// <summary>
    /// 손. 콜라이더가 닿은 <see cref="HandTarget"/>과 상호작용한다.
    /// </summary>
    public class HandInteractor : Interactor
    {
        void OnTriggerStay(Collider other)
        {
            Contact(other);
        }
    }
}
