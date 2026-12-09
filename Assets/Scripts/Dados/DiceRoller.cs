using System;
using UnityEngine;


public readonly struct DiceResult
{
    public readonly Constants.PieceType PieceType;
    public readonly int Moves;

    public DiceResult(Constants.PieceType pieceType, int moves)
    {
        PieceType = pieceType;
        Moves = moves;
    }

    public override string ToString() => $"{PieceType} x {Moves}";
}


public class DiceRoller : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Caras del dado de movimientos (1..N). Los dados 3D asumen 6.")]
    [SerializeField] private int movesDiceFaces = 6;

    //Se dispara al empezar una tirada (aún sin resultado)
    public event Action OnRollStarted;

    //Se dispara cuando el resultado es definitivo
    public event Action<DiceResult> OnRolled;

    public DiceResult LastResult { get; private set; }
    public bool IsRolling { get; private set; }

    //Lo activa una vista (p. ej. la 3D) que se encarga de llamar a Complete()
    public bool IsHandledExternally { get; set; }

    [ContextMenu("Roll")]
    public void Roll()
    {
        if (IsRolling) return;

        IsRolling = true;
        OnRollStarted?.Invoke();

        if (!IsHandledExternally)
            Complete(GenerateResult());
    }

    //Genera un resultado aleatorio sin anunciarlo
    public DiceResult GenerateResult()
    {
        // Dado 1: un valor por cada PieceType
        var pieceCount = Enum.GetValues(typeof(Constants.PieceType)).Length;
        var pieceType = (Constants.PieceType)UnityEngine.Random.Range(0, pieceCount);

        // Dado 2: de 1 a movesDiceFaces (el máximo de Range con int es exclusivo)
        var moves = UnityEngine.Random.Range(1, movesDiceFaces + 1);

        return new DiceResult(pieceType, moves);
    }

    //Anuncia el resultado final y libera el lanzador para otra tirada
    public void Complete(DiceResult result)
    {
        LastResult = result;
        IsRolling = false;
        OnRolled?.Invoke(result);
    }

    //Aborta una tirada en curso sin anunciar resultado
    public void Cancel() => IsRolling = false;
}