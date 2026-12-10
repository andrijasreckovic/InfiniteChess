using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

[Serializable]
public class Coordinates
{
    //X, Y coordinates used for all position in the game, board and pieces alike.

    #region Data

    private int posX;
    private int posY;

    #endregion

    #region Properties

    public int PosX
    {
        get => this.posX;
        set
        {
            this.posX = value;
        }
    }
    public int PosY
    {
        get => this.posY;
        set
        {
            this.posY = value;
        }
    }

    #endregion

    #region Constructors

    public Coordinates()
    {
        this.posX = 0;
        this.posY = 0;
    }
    public Coordinates(int coordX, int coordY)
    {
        this.posX = coordX;
        this.posY = coordY;
    }

    #endregion
}