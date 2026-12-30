using UnityEngine;

[System.Serializable]
public class GarageCarData
{
    public string carName;
    public int price;
    public bool isUnlocked;

    [Header("Sahnedeki Araç Modeli")]
    public GameObject carRootObject;

    [Header("Modifiye Parçaları")]
    public GameObject americanParkLights;
    public GameObject batMirrorCaps;
    public GameObject smallSpoiler;
    public GameObject bodyKit;

    [Header("Air Süspansiyon")]
    public Transform carBodyTransform;
    public float normalHeightY = 0f;
    public float loweredHeightY = -0.18f;
    public bool isAirLowered = false;

    [Header("Açık Modifiye Durumları")]
    public bool hasAmericanPark;
    public bool hasBatMirrors;
    public bool hasSmallSpoiler;
    public bool hasBodyKit;
}
