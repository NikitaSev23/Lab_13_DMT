using UnityEngine;

[RequireComponent(typeof(Animator))]
public class MachineProcessing : MonoBehaviour
{
    public GameObject ingot;
    public GameObject gear;
    public Animator secondRobot;

    public void StartMachining()
    {
        GetComponent<Animator>().SetTrigger("StartMachining");
    }

    public void ReplaceWorkpiece()
    {
        ingot.SetActive(false);
        gear.SetActive(true);
    }

    public void OnMachiningCompleted()
    {
        secondRobot.SetTrigger("StartTransfer");
    }
}
