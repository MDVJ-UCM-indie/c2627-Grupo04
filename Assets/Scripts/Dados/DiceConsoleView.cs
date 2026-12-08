using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


[RequireComponent(typeof(DiceRoller))]
public class DiceConsoleView : MonoBehaviour {
    [SerializeField] private bool rollOnStart = true;

    private DiceRoller roller;

    private void Awake()
    {
        roller = GetComponent<DiceRoller>();
    }

    private void OnEnable()  => roller.OnRolled += HandleRolled;
    private void OnDisable() => roller.OnRolled -= HandleRolled;

    private void Start()
    {
        if (rollOnStart) roller.Roll();
    }

    private void Update()
    {
        if (SpacePressed()) roller.Roll();
    }

    private static bool SpacePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private void HandleRolled(DiceResult result)
    {
        Debug.Log($" Dado 1 (pieza): {result.PieceType} | Dado 2 (movimientos): {result.Moves}");
    }
}