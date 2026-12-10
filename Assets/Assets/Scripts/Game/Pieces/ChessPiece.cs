using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public abstract class ChessPiece
{
    #region Data

    private Sprite pieceSprite;
    private Coordinates coords = new Coordinates();
    private Coordinates lastMove = new Coordinates();
    private int numberOfMoves;
    private PieceTeam team;
    private PieceName name;
    private bool clicked;
    private PieceMovementType movementType;

    #endregion

    #region Properties

    public Sprite PieceSprite
    {
        get => this.pieceSprite;
        set
        {
            if(value == null)
            {
                return;
            }

            this.pieceSprite = value;
        }
    }
    public Coordinates Coords
    {
        get => this.coords;
        set
        {
            if(value == null)
            {
                return;
            }

            this.coords = value;
        }
    }
    public Coordinates LastMove
    {
        get => this.lastMove;
        set
        {
            if(value == null)
            {
                return;
            }

            this.lastMove = value;
        }
    }
    public int NumberOfMoves
    {
        get => this.numberOfMoves;
        set
        {
            if(value < 0)
            {
                return;
            }

            this.numberOfMoves = value;
        }
    }
    public PieceTeam Team
    {
        get => this.team;
        set
        {
            this.team = value;
        }
    }
    public PieceName Name
    {
        get => this.name;
        set
        {
            this.name = value;
        }
    }
    public bool Clicked
    {
        get => this.clicked;
        set
        {
            this.clicked = value;
        }
    }
    public PieceMovementType MovementType
    {
        get => this.movementType;
        set
        {
            this.movementType = value;
        }
    }

    #endregion

    #region Methods

    public abstract List<Coordinates> PossibleMoves(GameObject[,] grid, List<ChessPiece> addedPieces, GameController.WinCondition winCondition, PlayerMove lastMove = null);
    public abstract List<Coordinates> AttackingTiles(GameObject[,] grid, List<ChessPiece> addedPieces);

    public bool CanDefenfingPieceMove(Coordinates moveCords, ChessPiece attackingPiece, GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        foreach(var cp in addedPieces)
        {
            if(cp is King && cp.team == this.team)
            {
                if ((attackingPiece.coords.PosX == moveCords.PosX && moveCords.PosX == cp.coords.PosX) || (attackingPiece.coords.PosY == moveCords.PosY && moveCords.PosY == cp.coords.PosY))
                {
                    return true;
                }

                if((Math.Abs(attackingPiece.coords.PosX - moveCords.PosX) - Math.Abs(attackingPiece.coords.PosY - moveCords.PosY) == 0) && (Math.Abs(cp.coords.PosX - moveCords.PosX) - Math.Abs(cp.coords.PosY - moveCords.PosY) == 0) && (Math.Abs(cp.coords.PosX - attackingPiece.coords.PosX) - Math.Abs(cp.coords.PosY - attackingPiece.coords.PosY) == 0))
                {
                    return true;
                }

                return false;
            }
        }

        return false;
    }
    public ChessPiece IsPieceDefenderAndAttacked(GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        foreach (ChessPiece cp in addedPieces)
        {
            if (cp is King && cp.team == this.team)
            {
                if((cp as King).Defenders.Count > 0)
                {
                    foreach(ChessPiece defenderPiece in (cp as King).Defenders)
                    {
                        if(this == defenderPiece)
                        {
                            BoardTile tile = grid[this.coords.PosX, this.coords.PosY].GetComponent<BoardTile>();

                            if(tile.AttackedBy.Count > 0)
                            {
                                foreach(ChessPiece attackingDefenderPiece in tile.AttackedBy)
                                {
                                    if(attackingDefenderPiece.team != this.team)
                                    {
                                        if (attackingDefenderPiece.coords.PosX == this.coords.PosX && cp.coords.PosX == this.coords.PosX)
                                        {
                                            return attackingDefenderPiece;
                                        }

                                        if(attackingDefenderPiece.coords.PosY == this.coords.PosY && cp.coords.PosY == this.coords.PosY)
                                        {
                                            return attackingDefenderPiece;
                                        }

                                        if((Math.Abs(attackingDefenderPiece.coords.PosX - this.coords.PosX) - Math.Abs(attackingDefenderPiece.coords.PosY - this.coords.PosY) == 0) && (Math.Abs(cp.coords.PosX - this.coords.PosX) - Math.Abs(cp.coords.PosY - this.coords.PosY) == 0) && (Math.Abs(attackingDefenderPiece.coords.PosX - cp.coords.PosX) - Math.Abs(attackingDefenderPiece.coords.PosY - cp.coords.PosY) == 0))
                                        {
                                            return attackingDefenderPiece;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        return null;
    }
    public ChessPiece IsKingInCheck(GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        foreach(ChessPiece cp in addedPieces)
        {
            if(cp is King && cp.team == this.team)
            {
                BoardTile kingTile = grid[cp.coords.PosX, cp.coords.PosY].GetComponent<BoardTile>();

                if(kingTile.AttackedBy.Count > 0)
                {
                    foreach(ChessPiece attackingPiece in kingTile.AttackedBy)
                    {
                        if(attackingPiece.team != this.team)
                        {
                            return attackingPiece;
                        }
                    }
                }
            }
        }
        return null;
    }
    public bool CanPieceDefendKing(Coordinates tryMove, ChessPiece attackingPiece, GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        foreach (var cp in addedPieces)
        {
            if (cp is King && cp.team == this.team)
            {
                //Check pos X
                if (tryMove.PosX == attackingPiece.coords.PosX && tryMove.PosX == cp.coords.PosX)
                {
                    if(attackingPiece.coords.PosY > cp.coords.PosY)
                    {
                        if (tryMove.PosY > cp.coords.PosY && tryMove.PosY <= attackingPiece.coords.PosY)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (tryMove.PosY >= attackingPiece.coords.PosY && tryMove.PosY < cp.coords.PosY)
                        {
                            return true;
                        }
                    }
                }

                //Check pos Y
                if (tryMove.PosY == attackingPiece.coords.PosY && tryMove.PosY == cp.coords.PosY)
                {
                    if (attackingPiece.coords.PosX > cp.coords.PosX)
                    {
                        if (tryMove.PosX > cp.coords.PosX && tryMove.PosX <= attackingPiece.coords.PosX)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (tryMove.PosX >= attackingPiece.coords.PosX && tryMove.PosX < cp.coords.PosX)
                        {
                            return true;
                        }
                    }
                }

                if((Mathf.Abs(attackingPiece.coords.PosX - tryMove.PosX) - Mathf.Abs(attackingPiece.coords.PosY - tryMove.PosY) == 0) && (Mathf.Abs(cp.coords.PosX - tryMove.PosX) - Mathf.Abs(cp.coords.PosY - tryMove.PosY) == 0) && (Mathf.Abs(cp.coords.PosX - attackingPiece.coords.PosX) - Mathf.Abs(cp.coords.PosY - attackingPiece.coords.PosY) == 0))
                {
                    if (attackingPiece.coords.PosX > cp.coords.PosX)
                    {
                        if (tryMove.PosX > cp.coords.PosX && tryMove.PosX <= attackingPiece.coords.PosX)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (tryMove.PosX >= attackingPiece.coords.PosX && tryMove.PosX < cp.coords.PosX)
                        {
                            return true;
                        }
                    }
                }

                if(tryMove.PosX == attackingPiece.coords.PosX && tryMove.PosY == attackingPiece.coords.PosY)
                {
                    return true;
                }
            }
        }

        return false;
    }
    public List<Coordinates> AllowedMoves(List<Coordinates> possibleMoves, GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        List<Coordinates> allowedMoves = new List<Coordinates>();

        ChessPiece attackingPiece = IsKingInCheck(grid, addedPieces);

        if (attackingPiece != null)
        {
            foreach (Coordinates tryMove in possibleMoves)
            {
                if (CanPieceDefendKing(tryMove, attackingPiece, grid, addedPieces))
                {
                    allowedMoves.Add(tryMove);
                }
            }
        }
        else
        {
            ChessPiece attackingDefenderPiece = IsPieceDefenderAndAttacked(grid, addedPieces);
            if (attackingDefenderPiece != null)
            {
                foreach (Coordinates tryMove in possibleMoves)
                {
                    if (CanDefenfingPieceMove(tryMove, attackingDefenderPiece, grid, addedPieces))
                    {
                        allowedMoves.Add(tryMove);
                    }
                }
            }
            else
            {
                allowedMoves = possibleMoves;
            }
        }

        return allowedMoves;
    }

    #endregion

    #region Enums

    public enum PieceTeam
    {
        White,
        Black
    }
    public enum PieceName
    {
        Pawn,
        Rook,
        Knight,
        Bishop,
        King,
        Queen,
        FearlessKing,
        PawnSpear,
        PawnHammer,
        KnightHammer,
        RookSpear,
        BishopSpear,
        QueenSpear
    }
    public enum PieceMovementType
    {
        Line,
        Point
    }

    #endregion
}