using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineMovement : CheckMove
{
    #region Methods

    public List<Coordinates> TryMoves(Coordinates increment, ChessPiece piece, GameObject[,] grid)
    {
        List<Coordinates> allowedMoves = new List<Coordinates>();

        Coordinates currentPosition = new Coordinates(piece.Coords.PosX + increment.PosX, piece.Coords.PosY + increment.PosY);

        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        while (currentPosition.PosX >= 0 && currentPosition.PosX < boardWidth && currentPosition.PosY >= 0 && currentPosition.PosY < boardHeight)
        {
            BoardTile.TileStatus moveStatus = ValidateMove(currentPosition, piece, grid);
            if (moveStatus == BoardTile.TileStatus.Empty || moveStatus == BoardTile.TileStatus.Enemy)
            {
                allowedMoves.Add(currentPosition);
                currentPosition = new Coordinates(currentPosition.PosX + increment.PosX, currentPosition.PosY + increment.PosY);

                if (moveStatus == BoardTile.TileStatus.Empty)
                    continue;

                break;
            }

            break;
        }

        return allowedMoves;
    }
    public List<Coordinates> TryAttackMoves(Coordinates increment, ChessPiece piece, GameObject[,] grid)
    {
        List<Coordinates> allowedMoves = new List<Coordinates>();

        Coordinates currentPosition = new Coordinates(piece.Coords.PosX + increment.PosX, piece.Coords.PosY + increment.PosY);

        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        while (currentPosition.PosX >= 0 && currentPosition.PosX < boardWidth && currentPosition.PosY >= 0 && currentPosition.PosY < boardHeight)
        {
            BoardTile.TileStatus moveStatus = ValidateMove(currentPosition, piece, grid);
            if (moveStatus == BoardTile.TileStatus.Empty || moveStatus == BoardTile.TileStatus.Enemy || moveStatus == BoardTile.TileStatus.Ally)
            {
                allowedMoves.Add(currentPosition);
                currentPosition = new Coordinates(currentPosition.PosX + increment.PosX, currentPosition.PosY + increment.PosY);

                if (moveStatus == BoardTile.TileStatus.Empty)
                    continue;

                break;
            }

            break;
        }

        return allowedMoves;
    }

    #endregion
}