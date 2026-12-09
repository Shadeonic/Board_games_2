using System.Text;
using UnityEngine;

public class ChessBoard
{
    public Piece[,] squares = new Piece[8, 8];   // [x, y]: x = column a–h, y = row 1–8
    public PieceColor turn = PieceColor.White;

    public void SetupStart()
    {
        PieceType[] backRow =
        {
            PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
            PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
        };

        squares = new Piece[8, 8];   // all empty (None)

        for (int x = 0; x < 8; x++)
        {
            squares[x, 0] = new Piece(backRow[x], PieceColor.White);
            squares[x, 1] = new Piece(PieceType.Pawn, PieceColor.White);
            squares[x, 6] = new Piece(PieceType.Pawn, PieceColor.Black);
            squares[x, 7] = new Piece(backRow[x], PieceColor.Black);
        }

        turn = PieceColor.White;
    }

    public static bool InBounds(int x, int y) => x >= 0 && x < 8 && y >= 0 && y < 8;

    // For testing: the board as text, White = capital letters
    public string Print()
    {
        StringBuilder sb = new StringBuilder();
        for (int y = 7; y >= 0; y--)   // row 8 at the top, like a real board
        {
            for (int x = 0; x < 8; x++)
                sb.Append(Letter(squares[x, y])).Append(' ');
            sb.AppendLine();
        }
        return sb.ToString();
    }

    static char Letter(Piece p)
    {
        char c = p.type switch
        {
            PieceType.Pawn => 'p',
            PieceType.Knight => 'n',
            PieceType.Bishop => 'b',
            PieceType.Rook => 'r',
            PieceType.Queen => 'q',
            PieceType.King => 'k',
            _ => '.'
        };
        return p.color == PieceColor.White && c != '.' ? char.ToUpper(c) : c;
    }
}