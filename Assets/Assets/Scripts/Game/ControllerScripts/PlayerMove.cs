using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove
{
    //Contains piece and their position at the time. Used to keep track of moves history.

    #region Data

    private ChessPiece piece;
    private Coordinates coords;

    #endregion

    #region Properties

    public ChessPiece Piece
    {
        get => this.piece;
        set
        {
            if (value == null)
            {
                return;
            }

            this.piece = value;
        }
    }
    public Coordinates Coords
    {
        get => this.coords;
        set
        {
            if (value == null)
            {
                return;
            }

            this.coords = value;
        }
    }

    #endregion

    #region Constructors

    public PlayerMove(ChessPiece piece, Coordinates coords)
    {
        if (piece == null || coords == null)
        {
            return;
        }

        this.piece = piece;
        this.coords = coords;
    }

    #endregion
}