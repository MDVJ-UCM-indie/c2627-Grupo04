using System;
using UnityEngine;

//Resultado de una tirada: tipo de pieza (dado 1) y número de movimientos (dado 2)

public readonly struct DiceResult {
    public readonly Constants.PieceType PieceType;
    public readonly int Moves;

    public DiceResult(Constants.PieceType pieceType, int moves)
    {
        PieceType = pieceType;
        Moves = moves;
    }

    public override string ToString() => $"{PieceType} x {Moves}";
}

public class DiceRoller : MonoBehaviour {
    [Header("Config")]
    [Tooltip("Caras del dado de movs.")]
    [SerializeField] private int movesDiceFaces = 6;

    //Se dispara cada vez que se tira
    public event Action<DiceResult> OnRolled;
    public DiceResult LastResult { get; private set; }

    [ContextMenu("Roll")]
    public DiceResult Roll()
    {
        // Dado 1: un valor por cada PieceType (6 piezas = 6 caras)
        var pieceCount = Enum.GetValues(typeof(Constants.PieceType)).Length;
        var pieceType = (Constants.PieceType)UnityEngine.Random.Range(0, pieceCount);

        // Dado 2: de 1 a movesDiceFaces
        var moves = UnityEngine.Random.Range(1, movesDiceFaces + 1);

        LastResult = new DiceResult(pieceType, moves);
        OnRolled?.Invoke(LastResult);
        return LastResult;
    }
}