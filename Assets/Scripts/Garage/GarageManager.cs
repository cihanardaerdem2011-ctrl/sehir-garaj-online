using UnityEngine;
using TMPro;

public class GarageManager : MonoBehaviour
{
    [Header("Ekonomi")]
    public int playerMoney = 25000;
    public TextMeshProUGUI moneyText;

    [Header("Araçlar (İlk sıraya Tofaş Şahin koy)")]
    public GarageCarData[] cars;
    private int currentCarIndex = 0;

    [Header("UI Metinleri")]
    public TextMeshProUGUI carNameText;
    public TextMeshProUGUI buyOrSelectButtonText;

    [Header("Modifiye Fiyatları")]
    public int americanParkPrice = 1500;
    public int batMirrorPrice = 1200;
    public int spoilerPrice = 2500;
    public int bodyKitPrice = 6000;

    private void Start()
    {
        if (cars == null || cars.Length == 0)
        {
            Debug.LogWarning("GarageManager: Henüz araç eklenmemiş!");
            return;
        }

        cars[0].isUnlocked = true;
        ShowCar(currentCarIndex);
        UpdateMoneyUI();
    }

    public void NextCar()
    {
        currentCarIndex = (currentCarIndex + 1) % cars.Length;
        ShowCar(currentCarIndex);
    }

    public void PreviousCar()
    {
        currentCarIndex--;
        if (currentCarIndex < 0) currentCarIndex = cars.Length - 1;
        ShowCar(currentCarIndex);
    }

    private void ShowCar(int index)
    {
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i].carRootObject != null)
                cars[i].carRootObject.SetActive(i == index);
        }

        GarageCarData current = cars[index];
        if (carNameText != null)
            carNameText.text = current.carName;

        if (buyOrSelectButtonText != null)
            buyOrSelectButtonText.text = current.isUnlocked
                ? "SEÇİLİ"
                : $"SATIN AL ({current.price} TL)";

        ApplyModifications(current);
    }

    public void BuyOrSelectCurrentCar()
    {
        GarageCarData current = cars[currentCarIndex];

        if (current.isUnlocked)
        {
            Debug.Log(current.carName + " seçildi!");
            return;
        }

        if (playerMoney >= current.price)
        {
            playerMoney -= current.price;
            current.isUnlocked = true;
            UpdateMoneyUI();
            ShowCar(currentCarIndex);
        }
        else
        {
            Debug.Log("Yetersiz bakiye!");
        }
    }

    public void ToggleAmericanPark()
    {
        GarageCarData current = cars[currentCarIndex];
        if (!current.isUnlocked) return;

        if (!current.hasAmericanPark)
        {
            if (playerMoney < americanParkPrice) return;
            playerMoney -= americanParkPrice;
            current.hasAmericanPark = true;
            UpdateMoneyUI();
        }
        else
        {
            current.hasAmericanPark = false;
        }

        ApplyModifications(current);
    }

    public void ToggleBatMirrors()
    {
        GarageCarData current = cars[currentCarIndex];
        if (!current.isUnlocked) return;

        if (!current.hasBatMirrors)
        {
            if (playerMoney < batMirrorPrice) return;
            playerMoney -= batMirrorPrice;
            current.hasBatMirrors = true;
            UpdateMoneyUI();
        }
        else
        {
            current.hasBatMirrors = false;
        }

        ApplyModifications(current);
    }

    public void ToggleSmallSpoiler()
    {
        GarageCarData current = cars[currentCarIndex];
        if (!current.isUnlocked) return;

        if (!current.hasSmallSpoiler)
        {
            if (playerMoney < spoilerPrice) return;
            playerMoney -= spoilerPrice;
            current.hasSmallSpoiler = true;
            UpdateMoneyUI();
        }
        else
        {
            current.hasSmallSpoiler = false;
        }

        ApplyModifications(current);
    }

    public void ToggleBodyKit()
    {
        GarageCarData current = cars[currentCarIndex];
        if (!current.isUnlocked) return;

        if (!current.hasBodyKit)
        {
            if (playerMoney < bodyKitPrice) return;
            playerMoney -= bodyKitPrice;
            current.hasBodyKit = true;
            UpdateMoneyUI();
        }
        else
        {
            current.hasBodyKit = false;
        }

        ApplyModifications(current);
    }

    public void ToggleAirSuspension()
    {
        GarageCarData current = cars[currentCarIndex];
        if (!current.isUnlocked || current.carBodyTransform == null) return;

        current.isAirLowered = !current.isAirLowered;
        Vector3 pos = current.carBodyTransform.localPosition;
        pos.y = current.isAirLowered ? current.loweredHeightY : current.normalHeightY;
        current.carBodyTransform.localPosition = pos;
    }

    private void ApplyModifications(GarageCarData car)
    {
        if (car.americanParkLights != null)
            car.americanParkLights.SetActive(car.hasAmericanPark);

        if (car.batMirrorCaps != null)
            car.batMirrorCaps.SetActive(car.hasBatMirrors);

        if (car.smallSpoiler != null)
            car.smallSpoiler.SetActive(car.hasSmallSpoiler);

        if (car.bodyKit != null)
            car.bodyKit.SetActive(car.hasBodyKit);
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
            moneyText.text = playerMoney.ToString("N0") + " TL";
    }
}
