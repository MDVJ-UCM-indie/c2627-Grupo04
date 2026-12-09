using UnityEngine;
using static Constants;
using System;
using UnityEngine.EventSystems;

public class Piece : MonoBehaviour
{
    [SerializeField]
    public PieceType type;
    [SerializeField]
    public PieceColor color;
    [SerializeField]
    public Vector2Int position;
    public PieceManager manager;
    public bool selected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnValidate()
    {
        if (manager == null)
        {
            manager = GetComponentInParent<PieceManager>();
            if (manager == null)
            {
                Debug.Log("Piece manager not found.");
                return;
            }  
        }
        MeshFilter filter = GetComponent<MeshFilter>();
        if (filter == null)
        {
            Debug.Log("Mesh Filter not found.");
            return;
        }
        switch (type) {
            case PieceType.Pawn:   { filter.mesh = manager.pawn_mesh; } break;
            case PieceType.Knight: { filter.mesh = manager.knight_mesh; } break;
            case PieceType.Bishop: { filter.mesh = manager.bishop_mesh; } break;
            case PieceType.Rook:   { filter.mesh = manager.rook_mesh; } break;
            case PieceType.Queen:  { filter.mesh = manager.queen_mesh; } break;
            case PieceType.King:   { filter.mesh = manager.king_mesh; } break;
        }
        MeshCollider collider = GetComponent<MeshCollider>();
        if (collider == null)
        {
            Debug.Log("Mesh collider not found.");
            return;
        }
        switch (type) {
            case PieceType.Pawn:   { collider.sharedMesh = manager.pawn_mesh; } break;
            case PieceType.Knight: { collider.sharedMesh = manager.knight_mesh; } break;
            case PieceType.Bishop: { collider.sharedMesh = manager.bishop_mesh; } break;
            case PieceType.Rook:   { collider.sharedMesh = manager.rook_mesh; } break;
            case PieceType.Queen:  { collider.sharedMesh = manager.queen_mesh; } break;
            case PieceType.King:   { collider.sharedMesh = manager.king_mesh; } break;
        }
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer == null)
        {
            Debug.Log("Mesh renderer couldn't be found.");
            return;
        }
        switch (color)
        {
            case PieceColor.White: { renderer.material = manager.white_material; } break;
            case PieceColor.Black: { renderer.material = manager.black_material; } break;
        }
        UpdatePosition();
    }

    public bool CanMoveTo(Vector2Int destination)
    {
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
                return Math.Abs(diff.x) + Math.Abs(diff.y) == 3;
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
        float y = selected ? 1f : 0f;
        transform.position = manager.BoardPositionToWorldPosition(position, y);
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
