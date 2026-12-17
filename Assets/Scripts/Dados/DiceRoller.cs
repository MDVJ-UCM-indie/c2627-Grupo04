using System;
using UnityEngine;
using static Constants;

public readonly struct DiceResult
{
    public readonly PieceType PieceType;
    public readonly int Moves;

    public DiceResult(PieceType pieceType, int moves)
    {
        PieceType = pieceType;
        Moves = moves;
    }
    public override string ToString() => $"{PieceType} x {Moves}";
}


public class DiceRoller : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Caras del dado de movimientos (1..N)")]
    [SerializeField] private int movesDiceFaces = 6;

    [Header("Cheating")]
    [SerializeField] public bool cheat;
    [SerializeField] public PieceType cheatType;
    [SerializeField] public int cheatMoves;

    //Se dispara al empezar una tirada (aún sin resultado)
    public event Action OnRollStarted;

    //Se dispara cuando el resultado es definitivo
    public event Action<DiceResult> OnRolled;

    public DiceResult LastResult { get; private set; }
    public bool IsRolling { get; private set; }
    public bool IsHandledExternally { get; set; }
    public bool CanRoll {get; set;} = true;

    [ContextMenu("Roll")]
    public void Roll()
    {
        if (IsRolling) return;
        if (!CanRoll)  return;

        IsRolling = true;
        CanRoll = false;
        OnRollStarted?.Invoke();

        if (!IsHandledExternally)
            Complete(GenerateResult());
    }

    //Genera un resultado aleatorio sin anunciarlo
    public DiceResult GenerateResult()
    {
        if (cheat)
        {
            return new DiceResult(cheatType, cheatMoves);
        }
        
        // Dado 1: un valor por cada PieceType
        var pieceCount = Enum.GetValues(typeof(PieceType)).Length;
        var pieceType = (PieceType)UnityEngine.Random.Range(0, pieceCount);

        // Dado 2: de 1 a movesDiceFaces (el máximo de Range con int es exclusivo, es decir, no añade el último, por ello el +1)
        var moves = UnityEngine.Random.Range(1, movesDiceFaces + 1);

        return new DiceResult(pieceType, moves);
    }

    public void Complete(DiceResult result)
    {
        LastResult = result;
        IsRolling = false;
        OnRolled?.Invoke(result);
    }

    //Aborta una tirada en curso sin anunciar resultado
    public void Cancel() => IsRolling = false;
}