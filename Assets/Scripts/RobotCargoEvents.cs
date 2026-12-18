using UnityEngine;

public class RobotCargoEvents : MonoBehaviour
{
    public Transform cargo;
    public Transform attachmentPoint;
    public Transform machineDropPoint;

    public void AttachCargo()
    {
        if (cargo.TryGetComponent<Rigidbody>(out var body))
            body.isKinematic = true;

        cargo.SetParent(attachmentPoint, true);
        cargo.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    public void DetachCargo()
    {
        cargo.SetParent(null, true);
        cargo.SetPositionAndRotation(machineDropPoint.position, machineDropPoint.rotation);
    }
}
