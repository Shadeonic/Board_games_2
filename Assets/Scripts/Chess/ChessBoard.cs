using System.Collections.Generic;
using System.Text;
using UnityEngine;

public enum GameState { Playing, Check, Checkmate, Stalemate, Draw }

// The chess rules as plain data. Not a MonoBehaviour: it isn't put on any object.
public class ChessBoard
{
    public Piece[,] squares = new Piece[8, 8];   // [x, y]: x = column a–h, y = row 1–8
    public PieceColor turn = PieceColor.White;
    public int halfmoveClock;        // moves since the last capture or pawn move (50-move rule = 100)
    public int fullmoveNumber = 1;   // goes up after every Black move

    // En passant: after a pawn moves 2 squares, the square it jumped over can be captured onto,
    // but only on the very next move
    public bool hasEnPassant;
    public Vector2Int enPassantSquare;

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
        hasEnPassant = false;
        halfmoveClock = 0;
        fullmoveNumber = 1;
    }

    public static bool InBounds(int x, int y) => x >= 0 && x < 8 && y >= 0 && y < 8;

    public static PieceColor Opponent(PieceColor c) =>
        c == PieceColor.White ? PieceColor.Black : PieceColor.White;

    // A full independent copy, used to "try" a move without touching the real board
    public ChessBoard Clone()
    {
        ChessBoard copy = new ChessBoard();
        copy.squares = (Piece[,])squares.Clone();   // Piece is a struct → real copies, not links
        copy.turn = turn;
        copy.hasEnPassant = hasEnPassant;
        copy.enPassantSquare = enPassantSquare;
        copy.halfmoveClock = halfmoveClock;
        copy.fullmoveNumber = fullmoveNumber;
        return copy;
    }

    // ---------- Legal moves ----------
    // A move is legal if, after making it, your own king is NOT attacked.
    // This covers everything: getting out of check, pinned pieces, the king not walking into check.

    public List<Move> GetLegalMovesForPiece(int x, int y)
    {
        List<Move> legal = new List<Move>();
        Piece p = squares[x, y];
        if (p.IsEmpty) return legal;

        foreach (Move m in GetMovesForPiece(x, y))
        {
            ChessBoard test = Clone();
            test.MakeMove(m);
            if (!test.IsInCheck(p.color))
                legal.Add(m);
        }

        return legal;
    }

    public List<Move> GetAllLegalMoves(PieceColor color)
    {
        List<Move> all = new List<Move>();

        for (int x = 0; x < 8; x++)
            for (int y = 0; y < 8; y++)
                if (!squares[x, y].IsEmpty && squares[x, y].color == color)
                    all.AddRange(GetLegalMovesForPiece(x, y));

        return all;
    }

    // State of the player whose turn it is
    public GameState GetState()
    {
        bool inCheck = IsInCheck(turn);
        bool hasMoves = GetAllLegalMoves(turn).Count > 0;

        if (!hasMoves)
            return inCheck ? GameState.Checkmate : GameState.Stalemate;

        return inCheck ? GameState.Check : GameState.Playing;
    }

    // ---------- Check ----------

    public Vector2Int FindKing(PieceColor color)
    {
        for (int x = 0; x < 8; x++)
            for (int y = 0; y < 8; y++)
                if (squares[x, y].type == PieceType.King && squares[x, y].color == color)
                    return new Vector2Int(x, y);

        return new Vector2Int(-1, -1);   // no king (shouldn't happen)
    }

    public bool IsInCheck(PieceColor color)
    {
        Vector2Int king = FindKing(color);
        if (king.x < 0) return false;
        return IsSquareAttacked(king, Opponent(color));
    }

    // Is this square attacked by any piece of color "by"?
    // Trick: look OUTWARD from the square, as if it were each kind of piece,
    // and see whether an enemy piece of that kind is found there.
    public bool IsSquareAttacked(Vector2Int square, PieceColor by)
    {
        foreach (Vector2Int j in KnightJumps)
            if (IsPiece(square + j, PieceType.Knight, by)) return true;

        foreach (Vector2Int s in KingSteps)
            if (IsPiece(square + s, PieceType.King, by)) return true;

        // a pawn attacks diagonally FORWARD, so look diagonally BACK from the square
        int pawnDir = by == PieceColor.White ? 1 : -1;
        if (IsPiece(square + new Vector2Int(-1, -pawnDir), PieceType.Pawn, by)) return true;
        if (IsPiece(square + new Vector2Int(1, -pawnDir), PieceType.Pawn, by)) return true;

        if (RayHits(square, RookDirs, by, PieceType.Rook)) return true;       // rook or queen
        if (RayHits(square, BishopDirs, by, PieceType.Bishop)) return true;   // bishop or queen

        return false;
    }

    bool IsPiece(Vector2Int s, PieceType type, PieceColor color)
    {
        if (!InBounds(s.x, s.y)) return false;
        Piece p = squares[s.x, s.y];
        return !p.IsEmpty && p.type == type && p.color == color;
    }

    // Walk in each direction until the first piece: is it an enemy slider (or queen)?
    bool RayHits(Vector2Int square, Vector2Int[] dirs, PieceColor by, PieceType slider)
    {
        foreach (Vector2Int d in dirs)
        {
            Vector2Int s = square + d;

            while (InBounds(s.x, s.y))
            {
                Piece p = squares[s.x, s.y];
                if (!p.IsEmpty)
                {
                    if (p.color == by && (p.type == slider || p.type == PieceType.Queen))
                        return true;
                    break;   // any other piece blocks the line
                }
                s += d;
            }
        }
        return false;
    }

    // ---------- Move generation ----------
    // How each piece MOVES, without checking for check (that's GetLegalMovesForPiece's job)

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
                AddCastlingMoves(moves, from, p);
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

    // Castling: king moves 2 squares towards a rook, the rook jumps over to the other side.
    // Allowed only if: king and rook never moved, nothing in between,
    // the king is not in check and does not pass through an attacked square.
    // (Landing on an attacked square is already blocked by the legal-move check.)
    void AddCastlingMoves(List<Move> moves, Vector2Int from, Piece king)
    {
        if (king.hasMoved) return;

        int row = from.y;
        PieceColor enemy = Opponent(king.color);
        if (IsSquareAttacked(from, enemy)) return;   // can't castle out of check

        // kingside (short): rook on h, squares f and g empty, f not attacked
        if (IsUnmovedRook(7, row, king.color) &&
            squares[5, row].IsEmpty && squares[6, row].IsEmpty &&
            !IsSquareAttacked(new Vector2Int(5, row), enemy))
        {
            Move m = NewMove(from, new Vector2Int(6, row));
            m.isCastle = true;
            moves.Add(m);
        }

        // queenside (long): rook on a, squares b, c and d empty, d not attacked
        if (IsUnmovedRook(0, row, king.color) &&
            squares[1, row].IsEmpty && squares[2, row].IsEmpty && squares[3, row].IsEmpty &&
            !IsSquareAttacked(new Vector2Int(3, row), enemy))
        {
            Move m = NewMove(from, new Vector2Int(2, row));
            m.isCastle = true;
            moves.Add(m);
        }
    }

    bool IsUnmovedRook(int x, int y, PieceColor color)
    {
        Piece p = squares[x, y];
        return p.type == PieceType.Rook && p.color == color && !p.hasMoved;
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

        // diagonal: normal capture, or en passant
        for (int dx = -1; dx <= 1; dx += 2)
        {
            Vector2Int diag = from + new Vector2Int(dx, dir);
            if (!InBounds(diag.x, diag.y)) continue;

            Piece target = squares[diag.x, diag.y];

            if (!target.IsEmpty && target.color != color)
            {
                AddPawnMove(moves, from, diag, lastRow);
            }
            else if (target.IsEmpty && color == turn && hasEnPassant && diag == enPassantSquare)
            {
                Move ep = NewMove(from, diag);
                ep.isEnPassant = true;
                ep.captured = squares[diag.x, from.y];   // the enemy pawn NEXT to us, not on the target
                moves.Add(ep);
            }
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
        bool wasPawn = moving.type == PieceType.Pawn;

        moving.hasMoved = true;
        if (m.promotion != PieceType.None) moving.type = m.promotion;

        squares[m.to.x, m.to.y] = moving;             // put the changed copy back
        squares[m.from.x, m.from.y] = new Piece();    // empty square

        if (m.isEnPassant)
            squares[m.to.x, m.from.y] = new Piece();  // remove the pawn that was jumped past

        if (m.isCastle)
        {
            bool kingside = m.to.x == 6;
            int rookFromX = kingside ? 7 : 0;
            int rookToX = kingside ? 5 : 3;

            Piece rook = squares[rookFromX, m.from.y];
            rook.hasMoved = true;
            squares[rookToX, m.from.y] = rook;
            squares[rookFromX, m.from.y] = new Piece();
        }

        // en passant is only possible right after a 2-square pawn move
        hasEnPassant = false;
        if (wasPawn && Mathf.Abs(m.to.y - m.from.y) == 2)
        {
            hasEnPassant = true;
            enPassantSquare = new Vector2Int(m.from.x, (m.from.y + m.to.y) / 2);   // the square in between
        }

        // 50-move rule counter: reset by any pawn move or capture
        bool isCapture = !m.captured.IsEmpty;   // en passant captures are included (captured is set for them)
        halfmoveClock = (wasPawn || isCapture) ? 0 : halfmoveClock + 1;

        if (turn == PieceColor.Black) fullmoveNumber++;   // Black just moved → next full move

        turn = Opponent(turn);
    }

    // ---------- Talking to Stockfish ----------

    // The position as a FEN string, the standard text format for chess positions,
    // e.g. "rnbqkbnr/pppppppp/8/8/4P3/8/PPPP1PPP/RNBQKBNR b KQkq e3 0 1"
    public string ToFen()
    {
        StringBuilder sb = new StringBuilder();

        // 1) pieces, row 8 first; numbers = how many empty squares in a row
        for (int y = 7; y >= 0; y--)
        {
            int empty = 0;
            for (int x = 0; x < 8; x++)
            {
                Piece p = squares[x, y];
                if (p.IsEmpty) { empty++; continue; }

                if (empty > 0) { sb.Append(empty); empty = 0; }
                sb.Append(Letter(p));   // White = capital letters, like in FEN
            }
            if (empty > 0) sb.Append(empty);
            if (y > 0) sb.Append('/');
        }

        // 2) whose turn
        sb.Append(turn == PieceColor.White ? " w " : " b ");

        // 3) castling rights
        string castling = "";
        if (HasCastleRight(PieceColor.White, 7)) castling += "K";
        if (HasCastleRight(PieceColor.White, 0)) castling += "Q";
        if (HasCastleRight(PieceColor.Black, 7)) castling += "k";
        if (HasCastleRight(PieceColor.Black, 0)) castling += "q";
        sb.Append(castling == "" ? "-" : castling);

        // 4) en passant square, 5) move counters (not tracked, standard values)
        sb.Append(' ').Append(hasEnPassant ? SquareName(enPassantSquare) : "-");
        sb.Append(' ').Append(halfmoveClock).Append(' ').Append(fullmoveNumber);

        return sb.ToString();
    }

    bool HasCastleRight(PieceColor color, int rookX)
    {
        int row = color == PieceColor.White ? 0 : 7;
        Piece king = squares[4, row];
        return king.type == PieceType.King && king.color == color && !king.hasMoved
            && IsUnmovedRook(rookX, row, color);
    }

    public static string SquareName(Vector2Int s) => ((char)('a' + s.x)).ToString() + (s.y + 1);   // (4,3) → "e4"

    // Turns Stockfish's answer ("e7e5", "e1g1" = castling, "e7e8q" = promotion) into one of OUR legal moves
    public bool TryParseUci(string uci, out Move move)
    {
        move = default;
        if (string.IsNullOrEmpty(uci) || uci.Length < 4) return false;

        Vector2Int from = new Vector2Int(uci[0] - 'a', uci[1] - '1');
        Vector2Int to = new Vector2Int(uci[2] - 'a', uci[3] - '1');
        if (!InBounds(from.x, from.y) || !InBounds(to.x, to.y)) return false;

        foreach (Move m in GetLegalMovesForPiece(from.x, from.y))
        {
            if (m.to != to) continue;

            move = m;
            if (uci.Length >= 5)   // 5th letter = promotion piece
            {
                move.promotion = uci[4] switch
                {
                    'n' => PieceType.Knight,
                    'b' => PieceType.Bishop,
                    'r' => PieceType.Rook,
                    _ => PieceType.Queen
                };
            }
            return true;
        }

        return false;   // not a legal move in our position
    }

    // ---------- Draw rules ----------

    // The position for repetition: pieces + whose turn + castling + en passant (FEN without the counters)
    public string PositionKey()
    {
        string[] parts = ToFen().Split(' ');
        return parts[0] + " " + parts[1] + " " + parts[2] + " " + parts[3];
    }

    public bool IsFiftyMoveDraw() => halfmoveClock >= 100;   // 50 moves by each player

    // Positions where nobody can ever checkmate:
    // only kings / one knight / bishops that all stand on the same square color
    public bool IsInsufficientMaterial()
    {
        int knights = 0;
        bool bishopOnLight = false, bishopOnDark = false;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece p = squares[x, y];
                if (p.IsEmpty || p.type == PieceType.King) continue;

                switch (p.type)
                {
                    case PieceType.Knight:
                        knights++;
                        break;
                    case PieceType.Bishop:
                        if ((x + y) % 2 == 0) bishopOnDark = true;   // a1 (0,0) is dark
                        else bishopOnLight = true;
                        break;
                    default:
                        return false;   // pawn, rook or queen → mate is still possible
                }
            }
        }

        if (knights == 0) return !(bishopOnLight && bishopOnDark);   // no bishops, or all on one color
        if (knights == 1) return !bishopOnLight && !bishopOnDark;    // a single knight and nothing else
        return false;                                                 // two knights, knight + bishop… → play on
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
            PieceType.Pawn => 'p', PieceType.Knight => 'n', PieceType.Bishop => 'b',
            PieceType.Rook => 'r', PieceType.Queen => 'q', PieceType.King => 'k',
            _ => '.'
        };
        return p.color == PieceColor.White && c != '.' ? char.ToUpper(c) : c;
    }
}