using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    private Camera cam;

    private InputAction moveAction;
    private Vector2 moveValue;

    [SerializeField]
    private float moveSpeed;

    private InputAction zoomAction;
    private Vector2 zoomValue;

    [SerializeField]
    private float zoomSpeed;
    [SerializeField]
    private float zoomModifier;

    public static CameraController instance;

    void Awake()
    {
        instance = this;
        cam = Camera.main;
    }

    private float targetSize;
    private Vector3 dragOrigin;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        zoomAction = InputSystem.actions.FindAction("Zoom");
        targetSize = cam.orthographicSize;
    }

    void Update()
    {
        if (Time.timeScale==0) return;
        MoveByKB();
        ZoomInOut();
        var mouse = Mouse.current;
        if (mouse == null || !mouse.middleButton.isPressed) return;
        Vector3 point = cam.ScreenToWorldPoint(mouse.position.ReadValue());
        if (mouse.middleButton.wasPressedThisFrame) dragOrigin = point;
        transform.position += dragOrigin - point;
    }

    public void MoveByKB()
    {
        if (moveAction == null) return;
        moveValue = moveAction.ReadValue<Vector2>();
        float speed = moveSpeed * cam.orthographicSize / 5f;
        transform.position += (Vector3)Vector2.ClampMagnitude(moveValue, 1f) * (speed * Time.deltaTime);
    }

    public void ZoomInOut()
    {
        zoomValue = zoomAction?.ReadValue<Vector2>() ?? Vector2.zero;
        zoomModifier = Mathf.Clamp(zoomValue.y, -1f, 1f) * 0.1f;
        var keys = Keyboard.current;
        if (keys != null)
        {
            if (keys.zKey.isPressed) zoomModifier -= Time.deltaTime * 0.6f;
            if (keys.xKey.isPressed) zoomModifier += Time.deltaTime * 0.6f;
        }
        targetSize = Mathf.Clamp(targetSize + zoomModifier * zoomSpeed, 4f, 10f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize,
            1f - Mathf.Exp(-16f * Time.deltaTime));
    }

    public void MoveCamera(Vector3 pos)
    {
        transform.position = new Vector3(pos.x, pos.y, -10f);
    }
}

