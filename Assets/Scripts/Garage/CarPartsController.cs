using UnityEngine;

public class CarPartsController : MonoBehaviour
{
    [System.Serializable]
    public class HingedPart
    {
        public Transform partTransform;
        public Vector3 closedEulerAngles;
        public Vector3 openEulerAngles;
        [HideInInspector] public bool isOpen;
    }

    [System.Serializable]
    public class SlidingPart
    {
        public Transform partTransform;
        public Vector3 closedLocalPosition;
        public Vector3 openLocalPosition;
        [HideInInspector] public bool isOpen;
    }

    [Header("Açılır Parçalar (Menteşeli)")]
    public HingedPart frontLeftDoor;
    public HingedPart frontRightDoor;
    public HingedPart rearLeftDoor;
    public HingedPart rearRightDoor;
    public HingedPart hood;
    public HingedPart trunk;

    [Header("Camlar ve Sunroof (Kayan)")]
    public SlidingPart frontLeftWindow;
    public SlidingPart frontRightWindow;
    public SlidingPart rearLeftWindow;
    public SlidingPart rearRightWindow;
    public SlidingPart sunroof;

    [Header("Geçiş Hızı")]
    public float speed = 5f;

    private void Update()
    {
        UpdateHinged(frontLeftDoor);
        UpdateHinged(frontRightDoor);
        UpdateHinged(rearLeftDoor);
        UpdateHinged(rearRightDoor);
        UpdateHinged(hood);
        UpdateHinged(trunk);

        UpdateSliding(frontLeftWindow);
        UpdateSliding(frontRightWindow);
        UpdateSliding(rearLeftWindow);
        UpdateSliding(rearRightWindow);
        UpdateSliding(sunroof);
    }

    private void UpdateHinged(HingedPart part)
    {
        if (part == null || part.partTransform == null) return;
        Quaternion target = Quaternion.Euler(part.isOpen ? part.openEulerAngles : part.closedEulerAngles);
        part.partTransform.localRotation = Quaternion.Lerp(
            part.partTransform.localRotation,
            target,
            Time.deltaTime * speed
        );
    }

    private void UpdateSliding(SlidingPart part)
    {
        if (part == null || part.partTransform == null) return;
        Vector3 target = part.isOpen ? part.openLocalPosition : part.closedLocalPosition;
        part.partTransform.localPosition = Vector3.Lerp(
            part.partTransform.localPosition,
            target,
            Time.deltaTime * speed
        );
    }

    public void ToggleFrontLeftDoor() => frontLeftDoor.isOpen = !frontLeftDoor.isOpen;
    public void ToggleFrontRightDoor() => frontRightDoor.isOpen = !frontRightDoor.isOpen;
    public void ToggleRearLeftDoor() => rearLeftDoor.isOpen = !rearLeftDoor.isOpen;
    public void ToggleRearRightDoor() => rearRightDoor.isOpen = !rearRightDoor.isOpen;
    public void ToggleHood() => hood.isOpen = !hood.isOpen;
    public void ToggleTrunk() => trunk.isOpen = !trunk.isOpen;

    public void ToggleFrontLeftWindow() => frontLeftWindow.isOpen = !frontLeftWindow.isOpen;
    public void ToggleFrontRightWindow() => frontRightWindow.isOpen = !frontRightWindow.isOpen;
    public void ToggleRearLeftWindow() => rearLeftWindow.isOpen = !rearLeftWindow.isOpen;
    public void ToggleRearRightWindow() => rearRightWindow.isOpen = !rearRightWindow.isOpen;
    public void ToggleSunroof() => sunroof.isOpen = !sunroof.isOpen;

    public void CloseAll()
    {
        frontLeftDoor.isOpen = frontRightDoor.isOpen = rearLeftDoor.isOpen = rearRightDoor.isOpen = false;
        hood.isOpen = trunk.isOpen = false;
        frontLeftWindow.isOpen = frontRightWindow.isOpen = rearLeftWindow.isOpen = rearRightWindow.isOpen = false;
        sunroof.isOpen = false;
    }
}
