using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameController;

public class Queen : ChessPiece
{
    #region Constructors

    public Queen(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/Queen/" + this.Team);
        this.Name = PieceName.Queen;
        this.LastMove.PosX = -1;
        this.LastMove.PosY = -1;
        this.NumberOfMoves = 0;
        this.MovementType = PieceMovementType.Line;
        this.Clicked = false;
    }

    #endregion

    #region Methods

    public override List<Coordinates> PossibleMoves(GameObject[,] grid, List<ChessPiece> addedPieces, GameController.WinCondition winCondition, PlayerMove lastMove)
    {
        List<Coordinates> possibleMoves = new List<Coordinates>();

        LineMovement lineMovement = new LineMovement();

        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(0, 1), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(0, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(1, 0), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(-1, 0), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(1, 1), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(-1, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(1, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryMoves(new Coordinates(-1, 1), this, grid));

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

        LineMovement lineMovement = new LineMovement();

        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(0, 1), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(0, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(1, 0), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(-1, 0), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(1, 1), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(-1, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(1, -1), this, grid));
        possibleMoves.AddRange(lineMovement.TryAttackMoves(new Coordinates(-1, 1), this, grid));

        return possibleMoves;
    }

    #endregion
}