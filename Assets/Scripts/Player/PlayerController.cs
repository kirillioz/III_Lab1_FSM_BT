using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _gravity = -9.81f;

    [Header("Настройки мыши")]
    [SerializeField] private float _mouseSensitivity = 200f;
    [SerializeField] private Transform _cameraTransform;

    private CharacterController _characterController;
    private float _verticalRotation = 0f;
    private Vector3 _velocity;

    private void Start()
    {
        _characterController = GetComponent<CharacterController>();

        // Блокируем и прячем курсор мыши в центре экрана для удобства
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Если забыл перетащить камеру руками, скрипт найдет ее сам
        if (_cameraTransform == null && Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        LookAround();
        Move();

        // Нажми Escape, чтобы освободить курсор мыши
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void LookAround()
    {
        // 1. Считываем движение мыши
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity * Time.deltaTime;

        // 2. Вращаем саму капсулу игрока влево-вправо
        transform.Rotate(Vector3.up * mouseX);

        // 3. Камеру наклоняем вверх-вниз с ограничением (чтобы шею не сломать)
        _verticalRotation -= mouseY;
        _verticalRotation = Mathf.Clamp(_verticalRotation, -80f, 80f);
        _cameraTransform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
    }

    private void Move()
    {
        // Считываем клавиши WASD
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Двигаемся относительно того, куда смотрит персонаж (transform.right и transform.forward)
        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;
        _characterController.Move(moveDirection * _moveSpeed * Time.deltaTime);

        // Простая гравитация, чтобы игрок стоял на полу
        if (_characterController.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }
        _velocity.y += _gravity * Time.deltaTime;
        _characterController.Move(_velocity * Time.deltaTime);
    }
}