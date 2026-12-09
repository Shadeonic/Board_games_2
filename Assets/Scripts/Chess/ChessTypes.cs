using UnityEngine;

public enum PieceType { None, Pawn, Knight, Bishop, Rook, Queen, King }
public enum PieceColor { White, Black }

public struct Piece
{
    public PieceType type;
    public PieceColor color;
    public bool hasMoved;   // needed later for castling and the pawn's double step

    public Piece(PieceType type, PieceColor color)
    {
        this.type = type;
        this.color = color;
        hasMoved = false;
    }

    public bool IsEmpty => type == PieceType.None;
}

public struct Move
{
    public Vector2Int from, to;
    public Piece captured;        // what was taken (needed to undo the move)
    public PieceType promotion;   // None, or what a pawn becomes
    public bool isCastle;
    public bool isEnPassant;
}