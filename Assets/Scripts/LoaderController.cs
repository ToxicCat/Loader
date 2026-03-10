using UnityEngine;
using UnityEngine.InputSystem;

public class ForkliftController : MonoBehaviour
{

    public Rigidbody baseRb;      // Тело погрузчика
    public Transform carriage;    // на вилах должен быть Rigidbody + Is Kinematic)

    public float baseMoveSpeed = 5f;
    public float rotateSpeed = 100f;
    public float liftSpeed = 2f;
    public Vector2 liftLimits = new Vector2(0f, 4f); // Мин и макс высота подъема


    public float idleConsumption = 2f; //расход топлива холостой
    public float moveConsumption = 5f; //расход топлива 

    public bool isEngineOn = false;
    private Fuel fuel;                 // Ссылка на скрипт топлива

    public GameObject EnginePanel;


    void Start()
    {
        fuel = GetComponent<Fuel>();
    }

    void Update()
    {

        var keyboard = Keyboard.current;
        if (keyboard == null || fuel == null) return;

        // ВКЛЮЧЕНИЕ ДВИГАТЕЛЯ - T
        if (keyboard.tKey.wasPressedThisFrame)
        {
            if (fuel.HasFuel) isEngineOn = !isEngineOn; // Если топливо есть, переключаем (вкл/выкл)
            EnginePanel.SetActive(false);
        }

        // Если двигатель выключен ИЛИ кончилось топливо — выходим из Upd
        if (!isEngineOn || !fuel.HasFuel)
        {
            isEngineOn = false;
            return;
        }

        // Холостой ход
        fuel.Consume(idleConsumption);


        // Если топлива < 50%, делим скорость на 2, иначе используем обычную
        float currentSpeed = fuel.IsLowFuel ? baseMoveSpeed / 2f : baseMoveSpeed;

        // WASD 
        float moveInput = 0;
        if (keyboard.wKey.isPressed) moveInput = 1;      
        else if (keyboard.sKey.isPressed) moveInput = -1;

        float turnInput = 0;
        if (keyboard.dKey.isPressed) turnInput = 1;
        else if (keyboard.aKey.isPressed) turnInput = -1;

        // ДВИЖЕНИЕ
        if (moveInput != 0)
        {

            // пробовал transformPosition. 
            Vector3 moveDelta = transform.forward * moveInput * currentSpeed * Time.deltaTime;
            baseRb.MovePosition(baseRb.position + moveDelta);
            // Тратим доп. топливо при езде
            fuel.Consume(moveConsumption);
        }

        // ПОВОРОТ
        if (turnInput != 0)
        {

            // MoveRotation:
            Quaternion deltaRotation = Quaternion.Euler(Vector3.up * turnInput * rotateSpeed * Time.deltaTime);
            baseRb.MoveRotation(baseRb.rotation * deltaRotation);
        }

        // Вилы (Q/E)
        float liftDir = 0;
        if (keyboard.eKey.isPressed) liftDir = 1;
        else if (keyboard.qKey.isPressed) liftDir = -1;  

        Vector3 pos = carriage.localPosition;
        // 2. Меняем высоту Y с ограничением (Mathf.Clamp не дает выйти за лимиты)
        pos.y = Mathf.Clamp(pos.y + liftDir * liftSpeed * Time.deltaTime, liftLimits.x, liftLimits.y);

   
        // Переводим локальные pos в  координаты пространства
        Vector3 targetWorldPos = carriage.parent.TransformPoint(pos);
        //  Двигаем Rb вил через MovePosition 
        if (carriage.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.MovePosition(targetWorldPos);
        }
        else
        {
            // Если Rigidbody нет, просто меняем координаты (но физика будет глючить)
            carriage.localPosition = pos;
        }
    }
}