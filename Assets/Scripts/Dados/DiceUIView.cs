using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiceUIView : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private DiceRoller roller;
    [SerializeField] private Button rollButton;
    [SerializeField] private TMP_Text pieceText;
    [SerializeField] private TMP_Text movesText;

    [Header("Opciones")]
    [SerializeField] private bool rollOnStart = false;

    private void OnEnable()
    {
        roller.OnRolled += HandleRolled;
        rollButton.onClick.AddListener(OnRollClicked);
    }

    private void OnDisable()
    {
        roller.OnRolled -= HandleRolled;
        rollButton.onClick.RemoveListener(OnRollClicked);
    }

    private void Start()
    {
        pieceText.text = "Pieza: -";
        movesText.text = "Movimientos: -";

        if (rollOnStart) roller.Roll();
    }

    private void OnRollClicked() => roller.Roll();

    private void HandleRolled(DiceResult result)
    {
        pieceText.text = $"Pieza: {result.PieceType}";
        movesText.text = $"Movimientos: {result.Moves}";
    }
}