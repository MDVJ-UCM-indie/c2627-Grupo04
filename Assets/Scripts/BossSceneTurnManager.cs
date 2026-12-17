using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static Constants;

public class BossSceneTurnManager : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] public Piece held = null;
    [SerializeField] public GameObject cursor;
    [SerializeField] Board board;
    [SerializeField] GameObject bossPiecesRootGO, playerPiecesRootGO;
    [SerializeField] List<GameObject> bossPiecesList = new List<GameObject>(), playerPiecesList = new List<GameObject>();
    [SerializeField] BossTurnStates turnState = BossTurnStates.Start, prevTurnState = BossTurnStates.Start;
    [SerializeField] InventoryManager inventoryManager;
    [SerializeField] GameObject endPanelGO;
    [SerializeField] TMP_Text endText;
    [SerializeField] GameObject playerHalfBoardPanelGO;
    List<GameObject> playerHalfBoardPanels;
    bool placingPiece = false;
    bool isGameOver = false;
    GameObject pieceToMove = null;
    GameObject raycastGO = null;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnState = BossTurnStates.Start;
        for (int i = 0; i < bossPiecesRootGO.transform.childCount; i++)
        {
            bossPiecesList.Add(bossPiecesRootGO.transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < playerPiecesRootGO.transform.childCount; i++)
        {
            playerPiecesList.Add(playerPiecesRootGO.transform.GetChild(i).gameObject);
        }
        playerHalfBoardPanels = new List<GameObject> {};
    }

    // Update is called once per frame
    void Update()
    {
        ExecuteTurnState();
    }

    void ExecuteTurnState()
    {
        switch (turnState)
        {
            case BossTurnStates.Start: TurnStateStart(); break;
            case BossTurnStates.Placing: TurnStatePlacing(); break;
            case BossTurnStates.PlayerTurn: TurnStatePlayerTurn(); break;
            case BossTurnStates.BossTurn: TurnStateBossTurn(); break;
            case BossTurnStates.EndCheck: TurnStateEndCheck(); break;
            case BossTurnStates.End: TurnStateEnd(); break;
        }
    }

    private void TurnStateStart()
    {
        LightPlayerHalfBoard(true);
        NextTurnState();
    }

    public void SelectCellForPlacing()
    {
        if (placingPiece)
        {
            FireScreenRay();
            BoardCell cell = raycastGO?.GetComponent<BoardCell>();
            if (cell != null)
            {
                Vector3 piecePos = cell.transform.position + new Vector3(0f, 0.5f, 0f);
                pieceToMove.transform.position = piecePos;
                pieceToMove.GetComponent<Piece>().position = cell.position;
                pieceToMove.GetComponent<Piece>().board = board;
                playerPiecesList.Add(pieceToMove);
                pieceToMove = null;
                placingPiece = false;
            }
        }
    }

    private void TurnStatePlacing()
    {
        if (!placingPiece)
        {
            pieceToMove = inventoryManager.GetNextPieceToPlace();
            if (pieceToMove != null) //There are pieces left to place
            {
                placingPiece = true;
            }
            else //There are no pieces left to place
            {
                LightPlayerHalfBoard(false);
                NextTurnState();
            }
        }
        else
        {
            FireScreenRay();
            BoardCell cell = raycastGO?.GetComponent<BoardCell>();
            if (cell != null)
            {
                cursor.transform.position = BoardPositionToWorldPosition(cell.position, 0.01f);
            }
        }
    }

    private void TurnStatePlayerTurn()
    {
        if (!placingPiece)
        {
            if (Input.GetMouseButtonDown(0))
            {
                FireScreenRay();
                Piece piece = raycastGO?.GetComponent<Piece>();
                if (piece != null && piece.color == PieceColor.White)
                {
                    pieceToMove = piece.gameObject;
                    Vector3 piecePos = piece.transform.position + new Vector3(0f, 2f, 0f);
                    pieceToMove.transform.position = piecePos;
                    board.PieceToMove = piece.type;
                    board.MoveStartColumn = piece.position.y;
                    board.MoveStartRow = piece.position.x;
                    board.MovementTesting = true;
                    placingPiece = true;
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                FireScreenRay();
                BoardCell cell = raycastGO?.GetComponent<BoardCell>();
                if (cell != null && IsTargetCellEmpty(cell, PieceColor.White))
                {
                    Vector3 piecePos = cell.transform.position + new Vector3(0f, 0.5f, 0f);
                    pieceToMove.transform.position = piecePos;
                    pieceToMove.GetComponent<Piece>().position = cell.position;
                    ResolveTakeConflicts(cell.position);
                    pieceToMove = null;
                    // board.ClearMovementBoard();
                    board.MovementTesting = false;
                    placingPiece = false;
                    NextTurnState();
                }
            }
        }
    }

    void ResolveTakeConflicts(Vector2Int targetCell)
    {
        if (turnState == BossTurnStates.PlayerTurn)
        {
            foreach (GameObject go in bossPiecesList)
            {
                Piece piece = go.GetComponent<Piece>();
                if (piece.position == targetCell)
                {
                    bossPiecesList.Remove(go);
                    Destroy(go);
                    return;
                }
            }
        }
        else if (turnState == BossTurnStates.BossTurn)
        {
            foreach (GameObject go in playerPiecesList)
            {
                Piece piece = go.GetComponent<Piece>();
                if (piece.position == targetCell)
                {
                    playerPiecesList.Remove(go);
                    Destroy(go);
                    return;
                }
            }
        }
    }

    bool IsTargetCellEmpty(BoardCell target, PieceColor color)
    {
        if (color == PieceColor.White)
        {
            foreach (GameObject go in playerPiecesList)
            {
                if (go.GetComponent<Piece>().position == target.position)
                {
                    return false;
                }
            }
        }
        else if (color == PieceColor.Black)
        {
            foreach (GameObject go in bossPiecesList)
            {
                if (go.GetComponent<Piece>().position == target.position)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private void TurnStateBossTurn()
    {
        pieceToMove = bossPiecesList[Random.Range(0, bossPiecesList.Count)];
        List<Vector2Int> movesList = board.GetMovementOptionsFor(pieceToMove.GetComponent<Piece>());
        int randomIndex = Random.Range(0, movesList.Count);
        Vector2Int randomMove = movesList[randomIndex];
        BoardCell cell = board.matrix[randomMove.x, randomMove.y].cell;
        while (!IsTargetCellEmpty(cell, PieceColor.Black) && movesList.Count > 0)
        {
            movesList.RemoveAt(randomIndex);
            if (movesList.Count > 0)
            {
                randomIndex = Random.Range(0, movesList.Count - 1);
                randomMove = movesList[randomIndex];
                cell = board.matrix[randomMove.x, randomMove.y].cell;
            }
            else
                cell = null;
        }
        if (cell != null)
        {
            Vector3 piecePos = cell.transform.position + new Vector3(0f, 0.5f, 0f);
            pieceToMove.transform.position = piecePos;
            pieceToMove.GetComponent<Piece>().position = cell.position;
            ResolveTakeConflicts(cell.position);
        }
        pieceToMove = null;
        NextTurnState();
    }

    private void TurnStateEndCheck()
    {
        bool isBossAlive = false;

        if (playerPiecesList.Count <= 0)
        {
            isGameOver = true;
            endText.text = "You lose...";
        }
        else
        {
            foreach (GameObject piece in bossPiecesList)
            {
                if (piece.GetComponent<Piece>().type == PieceType.Queen)
                {
                    isBossAlive = true;
                }
            }
            if (!isBossAlive)
            {
                isGameOver = true;
                endText.text = "Victory";
            }
        }
        NextTurnState();
    }

    private void TurnStateEnd()
    {
        if (!endPanelGO.activeSelf)
            endPanelGO.SetActive(true);
    }

    void NextTurnState()
    {
        BossTurnStates tempState = turnState;

        switch (turnState)
        {
            case BossTurnStates.Start: turnState = BossTurnStates.Placing; break;
            case BossTurnStates.Placing: turnState = BossTurnStates.PlayerTurn; break;
            case BossTurnStates.PlayerTurn: turnState = BossTurnStates.EndCheck; break;
            case BossTurnStates.BossTurn: turnState = BossTurnStates.EndCheck; break;
            case BossTurnStates.EndCheck:
                if (isGameOver)
                    turnState = BossTurnStates.End;
                else
                {
                    if (prevTurnState == BossTurnStates.PlayerTurn)
                        turnState = BossTurnStates.BossTurn;
                    else
                        turnState = BossTurnStates.PlayerTurn;
                }
                break;
            case BossTurnStates.End: turnState = BossTurnStates.End; break;
        }
        prevTurnState = tempState;
    }

    void FireScreenRay()
    {
        raycastGO = null;
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Ray cameraRay = cam.ScreenPointToRay(mouse.position.ReadValue());
        Debug.DrawRay(cameraRay.origin, cameraRay.direction);
        if (Physics.Raycast(cameraRay, out RaycastHit hitObject))
        {
            Debug.Log(hitObject.collider.gameObject.name);
            raycastGO = hitObject.collider.gameObject;
        }
    }

    void LightPlayerHalfBoard(bool lightOn)
    {
        if (lightOn)
        {
            for (int i = 0; i < board.NumRows; i++)
            {
                for (int j = 0; j < board.NumColumns / 2; j++)
                {
                    BoardCell cell = board.matrix[j, i].cell;
                    if (cell != null)
                    {
                        GameObject panel = Instantiate(
                            playerHalfBoardPanelGO,
                            BoardPositionToWorldPosition(new Vector2Int(j, i), playerHalfBoardPanelGO.transform.position.y),
                            Quaternion.identity,
                            transform
                        );
                        playerHalfBoardPanels.Add(panel);
                    }
                }
            }
            
        }
        else
        {
            foreach (GameObject panel in playerHalfBoardPanels)
            {
                Destroy(panel);
            }
            playerHalfBoardPanels.Clear();
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }
}
