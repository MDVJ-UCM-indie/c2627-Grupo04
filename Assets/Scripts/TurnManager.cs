using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using static Constants;
using TMPro;

public class TurnManager : MonoBehaviour
{
    [SerializeField] DiceRoller roller;
    [SerializeField] Piece playerPiece;
    [SerializeField] Board board;
    [SerializeField] DiceUIView uiView;
    [SerializeField] public List<Vector2Int> availableMoves;
    [SerializeField] public TMP_Text inventoryText;
    [SerializeField] public TMP_Text remainingMovesText;
    public List<PieceType> inventory;

    private int _remainingMoves;
    public int MovesRemaining {
        get => _remainingMoves;
        private set
        {
            _remainingMoves = value;
            if (remainingMovesText != null)
            {
                remainingMovesText.text = _remainingMoves.ToString();
            }
        }
    }
    public event Action<int> OnMovesChanged;

    void OnEnable(){
        roller.OnRolled += HandleRolled;
        roller.CanRoll = true;
        availableMoves = new List<Vector2Int> {};
    }

    void OnDisable(){
        if (roller != null) roller.OnRolled -= HandleRolled;
    }

    void Start()
    {
        if (inventoryText != null)
        {
            inventoryText.text = "";
        }
        if (remainingMovesText != null)
        {
            remainingMovesText.text = "";
        }
    }

    void HandleRolled(DiceResult result){
        playerPiece.SetType(result.PieceType);
        MovesRemaining = result.Moves;
        Debug.Log($"La ficha es {result.PieceType} y tiene {result.Moves} movimientos.");
        RefreshAvailableMoves();
    }

    public bool CanGrab(Piece piece) => piece == playerPiece && MovesRemaining > 0 && !roller.IsRolling;

    public bool TryMove(Piece piece, Vector2Int target)
    {
        if (!CanGrab(piece)) return false;

        if (!availableMoves.Contains(target)){
            Debug.Log($"Movimiento no válido a {target}.");
            return false;
        }
        piece.StartMovement(target);
        ClearAvailableMovementVisuals();
        
        MovesRemaining--;
        if (MovesRemaining > 0)
        {
            RefreshAvailableMoves();
        }
        
        if (MovesRemaining == 0)
        {
            availableMoves.Clear();
            uiView.Clear();
            roller.CanRoll = true;
            if (uiView != null)
            {
                uiView.Clear();
            }
        }
        return true;
    }

    void AddBishopCandidateMoves(List<Vector2Int> list)
    {
        List<Vector2Int> diagonals = new List<Vector2Int> {
            new Vector2Int( 1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int( 1,-1),
            new Vector2Int(-1,-1)
        };
        int counter = 1;
        while (diagonals.Count > 0)
        {
            List<Vector2Int> toRemove = new List<Vector2Int> {};
            foreach (Vector2Int direction in diagonals)
            {
                Vector2Int candidate = playerPiece.position + counter * direction;
                if (board.IsCellInsideBoard(candidate) && board.matrix[candidate.x, candidate.y].cell != null)
                {
                    if (board.matrix[candidate.x, candidate.y].piece != null)
                    {
                        toRemove.Add(direction);
                    }
                    list.Add(candidate);
                }
                else
                {
                    toRemove.Add(direction);
                }
            }
            foreach (Vector2Int direction in toRemove)
            {
                diagonals.Remove(direction);
            }
            counter += 1;
        }
    }

    void AddRookCandidateMoves(List<Vector2Int> list)
    {
        List<Vector2Int> directions = new List<Vector2Int> {
            new Vector2Int( 1, 0),
            new Vector2Int( 0, 1),
            new Vector2Int(-1, 0),
            new Vector2Int( 0,-1)
        };
        int counter = 1;
        while (directions.Count > 0)
        {
            List<Vector2Int> toRemove = new List<Vector2Int> {};
            foreach (Vector2Int direction in directions)
            {
                Vector2Int candidate = playerPiece.position + counter * direction;
                if (board.IsCellInsideBoard(candidate) && board.matrix[candidate.x, candidate.y].cell != null)
                {
                    if (board.matrix[candidate.x, candidate.y].piece != null)
                    {
                        toRemove.Add(direction);
                    }
                    list.Add(candidate);
                }
                else
                {
                    toRemove.Add(direction);
                }
            }
            foreach (Vector2Int direction in toRemove)
            {
                directions.Remove(direction);
            }
            counter += 1;
        }
    }

    public void RefreshAvailableMoves(){
        availableMoves.Clear();
        List<Vector2Int> candidates = new List<Vector2Int> {};
        switch (playerPiece.type)
        {
            case PieceType.Pawn:
                candidates.Add(playerPiece.position + playerPiece.Forward + new Vector2Int(1, 0));
                candidates.Add(playerPiece.position + playerPiece.Forward);
                candidates.Add(playerPiece.position + playerPiece.Forward + new Vector2Int(-1, 0));
                candidates.Add(playerPiece.position + 2 * playerPiece.Forward);
                break;
            case PieceType.Knight:
                candidates.Add(playerPiece.position + new Vector2Int( 1, 2));
                candidates.Add(playerPiece.position + new Vector2Int( 1,-2));
                candidates.Add(playerPiece.position + new Vector2Int( 2, 1));
                candidates.Add(playerPiece.position + new Vector2Int( 2,-1));
                candidates.Add(playerPiece.position + new Vector2Int(-1, 2));
                candidates.Add(playerPiece.position + new Vector2Int(-1,-2));
                candidates.Add(playerPiece.position + new Vector2Int(-2, 1));
                candidates.Add(playerPiece.position + new Vector2Int(-2,-1));
                break;
            case PieceType.King:
                candidates.Add(playerPiece.position + new Vector2Int(-1, 1));
                candidates.Add(playerPiece.position + new Vector2Int( 0, 1));
                candidates.Add(playerPiece.position + new Vector2Int( 1, 1));
                candidates.Add(playerPiece.position + new Vector2Int(-1, 0));
                candidates.Add(playerPiece.position + new Vector2Int( 1, 0));
                candidates.Add(playerPiece.position + new Vector2Int(-1,-1));
                candidates.Add(playerPiece.position + new Vector2Int( 0,-1));
                candidates.Add(playerPiece.position + new Vector2Int( 1,-1));
                break;
            case PieceType.Bishop:
                AddBishopCandidateMoves(candidates);
                break;
            case PieceType.Rook:
                AddRookCandidateMoves(candidates);
                break;
            case PieceType.Queen:
                AddBishopCandidateMoves(candidates);
                AddRookCandidateMoves(candidates);
                break;
        }
        foreach (Vector2Int candidate in candidates)
        {
            if (playerPiece.CanMoveTo(candidate))
            {
                availableMoves.Add(candidate);
            }
        }

        // Si la pieza no tiene ninguna casilla válida (p. ej. un peón en la última fila), se pierde el turno
        if (MovesRemaining > 0 && availableMoves.Count == 0){
            Debug.Log("No quedan movimientos legales: fin del turno.");
            MovesRemaining = 0;
        }
    }

    public void ShowAvailableMovementVisuals()
    {
        BoardCell selectedCell = board.matrix[playerPiece.position.x, playerPiece.position.y].cell;
        if (selectedCell == null)
        {
            Debug.LogWarning($"Invalid configuration reached: Player's position {playerPiece.position} has no board cell.");
        }
        else
        {
            selectedCell.SelectCell();
        }
        foreach (Vector2Int candidate in availableMoves)
        {
            BoardCell cell = board.matrix[candidate.x, candidate.y].cell;
            if (cell != null)
            {
                cell.LightOnCell();
            }
        }
    }

    public void ClearAvailableMovementVisuals()
    {
        for (int i = 0; i < board.NumRows; ++i)
        {
            for (int j = 0; j < board.NumColumns; ++j)
            {
                BoardCell cell = board.matrix[i, j].cell;
                if (cell != null)
                {
                    cell.ResetCell();
                }
            }
        }
    }

    public void AddToInventory(PieceType type)
    {
        inventory.Add(type);
        inventoryText.text += " " + GetPieceTypeString(type);
    }
}
