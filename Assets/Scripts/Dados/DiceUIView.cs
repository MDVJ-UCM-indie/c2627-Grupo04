using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Constants;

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

    public void Clear()
    {
        pieceText.text = "";
        movesText.text = "";
    }

    private void Start()
    {
        Clear();
        if (rollOnStart) roller.Roll();
    }

    private void OnRollClicked() => roller.Roll();

    private void HandleRolled(DiceResult result)
    {
        pieceText.text = GetPieceTypeString(result.PieceType);
        movesText.text = $"{result.Moves}";
    }
}