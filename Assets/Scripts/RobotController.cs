using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RobotController : MonoBehaviour
{
    public Renderer beacon;
    public Material goodMaterial;
    public Material warningMaterial;
    public Material dangerMaterial;

    public void SetMaintenance(bool maintenance)
    {
        GetComponent<Animator>().SetBool("Maintenance", maintenance);
    }

    public void SetStatus(string status)
    {
        Material material;

        switch (status)
        {
            case "good": material = goodMaterial; break;
            case "warning": material = warningMaterial; break;
            case "danger": material = dangerMaterial; break;
            default: return;
        }

        var materials = beacon.sharedMaterials;
        materials[1] = material; // Второй материал отвечает за цвет лампы
        beacon.sharedMaterials = materials;
    }
}
