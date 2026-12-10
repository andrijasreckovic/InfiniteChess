using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameInfo
{
    public int minutes = 0;
    public float increment = 0;

    public int boardWidth = 8;
    public int boardHeight = 8;

    public GameController.WinCondition winCondition = GameController.WinCondition.Checkmate;

    public List<PieceInfo> addPieces = new List<PieceInfo>();
}