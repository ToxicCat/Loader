using UnityEngine;
using TMPro;

public class Fuel : MonoBehaviour
{
    public float currentFuel = 100f;
    public TextMeshProUGUI fuelDisplay;  


    public bool HasFuel => currentFuel > 0;
    public bool IsLowFuel => currentFuel < 50f;

    public void Consume(float amount)
    {
        // Уменьшаем топливо с учетом времени кадра
        currentFuel -= amount * Time.deltaTime;

        // Не даем уйти в минус
        if (currentFuel < 0) currentFuel = 0;
    }

    // Метод для канистры
    public void Refill()
    {
        currentFuel = 100f;
    }

    void Update()
    {
        // Обновляем текст в интерфейсе
        if (fuelDisplay != null)
        {
            fuelDisplay.text = currentFuel > 0
                ? $"Бензин: {Mathf.CeilToInt(currentFuel)}%"
                : "Бак пуст!";
        }
    }
}