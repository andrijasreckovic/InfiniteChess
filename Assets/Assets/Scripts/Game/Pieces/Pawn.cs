using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UIElements;
using static GameController;

public class Pawn : ChessPiece
{
    #region Data

    private bool isPromotion;

    #endregion

    #region Properties

    public bool IsPromotion
    {
        get => this.isPromotion;
        set
        {
            this.isPromotion = value;
        }
    }

    #endregion


    #region Constructors

    public Pawn(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/Pawn/" + this.Team);
        this.Name = PieceName.Pawn;
        this.LastMove.PosX = -1;
        this.LastMove.PosY = -1;
        this.NumberOfMoves = 0;
        this.MovementType = PieceMovementType.Point;
        this.Clicked = false;
        this.isPromotion = false;
    }

    #endregion


    #region Methods

    public override List<Coordinates> PossibleMoves(GameObject[,] grid, List<ChessPiece> addedPieces, GameController.WinCondition winCondition, PlayerMove lastMove)
    {
        //Calculate all possible moves for Bishop piece
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;

        int step = 1;
        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        if (this.Team == PieceTeam.Black)
        {
            step = -1;
        }

        move = new Coordinates(this.Coords.PosX, this.Coords.PosY + step);

        if (IsMoveInGrid(move, boardWidth, boardHeight))
        {
            if (grid[move.PosX, move.PosY].GetComponent<BoardTile>().ContainsPiece == null)
            {
                possibleMoves.Add(new Coordinates(this.Coords.PosX, this.Coords.PosY + step));

                if (this.LastMove.PosX == -1 && this.LastMove.PosY == -1)
                {
                    if (this.Team == PieceTeam.Black)
                    {
                        step--;
                    }
                    else
                    {
                        step++;
                    }

                    if (grid[this.Coords.PosX, this.Coords.PosY + step].GetComponent<BoardTile>().ContainsPiece == null)
                    {
                        possibleMoves.Add(new Coordinates(this.Coords.PosX, this.Coords.PosY + step));
                    }
                }
            }
        }

        step = 1;
        if (this.Team == PieceTeam.Black)
        {
            step = -1;
        }

        move = new Coordinates(this.Coords.PosX + step, this.Coords.PosY + step);
        CheckDiagonalTiles(move, step, possibleMoves, grid);

        move = new Coordinates(this.Coords.PosX - step, this.Coords.PosY + step);
        CheckDiagonalTiles(move, step, possibleMoves, grid);

        if (lastMove != null)
        {
            move = new Coordinates(this.Coords.PosX + step, this.Coords.PosY);
            CheckAdjecentTiles(move, step, possibleMoves, grid, lastMove);

            move = new Coordinates(this.Coords.PosX - step, this.Coords.PosY);
            CheckAdjecentTiles(move, step, possibleMoves, grid, lastMove);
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
        List<Coordinates> result = new List<Coordinates>();

        Coordinates move;

        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        int step = 1;

        if(this.Team == PieceTeam.Black)
        {
            step = -1;
        }

        move = new Coordinates(this.Coords.PosX - 1, this.Coords.PosY + step);
        if (IsMoveInGrid(move, boardWidth, boardHeight))
        {
            result.Add(move);
        }

        move = new Coordinates(this.Coords.PosX + 1, this.Coords.PosY + step);
        if (IsMoveInGrid(move, boardWidth, boardHeight))
        {
            result.Add(move);
        }

        return result;
    }

    public bool IsMoveInGrid(Coordinates move, int width, int height)
    {
        if(move.PosX >= 0 && move.PosX < width && move.PosY >= 0 && move.PosY < height)
        {
            return true;
        }
        return false;
    }
    public void CheckDiagonalTiles(Coordinates move, int step, List<Coordinates> possibleMoves, GameObject[,] grid)
    {
        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        if (IsMoveInGrid(move, boardWidth, boardHeight))
        {
            BoardTile diagonalTile = grid[move.PosX, move.PosY].GetComponent<BoardTile>();
            if (diagonalTile.ContainsPiece != null && diagonalTile.ContainsPiece.Team != this.Team)
            {
                possibleMoves.Add(new Coordinates(diagonalTile.Coords.PosX, diagonalTile.Coords.PosY));
            }
        }
    }
    public void CheckAdjecentTiles(Coordinates move, int step, List<Coordinates> possibleMoves, GameObject[,] grid, PlayerMove lastMove)
    {
        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        if (IsMoveInGrid(move, boardWidth, boardHeight))
        {
            BoardTile adjecentMove = grid[move.PosX, move.PosY].GetComponent<BoardTile>();
            ChessPiece adjecentPiece = adjecentMove.ContainsPiece;
            if (adjecentPiece != null && adjecentPiece is Pawn && adjecentPiece.Team != this.Team && adjecentPiece.NumberOfMoves == 1 && Mathf.Abs(adjecentPiece.Coords.PosY - adjecentPiece.LastMove.PosY) == 2)
            {
                if (adjecentPiece == lastMove.Piece)
                {
                    move = new Coordinates(move.PosX, move.PosY + step);
                    if (IsMoveInGrid(move, boardWidth, boardHeight))
                    {
                        possibleMoves.Add(new Coordinates(move.PosX, move.PosY));
                    }
                }
            }
        }
    }
    #endregion
}