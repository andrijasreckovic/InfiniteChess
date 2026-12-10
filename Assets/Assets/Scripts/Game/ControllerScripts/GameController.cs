using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    #region Data

    public GameObject boardTile;
    public GameObject itemHover;
    public GameObject possibleMoveBolt;
    public GameObject chessPiece;
    public GameObject window;

    private List<ChessPiece> addedPieces;

    private int boardWidth = 8;
    private int boardHeight = 8;

    private GameObject[,] grid;
    private List<GameObject> piecesObj;
    private GameObject hover;
    private GameObject[] movesObj;
    private List<PlayerMove> movesHistory;

    private GameObject modal;
    private GameObject[] promotionTiles;
    private ChessPiece[] promotionPiecesArray;
    private GameObject[] promotionPiecesObj;

    private bool isPromotion = false;
    private ChessPiece.PieceTeam playerTurn = ChessPiece.PieceTeam.White;

    private float timerWhite;
    private float timerBlack;

    private int gameTimeDuration;
    private float gameTimeIncrement;

    private WinCondition winCondition = WinCondition.Checkmate;

    private bool drawPauseMenu = false;
    private bool rotateBoard = true;
    private bool isFullscreen = false;
    private Canvas pauseMenu;
    private Canvas optionsMenu;
    private Canvas gameOptionsMenu;
    private Canvas videoOptionsMenu;
    private Toggle fullscreenToggle;
    private TMP_Dropdown resolutionDropdown;
    private Toggle rotateBoardToggle;

    SettingsInfo loadedSettings;

    #endregion

    #region Methods

    // Start is called before the first frame update
    private void Start()
    {
        pauseMenu = GameObject.Find("PauseCanvas").GetComponent<Canvas>();
        optionsMenu = GameObject.Find("OptionsCanvas").GetComponent<Canvas>();
        gameOptionsMenu = GameObject.Find("GameOptionsCanvas").GetComponent<Canvas>();
        videoOptionsMenu = GameObject.Find("VideoOptionsCanvas").GetComponent<Canvas>();
        fullscreenToggle = GameObject.Find("ToggleFullscreen").GetComponent<Toggle>();
        resolutionDropdown = GameObject.Find("DropdownResolution").GetComponent<TMP_Dropdown>();
        rotateBoardToggle = GameObject.Find("ToggleRotation").GetComponent<Toggle>();

        GameInfo loadedData = DataSaver.loadData<GameInfo>("gameState");

        addedPieces = new List<ChessPiece>();

        foreach(PieceInfo piece in loadedData.addPieces)
        {
            CreatePiece(piece);

            if(piece.pieceName == ChessPiece.PieceName.FearlessKing)
            {
                winCondition = WinCondition.LastPieceStanding;
            }
        }

        boardWidth = loadedData.boardWidth;
        boardHeight = loadedData.boardHeight;

        if (loadedData.minutes == 0)
        {
            Destroy(GameObject.Find("TimersCanvas"));
            gameTimeDuration = loadedData.minutes;
        }
        else
        {
            gameTimeDuration = loadedData.minutes;
            gameTimeIncrement = loadedData.increment;

            timerWhite = loadedData.minutes * 60;
            timerBlack = loadedData.minutes * 60;

            GameObject.Find("TimerWhite").GetComponent<TMPro.TextMeshProUGUI>().text = gameTimeDuration.ToString() + ":00";
            GameObject.Find("TimerBlack").GetComponent<TMPro.TextMeshProUGUI>().text = gameTimeDuration.ToString() + ":00";
        }

        loadedSettings = DataSaver.loadData<SettingsInfo>("gameSettings");

        rotateBoard = loadedSettings.rotateBoard;
        rotateBoardToggle.SetIsOnWithoutNotify(rotateBoard);

        isFullscreen = loadedSettings.isFullscreen;
        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);

        resolutionDropdown.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = Screen.width + " x " + Screen.height;

        float units = GenerateBoard();

        GeneratePieces(grid, addedPieces, units);

        MarkTilesAsAttacked();

        SelectDefenders();

    }

    // Update is called once per frame
    private void Update()
    {

        //Detect mouse click on board
        if (Input.GetMouseButtonDown(0) && drawPauseMenu == false)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(ray, out hit))
            {
                if(hit.transform != null)
                {
                    if (isPromotion)
                    {
                        //Select piece on clicked board tile
                        ChessPiece selectedPiece = null;
                        for (int i = 0; i < promotionPiecesObj.Length; i++)
                        {
                            if ((Vector2)hit.transform.position == (Vector2)promotionPiecesObj[i].transform.position)
                            {
                                selectedPiece = promotionPiecesArray[i];
                                break;
                            }
                        }

                        if (selectedPiece == null)
                        {
                            return;
                        }

                        for(int i=0; i < addedPieces.Count; i++)
                        {
                            if(addedPieces[i] is Pawn)
                            {
                                if ((addedPieces[i] as Pawn).IsPromotion)
                                {
                                    switch (selectedPiece.Name)
                                    {
                                        case ChessPiece.PieceName.Rook:
                                            addedPieces[i] = new Rook(addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY, addedPieces[i].Team);
                                            break;

                                        case ChessPiece.PieceName.Knight:
                                            addedPieces[i] = new Knight(addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY, addedPieces[i].Team);
                                            break;

                                        case ChessPiece.PieceName.Bishop:
                                            addedPieces[i] = new Bishop(addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY, addedPieces[i].Team);
                                            break;

                                        case ChessPiece.PieceName.Queen:
                                            addedPieces[i] = new Queen(addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY, addedPieces[i].Team);
                                            break;
                                    }

                                    piecesObj[i].GetComponent<SpriteRenderer>().sprite = selectedPiece.PieceSprite;

                                    this.isPromotion = false;

                                    foreach(GameObject cp in promotionPiecesObj)
                                    {
                                        Destroy(cp);
                                    }
                                    promotionPiecesObj = null;

                                    foreach(GameObject tile in promotionTiles)
                                    {
                                        Destroy(tile);
                                    }
                                    promotionTiles = null;

                                    promotionPiecesArray = null;

                                    Destroy(modal);

                                    UnmarkAttackedTiles();
                                    MarkTilesAsAttacked();

                                    ChangeTurn();
                                }
                            }
                        }
                    }
                    else
                    {
                        MouseClickType click = ClickType(hit);

                        switch (click)
                        {
                            case MouseClickType.Bullet:
                                MovePiece(hit);
                                break;

                            case MouseClickType.Piece:
                                SelectPiece(hit);
                                break;

                            case MouseClickType.SelectedPiece:
                                DeselectPiece(hit);
                                break;

                            case MouseClickType.Board:
                                break;
                        }
                    }
                }
            }
        }

        //Time control
        if(gameTimeDuration > 0 && movesHistory.Count > 0 && drawPauseMenu == false)
        {
            if(playerTurn == ChessPiece.PieceTeam.White)
            {
                timerWhite -= Time.deltaTime;
                int minutes = Mathf.FloorToInt(timerWhite / 60);
                int seconds = Mathf.FloorToInt(timerWhite % 60);
                GameObject.Find("TimerWhite").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
            if(playerTurn == ChessPiece.PieceTeam.Black)
            {
                timerBlack -= Time.deltaTime;
                int minutes = Mathf.FloorToInt(timerBlack / 60);
                int seconds = Mathf.FloorToInt(timerBlack % 60);
                GameObject.Find("TimerBlack").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }

            if(timerBlack <= 0)
            {
                timerBlack = 0;
                int minutes = Mathf.FloorToInt(timerBlack / 60);
                int seconds = Mathf.FloorToInt(timerBlack % 60);
                GameObject.Find("TimerBlack").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);

                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;
                GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "White won by time";
                gameTimeDuration = 0;
            }
            if(timerWhite <= 0)
            {
                timerWhite = 0;
                int minutes = Mathf.FloorToInt(timerWhite / 60);
                int seconds = Mathf.FloorToInt(timerWhite % 60);
                GameObject.Find("TimerWhite").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);

                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;
                GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "Black won by time";
                gameTimeDuration = 0;
            }
        }

        //Pause menu control
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (!drawPauseMenu)
            {
                drawPauseMenu = true;
            }
            else
            {
                drawPauseMenu = false;
            }
        }
    }

    private void OnGUI()
    {
        if(drawPauseMenu)
        {
            if(optionsMenu.enabled == false && gameOptionsMenu.enabled == false && videoOptionsMenu.enabled == false)
            pauseMenu.enabled = true;
        }
        else
        {
            pauseMenu.enabled = false;
        }
    }

    public float GenerateBoard()
    {
        //Generate board
        grid = new GameObject[boardWidth, boardHeight];

        //Taking visible screen resolution
        float screenHeightInUnits = Camera.main.orthographicSize * 2;
        float screenWidthInUnits = screenHeightInUnits * Screen.width / Screen.height;

        //Setting borders for usable resolution
        float usableHeight = screenHeightInUnits - 2;
        float usableWidth = screenWidthInUnits - 2;

        //Calculating and setting single tile size
        float unitsPerTile = (usableHeight / boardHeight);
        float tileMultiplier = unitsPerTile / 0.16f;

        if (unitsPerTile * boardWidth > usableWidth)
        {
            unitsPerTile = (usableWidth / boardWidth);
            tileMultiplier = unitsPerTile / 0.16f;
        }

        boardTile.transform.localScale = new Vector3(tileMultiplier, tileMultiplier, 1);

        //Setting colider size
        boardTile.GetComponent<BoxCollider>().size = new Vector2(unitsPerTile / tileMultiplier, unitsPerTile / tileMultiplier);

        //Setting item hover size
        itemHover.transform.localScale = new Vector3(tileMultiplier / 2, tileMultiplier / 2, 1);

        //Setting modal size
        window.transform.localScale = new Vector3(5, 4, 1);

        //Setting bullet size
        possibleMoveBolt.transform.localScale = new Vector3(tileMultiplier / 6, tileMultiplier / 6, 1);

        //Setting starting position for board generation
        float startingHeight = (-screenHeightInUnits / 2) + ((screenHeightInUnits - (unitsPerTile * boardHeight)) / 2) + (unitsPerTile / 2);
        float startingWidth = (-screenWidthInUnits / 2) + ((screenWidthInUnits - (unitsPerTile * boardWidth)) / 2) + (unitsPerTile / 2);

        float tempHeight = startingHeight;
        float tempWidth = startingWidth;

        //Boolean used to switch tile colors
        bool switchTileColor = true;

        //Generating tiles
        for (int i = 0; i < boardWidth; i++)
        {
            for (int j = 0; j < boardHeight; j++)
            {

                if (switchTileColor)
                {
                    grid[i, j] = Instantiate(boardTile);
                    grid[i, j].GetComponent<SpriteRenderer>().sprite = grid[i, j].GetComponent<BoardTile>().tile_sprite_dark;
                    grid[i, j].transform.position = new Vector3(tempWidth, tempHeight, -1f);
                    grid[i, j].GetComponent<BoardTile>().Coords.PosX = i;
                    grid[i, j].GetComponent<BoardTile>().Coords.PosY = j;

                    switchTileColor = !switchTileColor;
                }
                else
                {
                    grid[i, j] = Instantiate(boardTile) as GameObject;
                    grid[i, j].GetComponent<SpriteRenderer>().sprite = grid[i, j].GetComponent<BoardTile>().tile_sprite_light;
                    grid[i, j].transform.position = new Vector3(tempWidth, tempHeight, -1f);
                    grid[i, j].GetComponent<BoardTile>().Coords.PosX = i;
                    grid[i, j].GetComponent<BoardTile>().Coords.PosY = j;

                    switchTileColor = !switchTileColor;
                }
                tempHeight += unitsPerTile;
                grid[i, j].GetComponent<BoardTile>().Coords.PosX = i;
                grid[i,j].GetComponent<BoardTile>().Coords.PosY = j;
            }
            tempWidth += unitsPerTile;
            tempHeight = startingHeight;
            
            if(boardHeight % 2 == 0)
            {
                switchTileColor = !switchTileColor;
            }

        }

        return unitsPerTile;
    }
    public void GeneratePieces(GameObject[,] grid, List<ChessPiece> pieces, float units)
    {
        piecesObj = new List<GameObject>();

        movesHistory = new List<PlayerMove>();

        float pieceMultiplier = units / 0.32f;

        chessPiece.transform.localScale = new Vector3(pieceMultiplier, pieceMultiplier, 1);

        for(int i = 0; i < pieces.Count; i++)
        {
            piecesObj.Add(Instantiate(chessPiece));

            piecesObj[i].GetComponent<SpriteRenderer>().sprite = pieces[i].PieceSprite;

            piecesObj[i].transform.position = grid[pieces[i].Coords.PosX,pieces[i].Coords.PosY].transform.position;
            piecesObj[i].transform.position = new Vector3(piecesObj[i].transform.position.x, piecesObj[i].transform.position.y, -2);

            //Assign piece to grid tile
            grid[addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY].GetComponent<BoardTile>().ContainsPiece = addedPieces[i];
        }
    }
    public MouseClickType ClickType(RaycastHit hit)
    {
        for (int i = 0; i < boardWidth; i++)
        {
            for (int j = 0; j < boardHeight; j++)
            {
                if (grid[i, j].transform.position == hit.transform.position)
                {
                    if (movesObj != null)
                    {
                        foreach (GameObject move in movesObj)
                        {
                            if ((Vector2)move.transform.position == (Vector2)hit.transform.position)
                            {
                                return MouseClickType.Bullet;
                            }
                        }
                    }

                    for(int k = 0; k < piecesObj.Count; k++)
                    {
                        if ((Vector2)piecesObj[k].transform.position == (Vector2)hit.transform.position)
                        {
                            if (addedPieces[k].Clicked)
                            {
                                return MouseClickType.SelectedPiece;
                            }

                            return MouseClickType.Piece;
                        }
                    }
                }
            }
        }

        return MouseClickType.Board;
    }
    public void SelectPiece(RaycastHit hit)
    {
        //Select piece on clicked board tile
        ChessPiece selectedPiece = null;
        for (int i = 0; i < piecesObj.Count; i++)
        {
            if ((Vector2)hit.transform.position == (Vector2)piecesObj[i].transform.position)
            {
                selectedPiece = addedPieces[i];
                break;
            }
        }

        if (selectedPiece == null || selectedPiece.Team != playerTurn)
        {
            return;
        }

        foreach (ChessPiece pc in addedPieces)
        {
            pc.Clicked = false;

            if (pc.Coords.PosX == selectedPiece.Coords.PosX && pc.Coords.PosY == selectedPiece.Coords.PosY)
            {
                pc.Clicked = true;
            }
        }

        //Set item hover on clicked piece
        foreach (GameObject tile in grid)
        {
            if (tile.GetComponent<BoardTile>().Coords.PosX == selectedPiece.Coords.PosX && tile.GetComponent<BoardTile>().Coords.PosY == selectedPiece.Coords.PosY)
            {
                if (hover == null)
                {
                    hover = Instantiate(itemHover);
                }

                hover.transform.position = tile.transform.position - new Vector3(0, 0, 1);
                break;
            }
        }

        List<Coordinates> possiblePieceMoves = new List<Coordinates>();

        if (selectedPiece is Pawn)
        {
            if(movesHistory.Count == 0)
            {
                possiblePieceMoves = selectedPiece.PossibleMoves(grid, addedPieces, winCondition);
            }
            else
            {
                possiblePieceMoves = selectedPiece.PossibleMoves(grid, addedPieces, winCondition, movesHistory.Last());
            }
        }
        else
        {
            possiblePieceMoves = selectedPiece.PossibleMoves(grid, addedPieces, winCondition);
        }

        //Sets bullets for possible moves
        if (movesObj != null)
        {
            foreach (GameObject move in movesObj)
            {
                Destroy(move);
            }
        }

        movesObj = new GameObject[possiblePieceMoves.Count];

        for (int i = 0; i < possiblePieceMoves.Count; i++)
        {
            movesObj[i] = Instantiate(possibleMoveBolt);
            movesObj[i].transform.position = grid[possiblePieceMoves[i].PosX, possiblePieceMoves[i].PosY].transform.position + new Vector3(0, 0, -2);
        }
    }
    public void DeselectPiece(RaycastHit hit)
    {
        foreach(ChessPiece cp in addedPieces)
        {
            cp.Clicked = false;
        }

        foreach(GameObject move in movesObj)
        {
            Destroy(move);
        }
        movesObj = null;

        Destroy(hover);
    }
    public void MovePiece(RaycastHit hit)
    {
        foreach (GameObject move in movesObj)
        {
            if ((Vector2)move.transform.position == (Vector2)hit.transform.position)
            {
                BoardTile selectedTile = ReturnTile(hit);

                for(int i = 0; i < addedPieces.Count; i++)
                {
                    if(addedPieces[i].Coords.PosX == selectedTile.Coords.PosX && addedPieces[i].Coords.PosY == selectedTile.Coords.PosY)
                    {
                        RemovePiece(i);
                        break;
                    }
                }

                for (int i = 0; i < addedPieces.Count; i++)
                {
                    if (addedPieces[i].Clicked == true) //izbrisati?
                    {
                        ChessPiece piece = addedPieces[i];

                        if(piece is Pawn)
                        {
                            int step = -1;
                            if(piece.Team == ChessPiece.PieceTeam.Black)
                            {
                                step = 1;
                            }

                            Coordinates checkTile = new Coordinates(selectedTile.Coords.PosX, selectedTile.Coords.PosY + step);

                            if (IsMoveInGrid(checkTile, boardWidth, boardHeight))
                            {
                                BoardTile closeTile = grid[checkTile.PosX, checkTile.PosY].GetComponent<BoardTile>();

                                if(closeTile.ContainsPiece != null && closeTile.ContainsPiece is Pawn && closeTile.ContainsPiece.Team != piece.Team)
                                {
                                    if(movesHistory.Last().Piece == closeTile.ContainsPiece && closeTile.ContainsPiece.NumberOfMoves == 1 && Mathf.Abs(closeTile.ContainsPiece.Coords.PosY - closeTile.ContainsPiece.LastMove.PosY) == 2)
                                    {
                                        for(int j = 0; j < addedPieces.Count; j++)
                                        {
                                            if (addedPieces[j] == closeTile.ContainsPiece)
                                            {
                                                RemovePiece(j);
                                                break;
                                            }
                                        }
                                    }
                                }

                            }
                        }
                    }
                }

                for(int i = 0; i < addedPieces.Count; i++)
                {
                    if(addedPieces[i].Clicked == true)
                    {
                        ChessPiece piece = addedPieces[i];

                        if (piece is King)
                        {
                            int spacing = piece.Coords.PosX - selectedTile.Coords.PosX;
                            int step = 1;
                            int moveTile = piece.Coords.PosX;
                            int endPosition = boardWidth;

                           if(Math.Abs(spacing) == 2)
                            {
                                if (spacing > 0)
                                {
                                    step = -1;
                                    endPosition = -1;
                                }

                                BoardTile rookNewTile = grid[selectedTile.Coords.PosX - step,selectedTile.Coords.PosY].GetComponent<BoardTile>();

                                while(moveTile != endPosition)
                                {
                                    Coordinates takeTile = new Coordinates(moveTile, piece.Coords.PosY);
                                    if(IsMoveInGrid(takeTile,boardWidth, boardHeight))
                                    {
                                        BoardTile boardTile = grid[takeTile.PosX, takeTile.PosY].GetComponent<BoardTile>();

                                        if(boardTile.ContainsPiece != null && boardTile.ContainsPiece is Rook)
                                        {
                                            for (int j = 0; j < addedPieces.Count; j++)
                                            {
                                                if(boardTile.ContainsPiece == addedPieces[j])
                                                {
                                                    addedPieces[j].LastMove = addedPieces[j].Coords;
                                                    addedPieces[j].Coords = rookNewTile.Coords;
                                                    piecesObj[j].transform.position = rookNewTile.transform.position + new Vector3(0, 0, -1);

                                                    grid[addedPieces[j].Coords.PosX, addedPieces[j].Coords.PosY].GetComponent<BoardTile>().ContainsPiece = addedPieces[j];
                                                    grid[addedPieces[j].LastMove.PosX, addedPieces[j].LastMove.PosY].GetComponent<BoardTile>().ContainsPiece = null;

                                                    break;
                                                }
                                            }
                                        }
                                    }

                                    moveTile += step;
                                }
                           }
                            
                        }

                        piece.LastMove = piece.Coords;
                        piece.NumberOfMoves++;

                        piece.Coords = selectedTile.Coords;

                        piecesObj[i].transform.position = selectedTile.transform.position + new Vector3(0, 0, -1);

                        piece.Clicked = false;

                        grid[piece.Coords.PosX, piece.Coords.PosY].GetComponent<BoardTile>().ContainsPiece = piece;
                        grid[piece.LastMove.PosX, piece.LastMove.PosY].GetComponent<BoardTile>().ContainsPiece = null;

                        movesHistory.Add(new PlayerMove(piece, piece.Coords));

                        if(piece is Pawn)
                        {
                            if((piece.Team == ChessPiece.PieceTeam.White && piece.Coords.PosY == boardHeight - 1) || (piece.Team == ChessPiece.PieceTeam.Black && piece.Coords.PosY == 0))
                            {
                                isPromotion = true;
                                (piece as Pawn).IsPromotion = true;

                                modal = Instantiate(window);
                                modal.transform.position = new Vector3(0, 0, -3);

                                promotionTiles = new GameObject[4];

                                float modalTileWidth = -1.5f;
                                for(int j = 0; j < promotionTiles.Length; j++)
                                {
                                    if(j % 2 == 0)
                                    {
                                        promotionTiles[j] = Instantiate(boardTile);
                                        promotionTiles[j].GetComponent<SpriteRenderer>().sprite = promotionTiles[j].GetComponent<BoardTile>().tile_sprite_dark;
                                        promotionTiles[j].transform.position = new Vector3(modalTileWidth, 0, -4f);
                                        promotionTiles[j].GetComponent<BoardTile>().Coords.PosX = j;
                                        promotionTiles[j].GetComponent<BoardTile>().Coords.PosY = j;
                                    }
                                    else
                                    {
                                        promotionTiles[j] = Instantiate(boardTile);
                                        promotionTiles[j].GetComponent<SpriteRenderer>().sprite = promotionTiles[j].GetComponent<BoardTile>().tile_sprite_light;
                                        promotionTiles[j].transform.position = new Vector3(modalTileWidth, 0, -4f);
                                        promotionTiles[j].GetComponent<BoardTile>().Coords.PosX = j;
                                        promotionTiles[j].GetComponent<BoardTile>().Coords.PosY = j;
                                    }

                                    modalTileWidth += 1f;
                                }

                                Rook r = new Rook(0, 0, piece.Team);
                                Knight k = new Knight(0, 0, piece.Team);
                                Bishop b = new Bishop(0, 0, piece.Team);
                                Queen q = new Queen(0, 0, piece.Team);

                                promotionPiecesArray = new ChessPiece[4];

                                promotionPiecesArray[0] = r;
                                promotionPiecesArray[1] = k;
                                promotionPiecesArray[2] = b;
                                promotionPiecesArray[3] = q;

                                promotionPiecesObj = new GameObject[4];

                                for (int j = 0; j < promotionPiecesArray.Length; j++)
                                {
                                    promotionPiecesObj[j] = Instantiate(chessPiece);

                                    promotionPiecesObj[j].GetComponent<SpriteRenderer>().sprite = promotionPiecesArray[j].PieceSprite;

                                    promotionPiecesObj[j].transform.position = promotionTiles[j].transform.position + new Vector3(0, 0, -1);

                                    if(playerTurn == ChessPiece.PieceTeam.Black)
                                    {
                                        if(rotateBoard)
                                        {
                                            promotionPiecesObj[j].transform.rotation = Quaternion.Euler(0, 0, 180);
                                        }
                                    }

                                    //Assign piece to grid tile
                                    promotionTiles[j].GetComponent<BoardTile>().ContainsPiece = addedPieces[i];
                                }
                            }
                        }

                        UnmarkAttackedTiles();
                        MarkTilesAsAttacked();
                        SelectDefenders();

                        if (!isPromotion)
                        {
                            ChangeTurn();
                        }
                    }
                }
            }
        }
        DeselectPiece(hit);

        //Time increment
        if(gameTimeDuration > 0)
        {
            if (movesHistory.Count % 2 == 0)
            {
                if (timerBlack + gameTimeIncrement <= gameTimeDuration * 60)
                {
                    timerBlack += gameTimeIncrement;
                }
                else
                {
                    timerBlack = gameTimeDuration * 60;
                }
                int minutes = Mathf.FloorToInt(timerBlack / 60);
                int seconds = Mathf.FloorToInt(timerBlack % 60);
                GameObject.Find("TimerBlack").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
            else
            {
                if (timerWhite + gameTimeIncrement <= gameTimeDuration * 60)
                {
                    timerWhite += gameTimeIncrement;
                }
                else
                {
                    timerWhite = gameTimeDuration * 60;
                }
                int minutes = Mathf.FloorToInt(timerWhite / 60);
                int seconds = Mathf.FloorToInt(timerWhite % 60);
                GameObject.Find("TimerWhite").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
    }
    public void RemovePiece(int index)
    {
        grid[addedPieces[index].Coords.PosX, addedPieces[index].Coords.PosY].GetComponent<BoardTile>().ContainsPiece = null;

        addedPieces.Remove(addedPieces[index]);
        Destroy(piecesObj[index]);
        piecesObj.Remove(piecesObj[index]);

        UnmarkAttackedTiles();
        MarkTilesAsAttacked();
        SelectDefenders();
    }
    public BoardTile ReturnTile(RaycastHit hit)
    {
        for (int i = 0; i < boardWidth; i++)
        {
            for (int j = 0; j < boardHeight; j++)
            {
                if (grid[i, j].transform.position == hit.transform.position)
                {
                    return grid[i, j].GetComponent<BoardTile>();
                }
            }
        }
        return null;
    }
    public void MarkTilesAsAttacked(ChessPiece selectedPiece)
    {
        List<Coordinates> possibleMoves = selectedPiece.AttackingTiles(grid, addedPieces);

        foreach (Coordinates move in possibleMoves)
        {
            BoardTile tile = grid[move.PosX, move.PosY].GetComponent<BoardTile>();

            if (!tile.AttackedBy.Contains(selectedPiece))
            {
                tile.AttackedBy.Add(selectedPiece);
            }
        }
    }
    public void UnmarkAttackedTiles(ChessPiece selectedPiece)
    {
        List<Coordinates> possibleMoves = selectedPiece.AttackingTiles(grid, addedPieces);

        foreach (Coordinates move in possibleMoves)
        {
            BoardTile tile = grid[move.PosX, move.PosY].GetComponent<BoardTile>();

            if (tile.AttackedBy.Contains(selectedPiece))
            {
                tile.AttackedBy.Remove(selectedPiece);
            }
        }
    }
    public void MarkTilesAsAttacked()
    {
        foreach(ChessPiece piece in addedPieces)
        {
            MarkTilesAsAttacked(piece);
        }
    }
    public void UnmarkAttackedTiles()
    {
        foreach(GameObject tile in grid)
        {
            BoardTile bt = tile.GetComponent<BoardTile>();

            bt.AttackedBy.Clear();
        }
    }
    public bool IsMoveInGrid(Coordinates move, int width, int height)
    {
        if (move.PosX >= 0 && move.PosX < width && move.PosY >= 0 && move.PosY < height)
        {
            return true;
        }
        return false;
    }
    public void SelectDefenders()
    {
        foreach(ChessPiece cp in addedPieces)
        {
            if(cp is King)
            {
                (cp as King).FindDefenders(grid,addedPieces);
            }
        }
    }
    public void ChangeTurn()
    {
        float rotation = 0f;

        if (playerTurn == ChessPiece.PieceTeam.White)
        {
            playerTurn = ChessPiece.PieceTeam.Black;
            rotation = 180f;
        }
        else
        {
            playerTurn = ChessPiece.PieceTeam.White;
            rotation = 0f;
        }

        if(rotateBoard)
        {
            GameObject.FindGameObjectWithTag("MainCamera").transform.rotation = Quaternion.Euler(0, 0, rotation);
            GameObject.FindGameObjectWithTag("Background").transform.rotation = Quaternion.Euler(0, 0, rotation);
            for (int i = 0; i < addedPieces.Count; i++)
            {
                piecesObj[i].transform.rotation = Quaternion.Euler(0, 0, rotation);
            }
        }

        if (winCondition == WinCondition.Checkmate)
        {
            ChessPiece kingPiece = null;

            bool isGameOver = true;

            foreach(ChessPiece piece in addedPieces)
            {
                if (piece.Team == playerTurn)
                {
                    List<Coordinates> possiblePieceMoves = piece.PossibleMoves(grid, addedPieces, winCondition, movesHistory.Last());

                    if (possiblePieceMoves.Count > 0)
                    {
                        isGameOver = false;
                    }

                    if (piece is King && piece.Team == playerTurn)
                    {
                        kingPiece = piece;
                    }
                }
            }

            if (isGameOver)
            {
                Ending endingType = Ending.Stalemate;

                if (kingPiece != null)
                {
                    BoardTile kingTile = grid[kingPiece.Coords.PosX, kingPiece.Coords.PosY].GetComponent<BoardTile>();

                    if (kingTile.AttackedBy.Count > 0)
                    {
                        foreach (ChessPiece cp in kingTile.AttackedBy)
                        {
                            if (cp.Team != playerTurn)
                            {
                                endingType = Ending.Checkmate;
                            }
                        }
                    }
                }

                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;

                if (playerTurn == ChessPiece.PieceTeam.White)
                {
                    playerTurn = ChessPiece.PieceTeam.Black;
                }
                else
                {
                    playerTurn = ChessPiece.PieceTeam.White;
                }

                if (endingType == Ending.Stalemate)
                {
                    GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "Stalemate";
                }
                else
                {
                    GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = playerTurn.ToString() + " won";
                }
            }

            bool isForcedDraw = false;

            if(addedPieces.Count <= 3)
            {
                if(addedPieces.Count == 2)
                {
                    isForcedDraw = true;
                }

                foreach(ChessPiece piece in addedPieces)
                {
                    if (piece is not King)
                    {
                        if (piece is Knight || piece is Bishop || piece is BishopSpear || piece is PawnSpear || piece is QueenSpear || piece is RookSpear || piece is KnightHammer || piece is PawnHammer)
                        {
                            isForcedDraw = true;
                            break;
                        }
                    }
                }
            }

            if (isForcedDraw)
            {
                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;
                GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "Draw by insufficient pieces";

            }
        }

        if (winCondition == WinCondition.LastPieceStanding)
        {
            int numberOfWhitePieces = 0;
            int numberOfBlackPieces = 0;

            foreach(ChessPiece piece in addedPieces)
            {
                if(piece.Team == ChessPiece.PieceTeam.White)
                {
                    numberOfWhitePieces++;
                }
                else
                {
                    numberOfBlackPieces++;
                }
            }

            if(numberOfBlackPieces == 0)
            {
                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;
                GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "White won";
            }
            if (numberOfWhitePieces == 0)
            {
                GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;
                GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "Black won";
            }

        }

        bool isRepetitionEnd = false;
        if(movesHistory.Count >= 9)
        {
            int i = movesHistory.Count - 1;

            if (movesHistory[i].Piece == movesHistory[i - 4].Piece && movesHistory[i].Coords == movesHistory[i - 4].Coords)
                if (movesHistory[i].Piece == movesHistory[i - 8].Piece && movesHistory[i].Coords == movesHistory[i - 8].Coords)
                    if (movesHistory[i - 2].Piece == movesHistory[i - 6].Piece && movesHistory[i - 2].Coords == movesHistory[i - 6].Coords)
                        if (movesHistory[i - 1].Piece == movesHistory[i - 5].Piece && movesHistory[i - 1].Coords == movesHistory[i - 5].Coords)
                            if (movesHistory[i - 3].Piece == movesHistory[i - 7].Piece && movesHistory[i - 3].Coords == movesHistory[i - 7].Coords)
                                isRepetitionEnd = true;

                
        }

        if (isRepetitionEnd)
        {
            GameObject.FindGameObjectWithTag("WinnerModal").GetComponent<Canvas>().enabled = true;

            GameObject.FindGameObjectWithTag("WinnerText").GetComponent<TMPro.TextMeshProUGUI>().text = "Draw by repetition";
        }

    }
    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void CreatePiece(PieceInfo piece)
    {
        switch (piece.pieceName)
        {
            case ChessPiece.PieceName.Pawn:
                Pawn pawn = new Pawn(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(pawn);
                break;

            case ChessPiece.PieceName.Queen:
                Queen queen = new Queen(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(queen);
                break;

            case ChessPiece.PieceName.Knight:
                Knight knight = new Knight(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(knight);
                break;

            case ChessPiece.PieceName.King:
                King king = new King(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(king);
                break;

            case ChessPiece.PieceName.Bishop:
                Bishop bishop = new Bishop(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(bishop);
                break;

            case ChessPiece.PieceName.Rook:
                Rook rook = new Rook(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(rook);
                break;

            case ChessPiece.PieceName.FearlessKing:
                FearlessKing fearlessKing = new FearlessKing(piece.coords[0],piece.coords[1], piece.pieceTeam);
                addedPieces.Add(fearlessKing);
                break;

            case ChessPiece.PieceName.RookSpear:
                RookSpear rookSpear = new RookSpear(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(rookSpear);
                break;

            case ChessPiece.PieceName.BishopSpear:
                BishopSpear bishopSpear = new BishopSpear(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(bishopSpear);
                break;

            case ChessPiece.PieceName.QueenSpear:
                QueenSpear queenSpear = new QueenSpear(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(queenSpear);
                break;

            case ChessPiece.PieceName.KnightHammer:
                KnightHammer knightHammer = new KnightHammer(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(knightHammer);
                break;

            case ChessPiece.PieceName.PawnHammer:
                PawnHammer pawnHammer = new PawnHammer(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(pawnHammer);
                break;

            case ChessPiece.PieceName.PawnSpear:
                PawnSpear pawnSpear = new PawnSpear(piece.coords[0], piece.coords[1], piece.pieceTeam);
                addedPieces.Add(pawnSpear);
                break;
        }
    }
    public void ClosePauseMenu()
    {
        drawPauseMenu = false;
    }
    public void OpenOptionsMenu()
    {
        pauseMenu.enabled = false;
        optionsMenu.enabled = true;
    }
    public void CloseOptionsMenu()
    {
        optionsMenu.enabled = false;
        pauseMenu.enabled = true;

        SettingsInfo newSettings = new SettingsInfo();

        newSettings.rotateBoard = rotateBoard;
        newSettings.isFullscreen = Screen.fullScreen;
        newSettings.resolutionWidth = Screen.width;
        newSettings.resolutionHeight = Screen.height;

        DataSaver.saveData(newSettings, "gameSettings");
    }
    public void OpenGameOptionsMenu()
    {
        optionsMenu.enabled = false;
        gameOptionsMenu.enabled = true;
    }
    public void CloseGameOptionsMenu()
    {
        gameOptionsMenu.enabled = false;
        optionsMenu.enabled = true;
    }
    public void OpenVideoOptionsMenu()
    {
        optionsMenu.enabled = false;
        videoOptionsMenu.enabled = true;
    }
    public void CloseVideoOptionsMenu()
    {
        videoOptionsMenu.enabled = false;
        optionsMenu.enabled = true;
    }
    public void ToggleFullscreen()
    {
        if (isFullscreen)
        {
            isFullscreen = false;

            SettingsInfo currentSettings = DataSaver.loadData<SettingsInfo>("gameSettings");
            Screen.SetResolution(currentSettings.resolutionWidth, currentSettings.resolutionHeight, isFullscreen);
        }
        else
        {
            isFullscreen = true;

            SettingsInfo currentSettings = DataSaver.loadData<SettingsInfo>("gameSettings");
            Screen.SetResolution(currentSettings.resolutionWidth, currentSettings.resolutionHeight, isFullscreen);
        }
    }
    public void ChangeResolution()
    {
        switch (resolutionDropdown.value)
        {
            case 0:
                Screen.SetResolution(1280, 720, isFullscreen);
                break;

            case 1:
                Screen.SetResolution(1600, 900, isFullscreen);
                break;

            case 2:
                Screen.SetResolution(1920, 1080, isFullscreen);
                break;
        }
    }
    public void ToggleBoardRotation()
    {
        if (rotateBoard)
        {
            rotateBoard = false;
        }
        else
        {
            rotateBoard = true;
        }
    }
    #endregion

    #region Enums

    public enum Ending
    {
        Checkmate,
        Stalemate,
        Repetition,
        Draw
    }
    public enum MouseClickType
    {
        Board,
        Piece,
        SelectedPiece,
        Bullet,
        TemplateBoard,
        TemplatePiece,
        SelectedTemplatePiece,
        EditorBoard,
        EditorPiece,
        SelectedEditorPiece,
        DeleteTile,
        SelectedDeleteTile,
        Nothing
    }
    public enum WinCondition
    {
        Checkmate,
        LastPieceStanding
    }

    #endregion
}