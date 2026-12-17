using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;
using static Constants;

public class Grabber : MonoBehaviour
{
    [SerializeField]
    Camera cam;
    [SerializeField]
    public Piece held = null;
    [SerializeField]
    public GameObject cursor;
    [SerializeField]
    public TurnManager turn;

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
                Piece piece = hit.rigidbody.GetComponent<Piece>();
                if (piece == null) return;
                // Solo se puede coger la ficha del jugador y solo si le quedan movimientos
                if (turn != null && !turn.CanGrab(piece)) return;
                held = piece;
                held.selected = true;
                cursor.transform.position = BoardPositionToWorldPosition(piece.position, cursor.transform.position.y);
                if (held.moving)
                {
                    held.FinishMovement();
                }
                turn.ShowAvailableMovementVisuals();
            }
            else
            {
                Vector2Int target = WorldPositionToBoardPosition(cursor.transform.position);
                if (turn != null)
                {
                    // Si el movimiento no es válido, la ficha vuelve a su casilla y no se gasta movimiento
                    bool valid = turn.TryMove(held, target);
                    if (valid)
                    {
                        cursor.SetActive(false);
                        held = null;
                    }
                }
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
            if (ray_hit)
            {
                BoardCell cell = hit.transform.gameObject.GetComponent<BoardCell>();
                if (cell != null)
                {
                    cursor.transform.position = BoardPositionToWorldPosition(cell.position, cursor.transform.position.y);
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}