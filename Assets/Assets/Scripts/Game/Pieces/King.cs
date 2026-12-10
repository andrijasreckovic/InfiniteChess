using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class King : ChessPiece
{
    #region Data

    private List<ChessPiece> defenders;

    #endregion

    #region Properties

    public List<ChessPiece> Defenders
    {
        get => this.defenders;
        set
        {
            this.defenders = value;
        }
    }

    #endregion

    #region Constructors

    public King(int posX, int posY, PieceTeam pieceTeam)
    {
        if (posX < 0 || posY < 0)
        {
            return;
        }

        this.Coords.PosX = posX;
        this.Coords.PosY = posY;
        this.Team = pieceTeam;
        this.PieceSprite = Resources.Load<Sprite>("Pieces/King/" + this.Team);
        this.Name = PieceName.King;
        this.LastMove.PosX = -1;
        this.LastMove.PosY = -1;
        this.NumberOfMoves = 0;
        this.MovementType = PieceMovementType.Point;
        this.defenders = new List<ChessPiece>();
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
                if(i == 0 && j == 0)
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

        //Determine which moves are allowed
        List<Coordinates> allowedMoves = new List<Coordinates>(possibleMoves);

        foreach(Coordinates testMove in possibleMoves)
        {
            BoardTile tile = grid[testMove.PosX, testMove.PosY].GetComponent<BoardTile>();

            foreach(ChessPiece cp in tile.AttackedBy)
            {
                if(cp.Team != this.Team)
                {
                    allowedMoves.Remove(testMove);

                    if (cp.MovementType == PieceMovementType.Line)
                    {
                        if((cp.Coords.PosX == this.Coords.PosX && this.Coords.PosX == testMove.PosX) || (cp.Coords.PosY == this.Coords.PosY && this.Coords.PosY == testMove.PosY) || (Mathf.Abs(cp.Coords.PosX - this.Coords.PosX) - Mathf.Abs(cp.Coords.PosY - this.Coords.PosY) == 0) && (Mathf.Abs(testMove.PosX - this.Coords.PosX) - Mathf.Abs(testMove.PosY - this.Coords.PosY) == 0))
                        {
                            int reversePosX = this.Coords.PosX - testMove.PosX;
                            int reversePosY = this.Coords.PosY - testMove.PosY;

                            allowedMoves.Remove(allowedMoves.Find(x => x.PosX == (this.Coords.PosX + reversePosX) && x.PosY == (this.Coords.PosY + reversePosY)));
                        }
                    }
                }
            }

            if (tile.ContainsPiece != null)
            {
                if(tile.ContainsPiece.Team != this.Team && tile.ContainsPiece.MovementType == PieceMovementType.Line)
                {
                    ChessPiece cp = tile.ContainsPiece;

                    int reversePosX = this.Coords.PosX - testMove.PosX;
                    int reversePosY = this.Coords.PosY - testMove.PosY;

                    allowedMoves.Remove(allowedMoves.Find(x => x.PosX == (this.Coords.PosX + reversePosX) && x.PosY == (this.Coords.PosY + reversePosY)));
                }
            }
        }

        if(this.LastMove.PosX == -1 && this.LastMove.PosY == -1)
        {
            foreach (ChessPiece cp in addedPieces)
            {
                if (cp is Rook && cp.Team == this.Team && cp.LastMove.PosX == -1 && cp.LastMove.PosY == -1 && this.Coords.PosY - cp.Coords.PosY == 0 && Math.Abs(this.Coords.PosX - cp.Coords.PosX) > 2)
                {
                    bool isEnemyPieceAttacking = false;
                    int posXDifference = this.Coords.PosX - cp.Coords.PosX;
                    int kingPosition = this.Coords.PosX;
                    int step = 1;
                    if(posXDifference > 0)
                    {
                        step = -1;
                    }

                    while(posXDifference > 1 || posXDifference < -1)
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
                        if(step == 1)
                        {
                            allowedMoves.Add(new Coordinates(this.Coords.PosX + 2, this.Coords.PosY));
                        }
                        else
                        {
                            allowedMoves.Add(new Coordinates(this.Coords.PosX - 2, this.Coords.PosY));

                        }
                    }
                }
            }
        }

        return allowedMoves;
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

    public void FindDefenders(GameObject[,] grid, List<ChessPiece> addedPieces)
    {
        defenders.Clear();

        if (GetDefender(new Coordinates(0, 1), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(0, 1), this, grid));
        }

        if (GetDefender(new Coordinates(0, -1), this, grid) != null)
        {
          
            defenders.Add(GetDefender(new Coordinates(0, -1), this, grid));
        }

        if (GetDefender(new Coordinates(1, 0), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(1, 0), this, grid));
        }

        if (GetDefender(new Coordinates(-1, 0), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(-1, 0), this, grid));
        }

        if (GetDefender(new Coordinates(1, 1), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(1, 1), this, grid));
        }

        if (GetDefender(new Coordinates(-1, -1), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(-1, -1), this, grid));
        }

        if (GetDefender(new Coordinates(1, -1), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(1, -1), this, grid));
        }

        if (GetDefender(new Coordinates(-1, 1), this, grid) != null)
        {
            defenders.Add(GetDefender(new Coordinates(-1, 1), this, grid));
        }

    }
    public ChessPiece GetDefender(Coordinates increment, ChessPiece piece, GameObject[,] grid)
    {

        CheckMove checkMove = new CheckMove();

        Coordinates currentPosition = new Coordinates(piece.Coords.PosX + increment.PosX, piece.Coords.PosY + increment.PosY);

        int boardWidth = grid.GetLength(0);
        int boardHeight = grid.GetLength(1);

        while (currentPosition.PosX >= 0 && currentPosition.PosX < boardWidth && currentPosition.PosY >= 0 && currentPosition.PosY < boardHeight)
        {
            BoardTile.TileStatus moveStatus = checkMove.ValidateMove(currentPosition, piece, grid);

            if(moveStatus == BoardTile.TileStatus.Empty)
            {
                currentPosition = new Coordinates(currentPosition.PosX + increment.PosX, currentPosition.PosY + increment.PosY);
                continue;
            }

            if(moveStatus == BoardTile.TileStatus.Enemy)
            {
                break;
            }

            if(moveStatus == BoardTile.TileStatus.Ally)
            {
                return grid[currentPosition.PosX, currentPosition.PosY].GetComponent<BoardTile>().ContainsPiece;
            }

            break;
        }

        return null;
    }

    #endregion
}