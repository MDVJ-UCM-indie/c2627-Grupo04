using System;
using UnityEngine;
using UnityEngine.EventSystems;
using static Constants;

public class Piece : MonoBehaviour
{
    [SerializeField]
    public PieceType type;
    [SerializeField]
    public PieceColor color;
    [SerializeField]
    public Vector2Int position;
    [SerializeField]
    public PieceManager pieceManager;
    [SerializeField]
    public Board board;
    [SerializeField]
    public TurnManager turn;
    [SerializeField]
    public MeshCollider meshCollider;
    [SerializeField]
    public MeshFilter meshFilter;
    [SerializeField]
    public MeshRenderer meshRenderer;
    [SerializeField]
    public float movementAnimationPercent = 0.9f;
    [SerializeField]
    public float distanceThreshold = 0.05f;
    public bool selected = false;
    public bool moving = false;
    private Vector2Int destination;
    public Vector2Int Forward
    {
        get { return color == PieceColor.Black ? pieceManager.black_forward : pieceManager.white_forward; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void OnValidate()
    {
        ApplyAppearance();
    }

    public void SetType(PieceType newType)
    {
        type = newType;
        ApplyAppearance();
    }

    void ApplyAppearance()
    {
        if (pieceManager != null)
        {
            if (meshFilter != null && meshCollider != null)
            {
                Mesh mesh = null;
                switch (type)
                {
                    case PieceType.Pawn: mesh = pieceManager.pawn_mesh; break;
                    case PieceType.Knight: mesh = pieceManager.knight_mesh; break;
                    case PieceType.Bishop: mesh = pieceManager.bishop_mesh; break;
                    case PieceType.Rook: mesh = pieceManager.rook_mesh; break;
                    case PieceType.Queen: mesh = pieceManager.queen_mesh; break;
                    case PieceType.King: mesh = pieceManager.king_mesh; break;
                }
                if (mesh != null)
                {
                    meshFilter.sharedMesh = mesh;
                    meshCollider.sharedMesh = mesh;
                }
            }
            if (meshRenderer != null)
            {
                switch (color)
                {
                    case PieceColor.White: meshRenderer.sharedMaterial = pieceManager.white_material; break;
                    case PieceColor.Black: meshRenderer.sharedMaterial = pieceManager.black_material; break;
                }
            }
        }
    }

    public bool CanMoveTo(Vector2Int coord)
    {
        if (board != null && !board.IsCellInsideBoard(coord)){
            return false;
        }
        Vector2Int diff = coord - position;
        if (diff == Vector2Int.zero)
        {
            return false;
        }
        switch (type)
        {
            case PieceType.Pawn:
                bool normalMove = diff == Forward;
                bool firstMove = position.y == 1 && diff == 2 * Forward && board.matrix[position.x, position.y + Forward.y].piece == null;
                bool capture = Math.Abs(diff.x) == 1 && diff.y == Forward.y && board.matrix[position.x, position.y + Forward.y].piece != null;
                return normalMove || firstMove || capture;
            case PieceType.Knight:
                return (Math.Abs(diff.x) == 1 && Math.Abs(diff.y) == 2) || (Math.Abs(diff.x) == 2 && Math.Abs(diff.y) == 1);
            case PieceType.Bishop:
                return Math.Abs(diff.x) == Math.Abs(diff.y);
            case PieceType.Rook:
                return Math.Abs(diff.x) == 0 || Math.Abs(diff.y) == 0;
            case PieceType.Queen:
                return Math.Abs(diff.x) == Math.Abs(diff.y) || Math.Abs(diff.x) == 0 || Math.Abs(diff.y) == 0;
            case PieceType.King:
                return Math.Max(Math.Abs(diff.x), Math.Abs(diff.y)) == 1;
        }
        Debug.Log("Invalid piece type '" + type.ToString() + "'.");
        return false;
    }

    public void StartMovement(Vector2Int coord)
    {
        if (board != null)
        {
            destination = coord;
            selected = false;
            moving = true;

            // Add possibly captured piece to inventory
            Piece captured = board.matrix[coord.x, coord.y].piece;
            if (captured != null)
            {
                if (captured == this)
                {
                    Debug.LogError("Capturing myself!!");
                    return;
                }
                turn.AddToInventory(captured.type);
                board.RemovePiece(coord);
            }
            board.Move(position, coord);
            position = destination;
        }
    }

    public void FinishMovement()
    {
        moving = false;
        transform.position = BoardPositionToWorldPosition(destination);
    }

    void FixedUpdate()
    {
        if (selected)
        {
            // Floating effect
            float freq = 3f;
            float height = 0.4f + 0.1f * Mathf.Sin(freq * Time.fixedTime);
            transform.position = new Vector3(transform.position.x, height, transform.position.z);
        }
        if (moving)
        {
            Vector3 target = BoardPositionToWorldPosition(destination);
            transform.position = movementAnimationPercent * transform.position + (1f - movementAnimationPercent) * target;
            if (Vector3.Distance(transform.position, target) < distanceThreshold)
            {
                FinishMovement();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
