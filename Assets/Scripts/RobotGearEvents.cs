using UnityEngine;

public class RobotGearEvents : MonoBehaviour
{
    public GearDeliveryEvents delivery;

    public void OnUnloadingCompleted()
    {
        delivery.StartDelivery();
    }
}
