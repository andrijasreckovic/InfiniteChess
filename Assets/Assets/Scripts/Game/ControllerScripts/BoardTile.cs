using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardTile : MonoBehaviour
{
    #region Data

    public Sprite tile_sprite_dark;
    public Sprite tile_sprite_light;

    private ChessPiece containsPiece = null;
    private List<ChessPiece> attackedBy = new List<ChessPiece>();
    private Coordinates coords = new Coordinates();

    #endregion

    #region Properties

    public ChessPiece ContainsPiece
    {
        get => this.containsPiece;
        set
        {
            this.containsPiece = value;
        }
    }
    public List<ChessPiece> AttackedBy
    {
        get => this.attackedBy;
        set
        {
            if (value == null)
            {
                return;
            }

            this.attackedBy = value;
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

    #region Enums

    public enum TileStatus
    {
        Ally,
        Enemy,
        Empty,
        Invalid
    }

    #endregion
}