using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using static Constants;

public struct BoardEntry
{
    public BoardCell cell;
    public Piece piece;
}

public class Board : MonoBehaviour
{
    [Header("Start Configuration")]
    [SerializeField] bool generateBoard = false;
    [SerializeField, Range(1, 20)] int numRows = 8;
    [SerializeField, Range(1, 20)] int numColumns = 8;
    [SerializeField, Range(1f, 10f)] float boardRowSpacing = 1f, boardColumnSpacing = 1f;
    [SerializeField] BoardCellColor boardCellStartingColor = BoardCellColor.Black;

    [Header("Cells GO")]
    [SerializeField] GameObject whiteCellGO;
    [SerializeField] GameObject blackCellGO;

    [Header("Movement")]
    [SerializeField] bool movementTesting = false;
    [SerializeField, Range(0, 19)] int moveStartRow = 8, moveStartColumn = 10;
    [SerializeField] PieceType pieceToMove = PieceType.Pawn;

    public BoardEntry[,] matrix;

    public int NumRows => numRows;
    public int NumColumns => numColumns;

    public PieceType PieceToMove { get => pieceToMove; set => pieceToMove = value; }
    public int MoveStartRow { get => moveStartRow; set => moveStartRow = value; }
    public int MoveStartColumn { get => moveStartColumn; set => moveStartColumn = value; }
    public bool MovementTesting { get => movementTesting; set => movementTesting = value; }

    /*private void OnValidate()
    {
        CreateBoard();
    }*/

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        matrix = new BoardEntry[numRows, numColumns];
        // CreateBoard();
        GameObject[] cells = GameObject.FindGameObjectsWithTag("Cell");
        foreach (GameObject cellObj in cells)
        {
            BoardCell cell = cellObj.GetComponent<BoardCell>();
            if (IsCellInsideBoard(cell.position))
            {
                matrix[cell.position.x, cell.position.y].cell = cell;
            }
            else
            {
                Debug.LogError($"Cell {cellObj.name} is out of bounds for board with {numRows} rows and {numColumns} columns.");
            }
        }
        GameObject[] pieces = GameObject.FindGameObjectsWithTag("Piece");
        foreach (GameObject pieceObj in pieces)
        {
            Piece piece = pieceObj.GetComponent<Piece>();
            if (IsCellInsideBoard(piece.position))
            {
                matrix[piece.position.x, piece.position.y].piece = piece;
            }
            else
            {
                Debug.LogError($"Piece {piece.name} is out of bounds for board with {numRows} rows and {numColumns} columns.");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateBoard()
    {
        BoardCellColor currentCellColor = boardCellStartingColor;
        BoardCellColor rowStartingColor;
        GameObject currentCellGO;
        Vector3 boardCellSpacing = new Vector3(boardRowSpacing, 0, boardColumnSpacing);

        for (int nrow = 0; nrow < numRows; nrow++)
        {
            GameObject rowGO = new GameObject();
            rowGO.name = "Row" + nrow;
            rowGO.transform.parent = transform;
            rowStartingColor = currentCellColor;
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                switch (currentCellColor)
                {
                    case BoardCellColor.Black: currentCellGO = blackCellGO; break;
                    case BoardCellColor.White: currentCellGO = whiteCellGO; break;
                    default: currentCellGO = blackCellGO; break;
                }
                Vector3 pos = BoardPositionToWorldPosition(new Vector2Int(nrow, ncol), -0.5f);
                GameObject cellGO = Instantiate(currentCellGO, pos, Quaternion.identity, rowGO.transform);
                cellGO.name = $"Cell[{nrow},{ncol}]";
                BoardCell cellComponent = cellGO.GetComponent<BoardCell>();
                cellComponent.color = currentCellColor;
                cellComponent.position = new Vector2Int(nrow, ncol);
                matrix[nrow, ncol].cell = cellComponent;
                currentCellColor = NextCellColor(currentCellColor);
            }
            currentCellColor = NextCellColor(rowStartingColor);
        }
    }

    BoardCellColor NextCellColor(BoardCellColor currentCellColor)
    {
        BoardCellColor newCellColor;
        switch (currentCellColor)
        {
            case BoardCellColor.Black: newCellColor = BoardCellColor.White; break;
            case BoardCellColor.White: newCellColor = BoardCellColor.Black; break;
            default: newCellColor = BoardCellColor.Black; break;
        }
        return newCellColor;
    }

    public bool IsCellInsideBoard(int row, int column)
    {
        return row >= 0 && row < numRows && column >= 0 && column < numColumns;
    }

    public bool IsCellInsideBoard(Vector2Int cell)
    {
        return IsCellInsideBoard(cell.x, cell.y);
    }

    public BoardCell GetCellAt(Vector2Int position)
    {
        if (!IsCellInsideBoard(position)) return null;
        return matrix[position.x, position.y].cell;
    }

    public List<Vector2Int> GetMovementOptionsFor(Piece piece)
    {
        List<Vector2Int> resultList = new List<Vector2Int>();

        if (matrix == null) return resultList;

        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {

                if (matrix[nrow, ncol].cell != null)
                {
                    bool canMove = false;
                    Vector2Int destination = new Vector2Int(nrow, ncol);
                    Vector2Int diff = destination - piece.position;
                    switch (piece.type)
                    {
                        //case PieceType.Pawn: break;
                        case PieceType.Knight: canMove = (Math.Abs(diff.x) == 1 && Math.Abs(diff.y) == 2) || (Math.Abs(diff.x) == 2 && Math.Abs(diff.y) == 1); break;
                        case PieceType.Bishop: canMove = Math.Abs(diff.x) == Math.Abs(diff.y); break;
                        case PieceType.Rook: canMove = Math.Abs(diff.x) == 0 || Math.Abs(diff.y) == 0; break;
                        case PieceType.King: canMove = Math.Max(Math.Abs(diff.x), Math.Abs(diff.y)) == 1; break;
                        case PieceType.Queen: canMove = Math.Abs(diff.x) == Math.Abs(diff.y) || Math.Abs(diff.x) == 0 || Math.Abs(diff.y) == 0; break;
                    }
                    if (canMove)
                    {
                        resultList.Add(new Vector2Int(nrow, ncol));
                    }
                }
            }
        }
        return resultList;
    }

    public void Move(Vector2Int origin, Vector2Int destination)
    {
        BoardCell originCell = matrix[origin.x, origin.y].cell;
        if (originCell == null)
        {
            Debug.LogWarning($"Movement from {origin} to {destination} failed: No valid cell at {origin}.");
            return;
        }
        BoardCell destinationCell = matrix[destination.x, destination.y].cell;
        if (destinationCell == null)
        {
            Debug.LogWarning($"Movement from {origin} to {destination} failed: No valid cell at {destination}.");
            return;
        }
        Piece originPiece = matrix[origin.x, origin.y].piece;
        if (originPiece == null)
        {
            Debug.LogWarning($"Movement from {origin} to {destination} failed: No piece at {origin}.");
            return;
        }
        Piece destinationPiece = matrix[destination.x, destination.y].piece;
        if (destinationPiece != null)
        {
            Debug.LogWarning($"Movement from {origin} to {destination} failed: Non-empty cell at {destination}.");
            return;
        }
        matrix[destination.x, destination.y].piece = originPiece;
        matrix[origin.x, origin.y].piece = null;
    }

    public void RemovePiece(Vector2Int position)
    {
        if (IsCellInsideBoard(position) && matrix[position.x, position.y].piece != null)
        {
            Destroy(matrix[position.x, position.y].piece.gameObject);
            matrix[position.x, position.y].piece = null;
        }
    }

    [ContextMenu("Log board")]
    /*
        Muestra por consola dos strings que representan el color de las celdas del tablero y las piezas sobre el tablero.
    */
    public void DebugBoard()
    {
        String cellString = "";
        String piecesString = "";
        for (int row = 0; row < numRows; ++row)
        {
            for (int col = 0; col < numColumns; ++col)
            {
                BoardEntry entry = matrix[row, col];
                if (entry.cell == null)
                {
                    cellString += "    ";
                }
                else
                {
                    string cell = GetBoardCellString(entry.cell.color);
                    cellString += cell;
                    if (entry.piece == null)
                    {
                        piecesString += cell;
                        continue;
                    }
                }
                if (entry.piece == null)
                {
                    piecesString += "    ";
                    continue;
                }
                piecesString += GetPieceTypeString(entry.piece.type, entry.piece.color);
            }
            cellString += "\n";
            piecesString += "\n";
        }

        Debug.Log(cellString);
        Debug.Log(piecesString);
    }
}
