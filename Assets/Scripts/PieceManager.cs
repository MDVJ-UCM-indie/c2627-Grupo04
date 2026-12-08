using UnityEngine;
using static Constants;

public class PieceManager : MonoBehaviour
{
    [SerializeField]
    public float square_length = 1f;
    [SerializeField]
    public Material black_material;
    [SerializeField]
    public Material white_material;
    [SerializeField]
    public Mesh pawn_mesh;
    [SerializeField]
    public Mesh knight_mesh;
    [SerializeField]
    public Mesh bishop_mesh;
    [SerializeField]
    public Mesh rook_mesh;
    [SerializeField]
    public Mesh queen_mesh;
    [SerializeField]
    public Mesh king_mesh;
    [SerializeField]
    public Vector2Int black_forward;
    [SerializeField]
    public Vector2Int white_forward;
    public Piece grabbed_piece;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
