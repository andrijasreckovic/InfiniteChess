using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameController;

public class PawnHammer : ChessPiece
{
    #region Constructors

    public PawnHammer(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/PawnHammer/" + this.Team);
        this.Name = PieceName.PawnHammer;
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
        //Calculate all possible moves for Bishop piece
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        int step = 1;

        if (this.Team == PieceTeam.Black)
        {
            step = -1;
        }

        move = new Coordinates(this.Coords.PosX, this.Coords.PosY + step);

        BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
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
        //Calculate all possible moves for Bishop piece
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;
        CheckMove checkMove = new CheckMove();

        int step = 1;

        if (this.Team == PieceTeam.Black)
        {
            step = -1;
        }

        move = new Coordinates(this.Coords.PosX, this.Coords.PosY + step);

        BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

        if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
        {
            possibleMoves.Add(move);
        }

        return possibleMoves;
    }

    #endregion
}