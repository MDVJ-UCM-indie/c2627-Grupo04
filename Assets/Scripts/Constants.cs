using UnityEngine;

public class Constants
{
    public enum PieceColor { White, Black }
    public enum BoardCellColor { White, Black }
    public enum PieceType { Pawn, Knight, Bishop, Rook, Queen, King }
    public enum PowerupType { }
    public enum BoardCellType { Normal, Obstacle, Powerup }
    public enum SceneNames { Board, Boss }
    public enum BossTurnStates { Start, Placing, PlayerTurn, BossTurn, EndCheck, End }
}
