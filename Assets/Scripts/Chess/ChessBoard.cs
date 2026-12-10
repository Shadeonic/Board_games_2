using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The chess rules as plain data. Not a MonoBehaviour: it isn't put on any object.
public class ChessBoard
{
    public Piece[,] squares = new Piece[8, 8];   // [x, y]: x = column a–h, y = row 1–8
    public PieceColor turn = PieceColor.White;

    // Directions and jumps for each kind of piece
    static readonly Vector2Int[] RookDirs =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1)
    };
    static readonly Vector2Int[] BishopDirs =
    {
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };
    static readonly Vector2Int[] KnightJumps =
    {
        new Vector2Int(1, 2), new Vector2Int(2, 1), new Vector2Int(2, -1), new Vector2Int(1, -2),
        new Vector2Int(-1, -2), new Vector2Int(-2, -1), new Vector2Int(-2, 1), new Vector2Int(-1, 2)
    };
    static readonly Vector2Int[] KingSteps =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    // ---------- Setup ----------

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

    // ---------- Move generation ----------
    // For now: how each piece MOVES. Check rules (not leaving your king attacked) come next.

    public List<Move> GetMovesForPiece(int x, int y)
    {
        List<Move> moves = new List<Move>();
        Piece p = squares[x, y];
        if (p.IsEmpty) return moves;

        Vector2Int from = new Vector2Int(x, y);

        switch (p.type)
        {
            case PieceType.Rook:
                AddSlidingMoves(moves, from, p.color, RookDirs);
                break;
            case PieceType.Bishop:
                AddSlidingMoves(moves, from, p.color, BishopDirs);
                break;
            case PieceType.Queen:   // queen = rook + bishop
                AddSlidingMoves(moves, from, p.color, RookDirs);
                AddSlidingMoves(moves, from, p.color, BishopDirs);
                break;
            case PieceType.Knight:
                AddStepMoves(moves, from, p.color, KnightJumps);
                break;
            case PieceType.King:
                AddStepMoves(moves, from, p.color, KingSteps);
                break;
            case PieceType.Pawn:
                AddPawnMoves(moves, from, p.color);
                break;
        }

        return moves;
    }

    // Rook, bishop, queen: walk in each direction until the edge or a piece
    void AddSlidingMoves(List<Move> moves, Vector2Int from, PieceColor color, Vector2Int[] dirs)
    {
        foreach (Vector2Int d in dirs)
        {
            Vector2Int to = from + d;

            while (InBounds(to.x, to.y))
            {
                Piece target = squares[to.x, to.y];

                if (target.IsEmpty)
                {
                    moves.Add(NewMove(from, to));
                }
                else
                {
                    if (target.color != color)
                        moves.Add(NewMove(from, to));   // enemy: capture it
                    break;                               // blocked either way
                }

                to += d;
            }
        }
    }

    // Knight, king: one jump/step in each listed direction
    void AddStepMoves(List<Move> moves, Vector2Int from, PieceColor color, Vector2Int[] steps)
    {
        foreach (Vector2Int s in steps)
        {
            Vector2Int to = from + s;
            if (!InBounds(to.x, to.y)) continue;

            Piece target = squares[to.x, to.y];
            if (target.IsEmpty || target.color != color)
                moves.Add(NewMove(from, to));
        }
    }

    void AddPawnMoves(List<Move> moves, Vector2Int from, PieceColor color)
    {
        int dir = color == PieceColor.White ? 1 : -1;      // White moves up, Black down
        int startRow = color == PieceColor.White ? 1 : 6;
        int lastRow = color == PieceColor.White ? 7 : 0;

        // forward (only onto empty squares)
        Vector2Int one = from + new Vector2Int(0, dir);
        if (InBounds(one.x, one.y) && squares[one.x, one.y].IsEmpty)
        {
            AddPawnMove(moves, from, one, lastRow);

            Vector2Int two = from + new Vector2Int(0, 2 * dir);
            if (from.y == startRow && squares[two.x, two.y].IsEmpty)
                moves.Add(NewMove(from, two));
        }

        // diagonal (only to capture)
        for (int dx = -1; dx <= 1; dx += 2)
        {
            Vector2Int diag = from + new Vector2Int(dx, dir);
            if (!InBounds(diag.x, diag.y)) continue;

            Piece target = squares[diag.x, diag.y];
            if (!target.IsEmpty && target.color != color)
                AddPawnMove(moves, from, diag, lastRow);
        }
    }

    // A pawn reaching the last row is promoted (Queen for now; choosing comes later)
    void AddPawnMove(List<Move> moves, Vector2Int from, Vector2Int to, int lastRow)
    {
        Move m = NewMove(from, to);
        if (to.y == lastRow) m.promotion = PieceType.Queen;
        moves.Add(m);
    }

    Move NewMove(Vector2Int from, Vector2Int to)
    {
        return new Move
        {
            from = from,
            to = to,
            captured = squares[to.x, to.y],   // empty Piece if nothing is there
            promotion = PieceType.None
        };
    }

    // ---------- Making a move ----------

    public void MakeMove(Move m)
    {
        Piece moving = squares[m.from.x, m.from.y];   // a COPY (struct)
        moving.hasMoved = true;
        if (m.promotion != PieceType.None) moving.type = m.promotion;

        squares[m.to.x, m.to.y] = moving;             // put the changed copy back
        squares[m.from.x, m.from.y] = new Piece();    // empty square

        turn = turn == PieceColor.White ? PieceColor.Black : PieceColor.White;
    }

    // ---------- Debug ----------

    // The board as text, White = capital letters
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