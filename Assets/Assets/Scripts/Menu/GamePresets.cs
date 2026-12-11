using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePresets : MonoBehaviour
{
    public static List<PieceInfo> ClassicGamePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 0, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 1, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 2, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 3, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 4, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 5, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 6, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 7, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 0, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 7, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 0, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 7, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 2, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 5, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 2, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 5, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.White, new int[] { 3, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 3, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 1, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 1, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 6, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 4, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 4, 7 }));

        return pieces;
    }

    public static List<PieceInfo> FischerGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 0, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 1, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 2, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 3, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 4, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 5, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 6, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 7, 6 }));

        int[] order = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };

        System.Random rng = new System.Random();

        int n = order.Length;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            int value = order[k];
            order[k] = order[n];
            order[n] = value;
        }

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { order[0], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { order[0], 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { order[1], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { order[1], 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { order[2], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { order[2], 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { order[3], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { order[3], 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { order[4], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { order[4], 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { order[5], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { order[5], 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.White, new int[] { order[6], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { order[6], 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { order[7], 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { order[7], 7 }));

        return pieces;
    }

    public static List<PieceInfo> HammerSpearGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.White, new int[] { 0, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.White, new int[] { 1, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.White, new int[] { 2, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.White, new int[] { 3, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.White, new int[] { 4, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.White, new int[] { 5, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.White, new int[] { 6, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.White, new int[] { 7, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.Black, new int[] { 0, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.Black, new int[] { 1, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.Black, new int[] { 2, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.Black, new int[] { 3, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.Black, new int[] { 4, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.Black, new int[] { 5, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnHammer, ChessPiece.PieceTeam.Black, new int[] { 6, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.PawnSpear, ChessPiece.PieceTeam.Black, new int[] { 7, 6 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.RookSpear, ChessPiece.PieceTeam.White, new int[] { 0, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.RookSpear, ChessPiece.PieceTeam.White, new int[] { 7, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.RookSpear, ChessPiece.PieceTeam.Black, new int[] { 0, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.RookSpear, ChessPiece.PieceTeam.Black, new int[] { 7, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.BishopSpear, ChessPiece.PieceTeam.White, new int[] { 2, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.BishopSpear, ChessPiece.PieceTeam.White, new int[] { 5, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.BishopSpear, ChessPiece.PieceTeam.Black, new int[] { 2, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.BishopSpear, ChessPiece.PieceTeam.Black, new int[] { 5, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.QueenSpear, ChessPiece.PieceTeam.White, new int[] { 3, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.QueenSpear, ChessPiece.PieceTeam.Black, new int[] { 3, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.KnightHammer, ChessPiece.PieceTeam.White, new int[] { 1, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.KnightHammer, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.KnightHammer, ChessPiece.PieceTeam.Black, new int[] { 1, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.KnightHammer, ChessPiece.PieceTeam.Black, new int[] { 6, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 4, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 4, 7 }));

        return pieces;
    }

    public static List<PieceInfo> PawnArmyGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 0 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 1 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 2 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 2 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 3 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 3 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 1, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 2, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 3, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 4, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 5, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 6, 4 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 4 }));


        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 0, 9 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 7, 9 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 2, 9 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 5, 9 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 3, 9 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 1, 9 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 6, 9 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 4, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 4, 9 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 0, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 1, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 2, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 3, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 4, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 5, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 6, 8 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 7, 8 }));


        return pieces;
    }

    public static List<PieceInfo> PawnOnlyGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        for (int i = 0; i <= 11; i++)
        {
            for (int j = 0; j <= 11; j++)
            {

                if (i == 0 && j != 6)
                {
                    pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { j, i }));
                }

                if (i == 11 && j != 6)
                {
                    pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { j, i }));
                }

                if (i == 1 || i == 2 || i == 3)
                {
                    pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { j, i }));
                }

                if (i == 8 || i == 9 || i == 10)
                {
                    pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { j, i }));
                }
            }
        }


        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 6, 11 }));

        return pieces;
    }

    public static List<PieceInfo> ColdWarGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 6, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 0, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.White, new int[] { 7, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 0, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Pawn, ChessPiece.PieceTeam.Black, new int[] { 7, 7 }));

        return pieces;
    }

    public static List<PieceInfo> ElitesOnlyGameModePieces()
    {
        List<PieceInfo> pieces = new List<PieceInfo>();

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 0, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 7, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 0, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 7, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 2, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 5, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 2, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 5, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.White, new int[] { 3, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 3, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 1, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 6, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 1, 7 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 6, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.White, new int[] { 4, 0 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.King, ChessPiece.PieceTeam.Black, new int[] { 4, 7 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 0, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 1, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 2, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.White, new int[] { 3, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.White, new int[] { 4, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.White, new int[] { 5, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.White, new int[] { 6, 1 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.White, new int[] { 7, 1 }));

        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 0, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 1, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 2, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 3, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Queen, ChessPiece.PieceTeam.Black, new int[] { 4, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Bishop, ChessPiece.PieceTeam.Black, new int[] { 5, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Knight, ChessPiece.PieceTeam.Black, new int[] { 6, 6 }));
        pieces.Add(new PieceInfo(ChessPiece.PieceName.Rook, ChessPiece.PieceTeam.Black, new int[] { 7, 6 }));

        return pieces;
    }
}