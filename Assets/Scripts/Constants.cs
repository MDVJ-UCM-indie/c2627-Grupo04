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
    public static float boardRowSpacing = 1f, boardColumnSpacing = 1f;

    public static Vector3 BoardPositionToWorldPosition(Vector2Int boardPosition, float y = 0f)
    {
        return new Vector3(boardRowSpacing * boardPosition.x, y, boardColumnSpacing * boardPosition.y);
    }

    public static Vector2Int WorldPositionToBoardPosition(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / boardRowSpacing),
            Mathf.FloorToInt(worldPosition.z / boardColumnSpacing)
        );
    }

    public static string GetPieceTypeString(PieceType type) {
        switch (type)
        {
            case PieceType.Pawn:   return "♟";
            case PieceType.Bishop: return "♝";
            case PieceType.Knight: return "♞";
            case PieceType.Rook:   return "♜";
            case PieceType.Queen:  return "♛";
            case PieceType.King:   return "♚";
        }
        return "";
    }
    public static string GetPieceTypeString(PieceType type, PieceColor color) {
        switch (color)
        {
            case PieceColor.Black:
                switch (type)
                {
                    case PieceType.Pawn:   return "♟";
                    case PieceType.Bishop: return "♝";
                    case PieceType.Knight: return "♞";
                    case PieceType.Rook:   return "♜";
                    case PieceType.Queen:  return "♛";
                    case PieceType.King:   return "♚";
                }
                break;
            case PieceColor.White:
                switch (type)
                {
                    case PieceType.Pawn:   return "♙";
                    case PieceType.Bishop: return "♗";
                    case PieceType.Knight: return "♘";
                    case PieceType.Rook:   return "♖";
                    case PieceType.Queen:  return "♕";
                    case PieceType.King:   return "♔";
                }
                break;
        }
        return "";
    }

    public static string GetBoardCellString(BoardCellColor color)
    {
        switch (color)
        {
            case BoardCellColor.White:
                return "□";
            case BoardCellColor.Black:
                return "■";
        }
        return "    ";
    }
}
