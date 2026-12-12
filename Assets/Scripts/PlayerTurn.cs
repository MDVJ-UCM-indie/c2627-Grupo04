using System;
using UnityEngine;

public class PlayerTurn : MonoBehaviour
{
    [SerializeField] DiceRoller roller;
    [SerializeField] Piece playerPiece;
    [SerializeField] Board board;

    public int MovesRemaining { get; private set; }
    public event Action<int> OnMovesChanged;

    void OnEnable(){
        roller.OnRolled += HandleRolled;
        roller.CanRoll = true;
    }

    void OnDisable(){
        if (roller != null) roller.OnRolled -= HandleRolled;
    }

    void HandleRolled(DiceResult result){
        playerPiece.SetType(result.PieceType);
        MovesRemaining = result.Moves;
        Debug.Log($"La ficha es {result.PieceType} y tiene {result.Moves} movimientos.");
        Refresh();
    }

    public bool CanGrab(Piece piece) => piece == playerPiece && MovesRemaining > 0 && !roller.IsRolling;

    public bool TryMove(Piece piece, Vector2Int target)
    {
        if (!CanGrab(piece)) return false;

        if (!piece.CanMoveTo(target)){
            Debug.Log($"Movimiento no válido a {target}.");
            return false;
        }
        piece.Move(target);
        MovesRemaining--;
        Refresh();
        return true;
    }

    void Refresh(){
        // Si la pieza no tiene ninguna casilla válida (p. ej. un peón en la última fila), se pierde el turno
        if (MovesRemaining > 0 && !board.HasLegalMove(playerPiece)){
            Debug.Log("No quedan movimientos legales: fin del turno.");
            MovesRemaining = 0;
        }

        if (MovesRemaining > 0) board.ShowMovementOptionsFor(playerPiece);
        else board.ClearMovementBoard();

        roller.CanRoll = MovesRemaining == 0;
        OnMovesChanged?.Invoke(MovesRemaining);
    }
}
