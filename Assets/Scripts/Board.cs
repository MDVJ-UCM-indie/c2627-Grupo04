using System;
using UnityEngine;
using UnityEngine.Assertions;

public class Board : MonoBehaviour
{
    [Header("Start Configuration")]
    [SerializeField, Range(1, 20)] int numRows = 8;
    [SerializeField, Range(1, 20)] int numColumns = 10;
    [SerializeField, Range(1f, 10f)] float boardRowSpacing = 1f, boardColumnSpacing = 1f;
    [SerializeField] Constants.BoardCellColor boardCellStartingColor = Constants.BoardCellColor.Black;

    [Header("Cells GO")]
    [SerializeField] GameObject whiteCellGO;
    [SerializeField] GameObject blackCellGO;

    [Header("Movement Testing")]
    [SerializeField] Constants.PieceType pieceToMove = Constants.PieceType.Pawn;
    [SerializeField, Range(0, 19)] int moveStartRow = 8, moveStartColumn = 10;

    GameObject[,] boardCellsMatrix;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Constants.BoardCellColor currentCellColor = boardCellStartingColor;
        Constants.BoardCellColor rowStartingColor;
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
                    case Constants.BoardCellColor.Black: currentCellGO = blackCellGO; break;
                    case Constants.BoardCellColor.White: currentCellGO = whiteCellGO; break;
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

    // Update is called once per frame
    void Update()
    {
        ClearMovementBoard();
        ShowMovementOptions();
    }

    Constants.BoardCellColor NextCellColor(Constants.BoardCellColor currentCellColor)
    {
        //int numValues = Enum.GetNames(typeof(Constants.BoardCellColor)).Length;
        Constants.BoardCellColor newCellColor;
        switch (currentCellColor)
        {
            case Constants.BoardCellColor.Black: newCellColor = Constants.BoardCellColor.White; break;
            case Constants.BoardCellColor.White: newCellColor = Constants.BoardCellColor.Black; break;
            default: newCellColor = Constants.BoardCellColor.Black; break;
        }
        return newCellColor;
    }

    void ShowMovementOptions()
    {
        Assert.IsTrue(moveStartRow < numRows, "ERROR: Piece starting row is not inside the board!");
        Assert.IsTrue(moveStartColumn < numColumns, "ERROR: Piece starting column is not inside the board!");

        switch (pieceToMove)
        {
            case Constants.PieceType.Pawn: MovementPawn(); break;
            case Constants.PieceType.Knight: MovementKnight(); break;
            case Constants.PieceType.Bishop: MovementBishop(); break;
            case Constants.PieceType.Rook: MovementRook(); break;
            case Constants.PieceType.Queen: MovementQueen(); break;
            case Constants.PieceType.King: MovementKing(); break;
        }
    }

    void MovementPawn()
    {
        if (IsCellInsideBoard(moveStartRow + 1, moveStartColumn))
        {
            //Illuminate movement cells
            boardCellsMatrix[moveStartRow + 1, moveStartColumn].GetComponent<BoardCell>().LightOnCell();
        }

        //Select own cell
        boardCellsMatrix[moveStartRow, moveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementKing()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (Math.Abs(ncol - moveStartColumn) <= 1 && Math.Abs(nrow - moveStartRow) <= 1)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[moveStartRow, moveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementRook()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                if (ncol == moveStartColumn || nrow == moveStartRow)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[moveStartRow, moveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    void MovementBishop()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                int targetRow = moveStartRow + ncol - moveStartColumn;

                if (nrow == targetRow || nrow + ncol == moveStartRow + moveStartColumn)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[moveStartRow, moveStartColumn].GetComponent<BoardCell>().SelectCell();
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
                if (Math.Abs(ncol - moveStartColumn) == 1 && Math.Abs(nrow - moveStartRow) == 2 ||
                    Math.Abs(ncol - moveStartColumn) == 2 && Math.Abs(nrow - moveStartRow) == 1)
                {
                    //Illuminate movement cells
                    boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().LightOnCell();
                }
            }
        }

        //Select own cell
        boardCellsMatrix[moveStartRow, moveStartColumn].GetComponent<BoardCell>().SelectCell();
    }

    bool IsCellInsideBoard(int row, int column)
    {
        if (row < numRows && column < numColumns)
        {
            return true;
        }
        else return false;
    }

    void ClearMovementBoard()
    {
        for (int nrow = 0; nrow < numRows; nrow++)
        {
            for (int ncol = 0; ncol < numColumns; ncol++)
            {
                boardCellsMatrix[nrow, ncol].GetComponent<BoardCell>().ResetCell();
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
}
