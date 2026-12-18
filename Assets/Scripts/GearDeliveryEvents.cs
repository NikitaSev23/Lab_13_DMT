using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GearDeliveryEvents : MonoBehaviour
{
    public Transform gear;
    public PackerProcessing packer;

    public void StartDelivery()
    {
        gear.SetParent(transform, true);
        Animator animator = GetComponent<Animator>();
        animator.enabled = true;
        animator.Rebind();
        animator.SetTrigger("StartDelivery");
        animator.Update(0f);
    }

    public void OnDeliveryCompleted()
    {
        packer.StartProcessing();
    }
}
