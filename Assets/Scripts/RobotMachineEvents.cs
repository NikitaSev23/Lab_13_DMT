using UnityEngine;

public class RobotMachineEvents : MonoBehaviour
{
    public MachineProcessing machine;

    public void OnWorkZoneCleared()
    {
        machine.StartMachining();
    }
}
