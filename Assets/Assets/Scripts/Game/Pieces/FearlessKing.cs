using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FearlessKing : ChessPiece
{
    #region Constructors

    public FearlessKing(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/King/" + this.Team);
        this.Name = PieceName.FearlessKing;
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

        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                if (i == 0 && j == 0)
                {
                    continue;
                }

                move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY + j);

                BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

                if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy)
                {
                    possibleMoves.Add(move);
                }
            }
        }

        if (this.LastMove.PosX == -1 && this.LastMove.PosY == -1)
        {
            foreach (ChessPiece cp in addedPieces)
            {
                if (cp is Rook && cp.Team == this.Team && cp.LastMove.PosX == -1 && cp.LastMove.PosY == -1 && this.Coords.PosY - cp.Coords.PosY == 0 && Math.Abs(this.Coords.PosX - cp.Coords.PosX) > 2)
                {
                    bool isEnemyPieceAttacking = false;
                    int posXDifference = this.Coords.PosX - cp.Coords.PosX;
                    int kingPosition = this.Coords.PosX;
                    int step = 1;
                    if (posXDifference > 0)
                    {
                        step = -1;
                    }

                    while (posXDifference > 1 || posXDifference < -1)
                    {
                        kingPosition += step;
                        BoardTile tile = grid[kingPosition, this.Coords.PosY].GetComponent<BoardTile>();
                        if (tile.ContainsPiece == null)
                        {
                            foreach (ChessPiece piece in tile.AttackedBy)
                            {
                                if (piece.Team != this.Team)
                                {
                                    isEnemyPieceAttacking = true;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            isEnemyPieceAttacking = true;
                            break;
                        }

                        posXDifference += step;
                    }

                    if (!isEnemyPieceAttacking)
                    {
                        if (step == 1)
                        {
                            possibleMoves.Add(new Coordinates(this.Coords.PosX + 2, this.Coords.PosY));
                        }
                        else
                        {
                            possibleMoves.Add(new Coordinates(this.Coords.PosX - 2, this.Coords.PosY));

                        }
                    }
                }
            }
        }

        return possibleMoves;
    }
    public override List<Coordinates> AttackingTiles(GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        List<Coordinates> possibleMoves = new List<Coordinates>();
        Coordinates move;

        CheckMove checkMove = new CheckMove();

        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                if (i == 0 && j == 0)
                {
                    continue;
                }

                move = new Coordinates(this.Coords.PosX + i, this.Coords.PosY + j);

                BoardTile.TileStatus validation = checkMove.ValidateMove(move, this, grid);

                if (validation == BoardTile.TileStatus.Empty || validation == BoardTile.TileStatus.Enemy || validation == BoardTile.TileStatus.Ally)
                {
                    possibleMoves.Add(move);
                }
            }
        }

        return possibleMoves;
    }

    #endregion
}