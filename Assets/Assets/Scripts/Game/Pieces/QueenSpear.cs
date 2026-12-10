using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameController;

public class QueenSpear : ChessPiece
{
    #region Constructors

    public QueenSpear(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/QueenSpear/" + this.Team);
        this.Name = PieceName.QueenSpear;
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
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        move = new Coordinates(this.Coords.PosX - 2, this.Coords.PosY + 2);
        BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX + 2, this.Coords.PosY + 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX + 2, this.Coords.PosY - 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX - 2, this.Coords.PosY - 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        for (int i = -2; i < 3; i += 4)
        {
            move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY);
            validation = checkMove.ValidateMove(move, this, grid);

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
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        move = new Coordinates(this.Coords.PosX - 2, this.Coords.PosY + 2);
        BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX + 2, this.Coords.PosY + 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX + 2, this.Coords.PosY - 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        move = new Coordinates(this.Coords.PosX - 2, this.Coords.PosY - 2);
        validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        for (int i = -2; i < 3; i += 4)
        {
            move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY);
            validation = checkMove.ValidateMove(move, this, grid);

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