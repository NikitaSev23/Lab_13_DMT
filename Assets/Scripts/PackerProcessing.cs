using System.Collections;
using UnityEngine;

public class PackerProcessing : MonoBehaviour
{
    public GameObject gear;
    public GameObject carton;
    public Animator cartonAnimator;

    [Min(0)] 
    public float processingTime = 3f;

    public void StartProcessing()
    {
        StartCoroutine(Process());
    }

    private IEnumerator Process()
    {
        yield return new WaitForSeconds(processingTime);
        gear.SetActive(false);
        carton.SetActive(true);
        cartonAnimator.SetTrigger("StartDelivery");
    }
}
