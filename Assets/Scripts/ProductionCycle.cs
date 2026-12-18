using UnityEngine;

public class ProductionCycle : MonoBehaviour
{
    public Transform ingot;
    public Transform gear;
    public Transform carton;

    public Transform ingotStartPoint;
    public Transform gearStartPoint;
    public Transform cartonStartPoint;

    public Animator ingotAnimator;
    public Animator gearAnimator;
    public Animator cartonAnimator;

    private Vector3 ingotScale, gearScale, cartonScale;

    private void Awake()
    {
        ingotScale = ingot.localScale;
        gearScale = gear.localScale;
        cartonScale = carton.localScale;
    }

    public void RestartCycle()
    {
        gearAnimator.enabled = false;
        Restore(gear, gearAnimator.transform, gearStartPoint, gearScale);
        Restore(carton, cartonAnimator.transform, cartonStartPoint, cartonScale);
        Restore(ingot, ingotAnimator.transform, ingotStartPoint, ingotScale);

        ingotAnimator.enabled = true;
        ingotAnimator.Rebind();
        ingot.gameObject.SetActive(true);
        ingotAnimator.SetTrigger("StartDelivery");
    }

    private static void Restore(Transform model, Transform container, Transform point, Vector3 scale)
    {
        model.SetParent(container, false);
        model.SetPositionAndRotation(point.position, point.rotation);
        model.localScale = scale;
    }
}
