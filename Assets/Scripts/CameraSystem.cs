using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSystem : MonoBehaviour
{
    public Camera externalCamera;
    public Camera cabinCamera;
    public Camera mirrorCamera;
    public GameObject mirrorUI;

    private bool isCabinView = false;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isCabinView = !isCabinView;

            // 1. Проверяем внешнюю камеру
            if (externalCamera != null) externalCamera.gameObject.SetActive(!isCabinView);
            else Debug.LogError("ОШИБКА: externalCamera НЕ назначена в инспекторе!");

            // 2. Проверяем камеру кабины
            if (cabinCamera != null) cabinCamera.gameObject.SetActive(isCabinView);
            else Debug.LogError("ОШИБКА: cabinCamera НЕ назначена в инспекторе!");

            // 3. Проверяем камеру зеркала
            if (mirrorCamera != null) mirrorCamera.gameObject.SetActive(isCabinView);
            else Debug.LogError("ОШИБКА: mirrorCamera НЕ назначена в инспекторе!");

            // 4. Проверяем UI зеркала
            if (mirrorUI != null) mirrorUI.SetActive(isCabinView);
            else Debug.LogError("ОШИБКА: mirrorUI НЕ назначен в инспекторе!");
        }
    }
}