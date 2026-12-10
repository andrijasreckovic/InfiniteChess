using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PieceInfo
{
    public ChessPiece.PieceName pieceName;
    public ChessPiece.PieceTeam pieceTeam;
    public int[] coords = new int[2];

    public PieceInfo(ChessPiece.PieceName name, ChessPiece.PieceTeam team, int[] coords)
    {
        pieceName = name;
        pieceTeam = team;
        this.coords = coords;
    }
}