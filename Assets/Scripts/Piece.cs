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
    public PieceManager manager;
    [SerializeField]
    public Board board;
    [SerializeField]
    public MeshCollider meshCollider;
    [SerializeField]
    public MeshFilter meshFilter;
    [SerializeField]
    public MeshRenderer meshRenderer;
    [SerializeField]
    public bool selected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void OnValidate()
    {
        ApplyAppearance();
        UpdatePosition();
    }

    public void SetType(PieceType newType)
    {
        type = newType;
        ApplyAppearance();
    }

    void ApplyAppearance()
    {

        if (manager != null)
        {
            if (meshFilter != null && meshCollider != null)
            {
                Mesh mesh = null;
                switch (type)
                {
                    case PieceType.Pawn: mesh = manager.pawn_mesh; break;
                    case PieceType.Knight: mesh = manager.knight_mesh; break;
                    case PieceType.Bishop: mesh = manager.bishop_mesh; break;
                    case PieceType.Rook: mesh = manager.rook_mesh; break;
                    case PieceType.Queen: mesh = manager.queen_mesh; break;
                    case PieceType.King: mesh = manager.king_mesh; break;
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
                    case PieceColor.White: meshRenderer.sharedMaterial = manager.white_material; break;
                    case PieceColor.Black: meshRenderer.sharedMaterial = manager.black_material; break;
                }
            }
        }
    }
    /*
    void OnValidate()
    {
        if (manager != null)
        {
            if (meshFilter != null && meshCollider != null)
            {
                switch (type) {
                    case PieceType.Pawn:   { meshFilter.mesh = manager.pawn_mesh;   meshCollider.sharedMesh = manager.pawn_mesh; } break;
                    case PieceType.Knight: { meshFilter.mesh = manager.knight_mesh; meshCollider.sharedMesh = manager.knight_mesh; } break;
                    case PieceType.Bishop: { meshFilter.mesh = manager.bishop_mesh; meshCollider.sharedMesh = manager.bishop_mesh; } break;
                    case PieceType.Rook:   { meshFilter.mesh = manager.rook_mesh;   meshCollider.sharedMesh = manager.rook_mesh; } break;
                    case PieceType.Queen:  { meshFilter.mesh = manager.queen_mesh;  meshCollider.sharedMesh = manager.queen_mesh; } break;
                    case PieceType.King:   { meshFilter.mesh = manager.king_mesh;   meshCollider.sharedMesh = manager.king_mesh; } break;
                }
            }
            if (meshRenderer != null)
            {
                switch (color)
                {
                    case PieceColor.White: { meshRenderer.material = manager.white_material; } break;
                    case PieceColor.Black: { meshRenderer.material = manager.black_material; } break;
                }
            }
        }
        UpdatePosition();
    }
    */
    public bool CanMoveTo(Vector2Int destination)
    {
        if (board != null && !board.IsCellInsideBoard(destination))
        {
            return false;
        }
        Vector2Int diff = destination - position;
        if (diff == Vector2Int.zero)
        {
            return false;
        }
        Vector2Int forward = color == PieceColor.Black ? manager.black_forward : manager.white_forward;
        switch (type)
        {
            case PieceType.Pawn:
                return diff == forward;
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

    public void UpdatePosition()
    {
        if (board != null)
        {
            float y = selected ? 1f : 0f;
            transform.position = board.BoardPositionToWorldPosition(position, y);
        }
    }

    public void Move(Vector2Int destination)
    {
        position = destination;
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePosition();
    }
}
