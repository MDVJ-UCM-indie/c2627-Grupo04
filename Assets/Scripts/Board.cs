using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

using static Constants;

public class Board : MonoBehaviour
{
    [Header("Start Configuration")]
    [SerializeField] bool generateBoard = false;
    [SerializeField, Range(1, 20)] int numRows = 8;
    [SerializeField, Range(1, 20)] int numColumns = 10;
    [SerializeField, Range(1f, 10f)] float boardRowSpacing = 1f, boardColumnSpacing = 1f;
    [SerializeField] BoardCellColor boardCellStartingColor = BoardCellColor.Black;

    [Header("Cells GO")]
    [SerializeField] GameObject whiteCellGO;
    [SerializeField] GameObject blackCellGO;

    [Header("Movement Testing")]
    [SerializeField] bool movementTesting = false;
    [SerializeField] PieceType pieceToMove = PieceType.Pawn;
    [SerializeField, Range(0, 19)] int moveStartRow = 8, moveStartColumn = 10;

    GameObject[,] boardCellsMatrix;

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
        if (generateBoard)
            CreateBoard();
        else
        {
            boardCellsMatrix = new GameObject[numRows, numColumns];
            BoardCell[] cellList = FindObjectsByType<BoardCell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (BoardCell c in cellList)
            {
                boardCellsMatrix[c.position.x, c.position.y] = c.gameObject;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!MovementTesting) return;
        ClearMovementBoard();
        ShowMovementOptions();
    }

    void CreateBoard()
    {
        BoardCellColor currentCellColor = boardCellStartingColor;
        BoardCellColor rowStartingColor;
        GameObject currentCellGO;
        Vector3 boardCellSpacing = new Vector3(boardRowSpacing, 0, boardColumnSpacing);
        boardCellsMatrix = new GameObject[numRows, numColumns];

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
                boardCellsMatrix[nrow, ncol] = cellGO;
                currentCellColor = NextCellColor(currentCellColor);
            }
            currentCellColor = NextCellColor(rowStartingColor);
        }
    }

    BoardCellColor NextCellColor(BoardCellColor currentCellColor)
    {
        //int numValues = Enum.GetNames(typeof(BoardCellColor)).Length;
        BoardCellColor newCellColor;
        switch (currentCellColor)
        {
            case BoardCellColor.Black: newCellColor = BoardCellColor.White; break;
            case BoardCellColor.White: newCellColor = BoardCellColor.Black; break;
            default: newCellColor = BoardCellColor.Black; break;
        }
        return newCellColor;
    }
    public void ShowMovementOptionsFor(Piece piece)
    {
        if (boardCellsMatrix == null) return;

        ClearMovementBoard();

        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (piece.CanMoveTo(new Vector2Int(nrow, ncol)))
                {
                    boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().LightOnCell();
                }
            }
        }

        if (IsCellInsideBoard(piece.position))
        {
            boardCellsMatrix[piece.position.x, piece.position.y].GetComponent<BoardCell>().SelectCell();
        }
    }

    public bool HasLegalMove(Piece piece)
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (piece.CanMoveTo(new Vector2Int(nrow, ncol))) return true;
            }
        }
        return false;
    }

    void ShowMovementOptions()
    {
        Assert.IsTrue(MoveStartRow < numRows, "ERROR: Piece starting row is not inside the board!");
        Assert.IsTrue(MoveStartColumn < numColumns, "ERROR: Piece starting column is not inside the board!");

        switch (PieceToMove)
        {
            case PieceType.Pawn: MovementPawn(); break;
            case PieceType.Knight: MovementKnight(); break;
            case PieceType.Bishop: MovementBishop(); break;
            case PieceType.Rook: MovementRook(); break;
            case PieceType.Queen: MovementQueen(); break;
            case PieceType.King: MovementKing(); break;
        }
    }

    public List<Vector2Int> GetMovementOptionsFor(Piece piece)
    {
        List<Vector2Int> resultList = new List<Vector2Int>();

        if (boardCellsMatrix == null) return resultList;

        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {

                if (boardCellsMatrix[nrow, ncol] != null)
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

    void MovementPawn()
    {
        if (IsCellInsideBoard(MoveStartRow + 1, MoveStartColumn))
        {
            //Illuminate movement cells
            boardCellsMatrix[MoveStartRow + 1, MoveStartColumn]?.GetComponent<BoardCell>()?.LightOnCell();
        }

        //Select own cell
        boardCellsMatrix[MoveStartRow, MoveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementKing()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (Math.Abs(ncol - MoveStartColumn) <= 1 && Math.Abs(nrow - MoveStartRow) <= 1)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol]?.GetComponent<BoardCell>()?.LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[MoveStartRow, MoveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementRook()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (ncol == MoveStartColumn || nrow == MoveStartRow)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol]?.GetComponent<BoardCell>()?.LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[MoveStartRow, MoveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementBishop()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                int targetRow = MoveStartRow + ncol - MoveStartColumn;

                if (nrow == targetRow || nrow + ncol == MoveStartRow + MoveStartColumn)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol]?.GetComponent<BoardCell>()?.LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[MoveStartRow, MoveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementQueen()
    {
        MovementBishop();
        MovementRook();
    }

    void MovementKnight()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (Math.Abs(ncol - MoveStartColumn) == 1 && Math.Abs(nrow - MoveStartRow) == 2 ||
                    Math.Abs(ncol - MoveStartColumn) == 2 && Math.Abs(nrow - MoveStartRow) == 1)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol]?.GetComponent<BoardCell>()?.LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[MoveStartRow, MoveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    public bool IsCellInsideBoard(int row, int column)
    {
        return row >= 0 && row < numRows && column >= 0 && column < numColumns;
    }

    public bool IsCellInsideBoard(Vector2Int cell)
    {
        return IsCellInsideBoard(cell.x, cell.y);
    }

    public void ClearMovementBoard()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                boardCellsMatrix[nrow, ncol]?.GetComponent<BoardCell>()?.ResetCell();
            }
        }
    }

    public Vector3 BoardPositionToWorldPosition(Vector2Int board_position, float y)
    {
        return new Vector3(boardRowSpacing * (board_position.x + 0.5f), y, boardColumnSpacing * (board_position.y + 0.5f));
    }

    public Vector2Int WorldPositionToBoardPosition(Vector3 world_position)
    {
        return new Vector2Int(
            Mathf.FloorToInt(world_position.x / boardRowSpacing - 0.5f),
            Mathf.FloorToInt(world_position.z / boardColumnSpacing - 0.5f)
        );
    }

    public BoardCell GetCellAt(Vector2Int position)
    {
        return boardCellsMatrix[position.x, position.y]?.GetComponent<BoardCell>();
    }
}
