using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckMove
{
    #region Methods

    public BoardTile.TileStatus ValidateMove(Coordinates move, ChessPiece piece, GameObject[,] grid)
    {
        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        if (move.PosX < 0 || move.PosX >= boardWidth || move.PosY < 0 || move.PosY >= boardHeight)
        {
            return BoardTile.TileStatus.Invalid;
        }

        BoardTile board = grid[move.PosX, move.PosY].GetComponent<BoardTile>();

        if (board.ContainsPiece != null)
        {
            if (board.ContainsPiece.Team != piece.Team)
            {
                return BoardTile.TileStatus.Enemy;
            }

            return BoardTile.TileStatus.Ally;
        }

        return BoardTile.TileStatus.Empty;
    }

    #endregion
}