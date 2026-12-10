using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameController;

public class RookSpear : ChessPiece
{
    #region Constructors

    public RookSpear(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/RookSpear/" + this.Team);
        this.Name = PieceName.RookSpear;
        this.LastMove.PosX = -1;
        this.LastMove.PosY = -1;
        this.NumberOfMoves = 0;
        this.MovementType = PieceMovementType.Point;
        this.Clicked = false;
    }

    #endregion

    #region Methods

    public override List<Coordinates> PossibleMoves(GameObject[,] grid, List<ChessPiece> addedPieces, GameController.WinCondition winCondition, PlayerMove lastMove)
    {
        //Making and populating a list of all possible moves for Rook piece
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        for(int i = -2; i < 3; i += 4)
        {
            move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY);
            BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

            if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
            {
                possibleMoves.Add(move);
            }

            move = new Coordinates(this.Coords.PosX, this.Coords.PosY + i);
            validation = checkMove.ValidateMove(move, this, grid);

            if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
            {
                possibleMoves.Add(move);
            }
        }


        //Determine which moves are allowed
        if (winCondition == GameController.WinCondition.Checkmate)
        {
            return AllowedMoves(possibleMoves, grid, addedPieces);
        }

        return possibleMoves;
    }
    public override List<Coordinates> AttackingTiles(GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        //Making and populating a list of all possible moves for Rook piece
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        for (int i = -2; i < 3; i += 4)
        {
            move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY);
            BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

            if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
            {
                possibleMoves.Add(move);
            }

            move = new Coordinates(this.Coords.PosX, this.Coords.PosY + i);
            validation = checkMove.ValidateMove(move, this, grid);

            if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
            {
                possibleMoves.Add(move);
            }
        }

        return possibleMoves;
    }

    #endregion
}