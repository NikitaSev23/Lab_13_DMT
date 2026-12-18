using UnityEngine;

public class CartonDeliveryEvents : MonoBehaviour
{
    public ProductionCycle productionCycle;

    public void OnDeliveryCompleted()
    {
        gameObject.SetActive(false);
        productionCycle.RestartCycle();
    }
}
