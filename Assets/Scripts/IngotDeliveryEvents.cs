using UnityEngine;

[RequireComponent(typeof(Animator))]
public class IngotDeliveryEvents : MonoBehaviour
{
    public Animator robot;

    void Start()
    {
        GetComponent<Animator>().SetTrigger("StartDelivery");
    }

    public void OnDeliveryCompleted()
    {
        GetComponent<Animator>().enabled = false;
        robot.SetTrigger("StartTransfer");
    }
}
