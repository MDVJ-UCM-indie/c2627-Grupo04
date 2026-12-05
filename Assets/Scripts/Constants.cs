using UnityEngine;

public class Constants
{
    /*
     * Crear dos enums en un archivo aparte:
Color: valores Blanco y Negro.
Tipos de pieza: Peón, Alfil, Caballo, Torre, Reina, Rey
Powerups: Enum vacío hasta que diseño quiera meter ideas.
Tipos de casilla: Obstáculo, normal, powerup
Fases del juego: Tablero y boss
     */
    public enum PieceColor { White, Black }
    public enum BoardCellColor { White, Black }
    public enum PieceType { Pawn, Knight, Bishop, Rook, Queen, King }
    public enum PowerupType { }
    public enum BoardCellType { Normal, Obstacle, Powerup }
    public enum SceneNames { Board, Boss }
}
