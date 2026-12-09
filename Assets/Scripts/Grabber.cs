using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Grabber : MonoBehaviour
{
    Camera cam;
    public Piece held = null;
    public GameObject cursor;
    public Board board;
    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursor.SetActive(false);
    }

    public void OnUIClick(CallbackContext context)
    {
        // Left mouse button down
        if (context.ReadValueAsButton())
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            bool ray_hit = Physics.Raycast(ray, out var hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore);
            if (held == null)
            {
                if (!ray_hit) return;
                if (hit.rigidbody == null) return;
                held = hit.rigidbody.GetComponent<Piece>();
                if (held != null) held.selected = true;
            }
            else
            {
                held.selected = false;
                held.position = board.WorldPositionToBoardPosition(cursor.transform.position);
                held = null;
                cursor.SetActive(false);
            }
        }
    }

    public void FixedUpdate()
    {
        if (held != null)
        {
            if (!cursor.activeSelf)
            {
                cursor.SetActive(true);
            }
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            bool ray_hit = Physics.Raycast(ray, out var hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore);
            if (ray_hit && hit.transform.gameObject == board.gameObject)
            {
                Vector3 cursor_position = new Vector3
                {
                    x = Mathf.Floor(hit.point.x) + 0.5f,
                    y = cursor.transform.position.y,
                    z = Mathf.Floor(hit.point.z) + 0.5f
                };
                cursor.transform.position = cursor_position;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
