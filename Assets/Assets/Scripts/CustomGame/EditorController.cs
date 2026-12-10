using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameController;

public class EditorController : MonoBehaviour
{
    #region Data

    public GameObject boardTile;
    public GameObject selectBoardTile;
    public GameObject itemHover;
    public GameObject selectChessPiece;
    public GameObject chessPiece;
    public GameObject window;
    public GameObject deselectButton;
    public GameObject changeTeamButton;
    public GameObject deleteBoard;

    private List<ChessPiece> addedPieces;

    public int boardWidth = 8;
    public int boardHeight = 8;

    private GameObject[,] grid;
    private List<GameObject> piecesObj;
    private GameObject hover;
    private GameObject modal;
    private GameObject deleteTile;

    private float screenHeightInUnits;
    private float screenWidthInUnits;

    private GameObject[,] miniGrid;
    private GameObject[] selectablePiecesObj;
    private ChessPiece[] selectablePiecesArray;

    private Toggle toggleTime;
    private Toggle toggleCheckmate;
    private Toggle toggleLastPiece;
    private TMP_InputField inputMinutes;
    private TMP_InputField inputIncrement;
    private Canvas timeCanvas;

    private bool drawPauseMenu = false;
    private bool rotateBoard = true;
    private bool isFullscreen = false;
    private Canvas pauseMenu;
    private Canvas optionsMenu;
    private Canvas gameOptionsMenu;
    private Canvas videoOptionsMenu;
    private Toggle fullscreenToggle;
    private TMP_Dropdown resolutionDropdown;
    private Canvas gameSettingsCanvas;
    private Toggle rotateBoardToggle;

    SettingsInfo loadedSettings;

    #endregion
    // Start is called before the first frame update
    void Start()
    {
        pauseMenu = GameObject.Find("PauseCanvas").GetComponent<Canvas>();
        optionsMenu = GameObject.Find("OptionsCanvas").GetComponent<Canvas>();
        gameOptionsMenu = GameObject.Find("GamePauseOptionsCanvas").GetComponent<Canvas>();
        videoOptionsMenu = GameObject.Find("VideoOptionsCanvas").GetComponent<Canvas>();
        fullscreenToggle = GameObject.Find("ToggleFullscreen").GetComponent<Toggle>();
        resolutionDropdown = GameObject.Find("DropdownResolution").GetComponent<TMP_Dropdown>();
        gameSettingsCanvas = GameObject.Find("GameOptionsCanvas").GetComponent<Canvas>();

        //Taking visible screen resolution
        screenHeightInUnits = Camera.main.orthographicSize * 2;
        screenWidthInUnits = screenHeightInUnits * Screen.width / Screen.height;

        //Setting up list

        piecesObj = new List<GameObject>();
        addedPieces = new List<ChessPiece>();

        GenerateBoard();
        GenerateSelectablePieces();

        //Setting up options window
        toggleTime = GameObject.Find("TimeToggle").GetComponent<Toggle>();
        toggleCheckmate = GameObject.Find("CheckmateToggle").GetComponent<Toggle>();
        toggleLastPiece = GameObject.Find("LastPieceToggle").GetComponent<Toggle>();
        inputMinutes = GameObject.Find("InputMinutes").GetComponent<TMP_InputField>();
        inputIncrement = GameObject.Find("InputIncrement").GetComponent<TMP_InputField>();
        timeCanvas = GameObject.Find("TimeCanvas").GetComponent<Canvas>();
        rotateBoardToggle = GameObject.Find("ToggleRotation").GetComponent<Toggle>();


        loadedSettings = DataSaver.loadData<SettingsInfo>("gameSettings");

        rotateBoard = loadedSettings.rotateBoard;
        rotateBoardToggle.SetIsOnWithoutNotify(rotateBoard);

        isFullscreen = loadedSettings.isFullscreen;
        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);

        resolutionDropdown.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = Screen.width + " x " + Screen.height;
    }

    // Update is called once per frame
    void Update()
    {
        //Detect mouse click on board
        if (Input.GetMouseButtonDown(0) && drawPauseMenu == false)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform != null)
                {
                    MouseClickType click = ClickType(hit);

                    switch (click)
                    {

                        case MouseClickType.TemplatePiece:
                            SelectPiece(hit);
                            break;

                        case MouseClickType.DeleteTile:
                            SelectDeleteTile();
                            break;

                        case MouseClickType.SelectedDeleteTile:
                            Deselect();
                            break;
                        
                        case MouseClickType.SelectedTemplatePiece:
                            Deselect();
                            break;

                        case MouseClickType.EditorBoard:
                            PlacePieceOnEditor(hit);
                            break;

                        case MouseClickType.EditorPiece:
                            PlacePieceOnEditor(hit);
                            break;
                    }
                }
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
        if (drawPauseMenu)
        {
            if (optionsMenu.enabled == false && gameOptionsMenu.enabled == false && videoOptionsMenu.enabled == false)
            {
                pauseMenu.enabled = true;
                gameSettingsCanvas.enabled = false;
                Deselect();
            }
        }
        else
        {
            pauseMenu.enabled = false;
            gameSettingsCanvas.enabled = true;
        }
    }

    public void GenerateSelectablePieces()
    {
        //Setting modal size
        float usableHeight = (screenHeightInUnits / 2) - 0.5f;
        float usableWidth = (screenWidthInUnits / 2) - 1f;

        float modalMultiplierHeight = usableHeight / 0.64f;
        float modalMultiplierWidth = usableWidth / 0.96f;

        window.transform.localScale = new Vector3(modalMultiplierWidth, modalMultiplierHeight, 1);

        modal = Instantiate(window);

        float modalStartingPosY = (-usableHeight) + ((modalMultiplierHeight * 0.64f) / 2);
        float modalStartingPosX = (usableWidth / 2) + 0.5f;

        modal.transform.position = new Vector3(modalStartingPosX, modalStartingPosY, 0);

        //Generate modal board

        //Mini grid 
        float modalWidth = usableWidth;
        float modalHeight = usableHeight;

        //Generate board
        miniGrid = new GameObject[4, 3];

        //Setting borders for usable resolution
        float usableHeightModal = modalHeight - 0.5f;
        float usableWidthModal = modalWidth - 0.5f;

        //Calculating and setting single tile size
        float unitsPerTile = (usableHeight / 4);
        float tileMultiplier = unitsPerTile / 0.16f;

        //Setting piece size

        selectChessPiece.transform.localScale = new Vector3(unitsPerTile / 0.32f, unitsPerTile / 0.32f, 1);

        selectBoardTile.transform.localScale = new Vector3(tileMultiplier, tileMultiplier, 1);

        //Setting colider size
        selectBoardTile.GetComponent<BoxCollider>().size = new Vector2(unitsPerTile / tileMultiplier, unitsPerTile / tileMultiplier);

        //Setting item hover size
        itemHover.transform.localScale = new Vector3(tileMultiplier / 2, tileMultiplier / 2, 1);

        //Setting starting position for board generation
        float startingHeight = modalStartingPosY - (modalHeight / 2) + unitsPerTile;
        float startingWidth = modalStartingPosX - (modalWidth / 2) + unitsPerTile;

        float tempHeight = startingHeight;
        float tempWidth = startingWidth;

        //Boolean used to switch tile colors
        bool switchTileColor = true;

        //Generating tiles
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {

                if (switchTileColor)
                {
                    miniGrid[i, j] = Instantiate(selectBoardTile);
                    miniGrid[i, j].GetComponent<SpriteRenderer>().sprite = grid[i, j].GetComponent<BoardTile>().tile_sprite_dark;
                    miniGrid[i, j].transform.position = new Vector3(tempWidth, tempHeight, -1f);

                    switchTileColor = !switchTileColor;
                }
                else
                {
                    miniGrid[i, j] = Instantiate(selectBoardTile) as GameObject;
                    miniGrid[i, j].GetComponent<SpriteRenderer>().sprite = grid[i, j].GetComponent<BoardTile>().tile_sprite_light;
                    miniGrid[i, j].transform.position = new Vector3(tempWidth, tempHeight, -1f);

                    switchTileColor = !switchTileColor;
                }
                tempHeight += unitsPerTile;
                miniGrid[i, j].GetComponent<BoardTile>().Coords.PosX = i;
                miniGrid[i, j].GetComponent<BoardTile>().Coords.PosY = j;
            }
            tempWidth += unitsPerTile;
            tempHeight = startingHeight;

        }

        //Create button

        GameObject btnDeselect = Instantiate(deselectButton);
        btnDeselect.transform.SetParent(GameObject.Find("SelectPiecesCanvas").transform, false);
        btnDeselect.GetComponent<RectTransform>().sizeDelta = new Vector2(modalWidth * 20, modalHeight * 10);
        btnDeselect.transform.position = new Vector3(modalStartingPosX + 2.5f, modalStartingPosY + 1.2f, 0);
        btnDeselect.GetComponent<Button>().onClick.AddListener(Deselect);

        GameObject btnChangeTeam = Instantiate(changeTeamButton);
        btnChangeTeam.transform.SetParent(GameObject.Find("SelectPiecesCanvas").transform, false);
        btnChangeTeam.GetComponent<RectTransform>().sizeDelta = new Vector2(modalWidth * 20, modalHeight * 10);
        btnChangeTeam.transform.position = new Vector3(modalStartingPosX + 2.5f, modalStartingPosY + 0.25f, 0);
        btnChangeTeam.GetComponent<Button>().onClick.AddListener(ChangeTemplatePieceTeam);

        deleteTile = Instantiate(deleteBoard);
        deleteTile.transform.localScale = new Vector3(tileMultiplier, tileMultiplier, 1);
        deleteTile.transform.position = new Vector3(modalStartingPosX + 2.5f, modalStartingPosY - 1, -2);

        Rook r = new Rook(0, 0, ChessPiece.PieceTeam.White);
        Knight k = new Knight(0, 0, ChessPiece.PieceTeam.White);
        Bishop b = new Bishop(0, 0, ChessPiece.PieceTeam.White);
        Queen q = new Queen(0, 0, ChessPiece.PieceTeam.White);
        King king = new King(0, 0, ChessPiece.PieceTeam.White);
        Pawn p = new Pawn(0, 0, ChessPiece.PieceTeam.White);

        RookSpear rsp = new RookSpear(0, 0, ChessPiece.PieceTeam.White);
        BishopSpear bsp = new BishopSpear(0, 0, ChessPiece.PieceTeam.White);
        QueenSpear qsp = new QueenSpear(0, 0, ChessPiece.PieceTeam.White);
        KnightHammer khm = new KnightHammer(0, 0, ChessPiece.PieceTeam.White);
        PawnHammer phm = new PawnHammer(0, 0, ChessPiece.PieceTeam.White);
        PawnSpear psp = new PawnSpear(0, 0, ChessPiece.PieceTeam.White);

        selectablePiecesArray = new ChessPiece[12];

        selectablePiecesArray[0] = r;
        selectablePiecesArray[1] = k;
        selectablePiecesArray[2] = b;
        selectablePiecesArray[3] = q;
        selectablePiecesArray[4] = king;
        selectablePiecesArray[5] = p;
        selectablePiecesArray[6] = rsp;
        selectablePiecesArray[7] = bsp;
        selectablePiecesArray[8] = qsp;
        selectablePiecesArray[9] = khm;
        selectablePiecesArray[10] = phm;
        selectablePiecesArray[11] = psp;

        selectablePiecesObj = new GameObject[12];

        int br = 0;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (br >= selectablePiecesArray.Length)
                {
                    break;
                }

                selectablePiecesObj[br] = Instantiate(selectChessPiece);
                selectablePiecesObj[br].GetComponent<SpriteRenderer>().sprite = selectablePiecesArray[br].PieceSprite;
                selectablePiecesObj[br].transform.position = miniGrid[i,j].transform.position + new Vector3(0, 0, -1);

                selectablePiecesArray[br].Coords.PosX = i;
                selectablePiecesArray[br].Coords.PosY = j;

                miniGrid[i, j].GetComponent<BoardTile>().ContainsPiece = selectablePiecesArray[br];

                br++;
            }
        }

    }
    public void GenerateBoard()
    {
        //Generate board
        grid = new GameObject[boardWidth, boardHeight];

        //Setting borders for usable resolution
        float usableHeight = screenHeightInUnits - 1;
        float usableWidth = (screenWidthInUnits / 2) - 0.5f;

        //Calculating and setting single tile size
        float unitsPerTile = (usableHeight / boardHeight);
        float tileMultiplier = unitsPerTile / 0.16f;

        //Debug.Log("Sirina: " + usableWidth);
        //Debug.Log("Ikorisceno: " + unitsPerTile * boardWidth);

        if (unitsPerTile * boardWidth > usableWidth)
        {
            unitsPerTile = (usableWidth / boardWidth);
            tileMultiplier = unitsPerTile / 0.16f;
        }

        boardTile.transform.localScale = new Vector3(tileMultiplier, tileMultiplier, 1);

        //Setting colider size
        boardTile.GetComponent<BoxCollider>().size = new Vector2(unitsPerTile / tileMultiplier, unitsPerTile / tileMultiplier);

        //Setting piece size

        chessPiece.transform.localScale = new Vector3(unitsPerTile / 0.32f, unitsPerTile / 0.32f, 1);

        //Setting starting position for board generation
        float startingHeight = (-screenHeightInUnits / 2) + ((screenHeightInUnits - (unitsPerTile * boardHeight)) / 2) + (unitsPerTile / 2);
        float startingWidth = (-screenWidthInUnits / 2) + 0.5f + unitsPerTile / 2;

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

                    switchTileColor = !switchTileColor;
                }
                else
                {
                    grid[i, j] = Instantiate(boardTile) as GameObject;
                    grid[i, j].GetComponent<SpriteRenderer>().sprite = grid[i, j].GetComponent<BoardTile>().tile_sprite_light;
                    grid[i, j].transform.position = new Vector3(tempWidth, tempHeight, -1f);

                    switchTileColor = !switchTileColor;
                }
                tempHeight += unitsPerTile;
                grid[i, j].GetComponent<BoardTile>().Coords.PosX = i;
                grid[i, j].GetComponent<BoardTile>().Coords.PosY = j;
            }
            tempWidth += unitsPerTile;
            tempHeight = startingHeight;

            if (boardHeight % 2 == 0)
            {
                switchTileColor = !switchTileColor;
            }

        }
    }
    public MouseClickType ClickType(RaycastHit hit)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (miniGrid[i, j].transform.position == hit.transform.position)
                {
                    for (int k = 0; k < selectablePiecesObj.Length ; k++)
                    {
                        if ((Vector2)selectablePiecesObj[k].transform.position == (Vector2)hit.transform.position)
                        {
                            if (selectablePiecesArray[k].Clicked)
                            {
                                return MouseClickType.SelectedTemplatePiece;
                            }

                            return MouseClickType.TemplatePiece;
                        }
                    }
                    return MouseClickType.TemplateBoard;
                }
            }
        }

        for (int i = 0; i < boardWidth; i++)
        {
            for (int j = 0; j < boardHeight; j++)
            {
                if (grid[i, j].transform.position == hit.transform.position)
                {
                    if(piecesObj.Count > 0)
                    {
                        for (int k = 0; k < piecesObj.Count; k++)
                        {
                            if ((Vector2)piecesObj[k].transform.position == (Vector2)hit.transform.position)
                            {
                                if (addedPieces[k].Clicked)
                                {
                                    return MouseClickType.SelectedEditorPiece;
                                }

                                return MouseClickType.EditorPiece;
                            }
                        }
                    }

                    return MouseClickType.EditorBoard;
                }
            }
        }

        if(deleteTile.transform.position == hit.transform.position)
        {
            if(hover != null)
            {
                if((Vector2)hover.transform.position == (Vector2)deleteTile.transform.position)
                {
                    return MouseClickType.SelectedDeleteTile;
                }
            }
            return MouseClickType.DeleteTile;
        }

        return MouseClickType.Nothing;

    }
    public void SelectPiece(RaycastHit hit)
    {
        //Select piece on clicked board tile
        ChessPiece selectedPiece = null;
        for (int i = 0; i < selectablePiecesObj.Length; i++)
        {
            if ((Vector2)hit.transform.position == (Vector2)selectablePiecesObj[i].transform.position)
            {
                selectedPiece = selectablePiecesArray[i];
                break;
            }
        }

        foreach (ChessPiece pc in selectablePiecesArray)
        {
            pc.Clicked = false;

            if (pc.Coords == selectedPiece.Coords)
            {
                pc.Clicked = true;
            }
        }

        //Set item hover on clicked piece
        foreach (GameObject tile in miniGrid)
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
    }
    public void SelectDeleteTile()
    {
        if (hover == null)
        {
            hover = Instantiate(itemHover);
        }

        hover.transform.position = deleteTile.transform.position + new Vector3(0, 0, -1);

        foreach (ChessPiece piece in selectablePiecesArray)
        {
            if (piece.Clicked == true)
            {
                piece.Clicked = false;
                break;
            }
        }
    }
    public void Deselect()
    {
        if(hover != null)
        {
            Destroy(hover);
        }

        hover = null;

        foreach(ChessPiece piece in selectablePiecesArray)
        {
            if (piece.Clicked == true)
            {
                piece.Clicked = false;
                break;
            }
        }
    }
    public void PlacePieceOnEditor(RaycastHit hit)
    {
        if(hover == null)
        {
            return;
        }

        GameObject selectedTileObj = null;

        foreach(GameObject tile in grid)
        {
            if(tile.transform.position == hit.transform.position)
            {
                selectedTileObj = tile;
                break;
            }
        }
        if(selectedTileObj == null)
        {
            Debug.Log("greska");
            return;
        }

        BoardTile selectedTile = selectedTileObj.GetComponent<BoardTile>();

        ChessPiece selectedPiece = null;
        
        foreach(ChessPiece piece in selectablePiecesArray)
        {
            if(piece.Clicked == true)
            {
                switch (piece.Name)
                {
                    case ChessPiece.PieceName.Pawn:
                        selectedPiece = new Pawn(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.Queen:
                        selectedPiece = new Queen(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.Knight:
                        selectedPiece = new Knight(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.King:
                        selectedPiece = new King(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.Bishop:
                        selectedPiece = new Bishop(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.Rook:
                        selectedPiece = new Rook(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.RookSpear:
                        selectedPiece = new RookSpear(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.BishopSpear:
                        selectedPiece = new BishopSpear(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.QueenSpear:
                        selectedPiece = new QueenSpear(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.KnightHammer:
                        selectedPiece = new KnightHammer(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.PawnHammer:
                        selectedPiece = new PawnHammer(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;

                    case ChessPiece.PieceName.PawnSpear:
                        selectedPiece = new PawnSpear(selectedTile.Coords.PosX, selectedTile.Coords.PosY, piece.Team);
                        break;
                }
            }
        }

        BoardTile selectedDeleteTile = null;
        if (selectedPiece == null)
        {
            if((Vector2)hover.transform.position != (Vector2)deleteTile.transform.position)
            {
                Debug.Log("ne");
                return;
            }

            selectedDeleteTile = deleteTile.GetComponent<BoardTile>();

            if (selectedDeleteTile == null)
            {
                return;
            }
        }

        if (selectedPiece != null)
        {
            if (selectedPiece is King)
            {
                foreach (ChessPiece piece in addedPieces)
                {
                    if (piece is King && piece.Team == selectedPiece.Team)
                    {
                        return;
                    }
                }
            }

            if (selectedTile.ContainsPiece == null)
            {
                selectedTile.ContainsPiece = selectedPiece;
                addedPieces.Add(selectedPiece);

                piecesObj.Add(Instantiate(chessPiece));

                piecesObj.Last().GetComponent<SpriteRenderer>().sprite = selectedPiece.PieceSprite;

                piecesObj.Last().transform.position = selectedTileObj.transform.position;
                piecesObj.Last().transform.position = new Vector3(piecesObj.Last().transform.position.x, piecesObj.Last().transform.position.y, -2);
            }
            else
            {
                if (selectedPiece.Name == selectedTile.ContainsPiece.Name)
                {
                    for (int i = 0; i < addedPieces.Count; i++)
                    {
                        if (addedPieces[i] == selectedTile.ContainsPiece)
                        {
                            if(addedPieces[i].Team != selectedPiece.Team)
                            {
                                addedPieces[i].Team = selectedPiece.Team;
                                addedPieces[i].PieceSprite = Resources.Load<Sprite>("Pieces/" + addedPieces[i].Name + "/" + addedPieces[i].Team);
                                piecesObj[i].GetComponent<SpriteRenderer>().sprite = addedPieces[i].PieceSprite;
                                break;
                            }
                        }
                    }
                }
            }
        }

        if(selectedDeleteTile != null)
        {
            for(int i = 0; i < addedPieces.Count; i++)
            {
                if (addedPieces[i] == selectedTile.ContainsPiece)
                {
                    addedPieces.Remove(addedPieces[i]);
                    Destroy(piecesObj[i]);
                    piecesObj.Remove(piecesObj[i]);

                    selectedTile.ContainsPiece = null;
                }
            }
        }

    }
    public void ChangeTemplatePieceTeam()
    {
        if (!drawPauseMenu)
        {
            for (int i = 0; i < selectablePiecesArray.Length; i++)
            {
                if (selectablePiecesArray[i].Team == ChessPiece.PieceTeam.White)
                {
                    selectablePiecesArray[i].Team = ChessPiece.PieceTeam.Black;
                    selectablePiecesArray[i].PieceSprite = Resources.Load<Sprite>("Pieces/" + selectablePiecesArray[i].Name + "/" + selectablePiecesArray[i].Team);
                    selectablePiecesObj[i].GetComponent<SpriteRenderer>().sprite = selectablePiecesArray[i].PieceSprite;
                }
                else
                {
                    selectablePiecesArray[i].Team = ChessPiece.PieceTeam.White;
                    selectablePiecesArray[i].PieceSprite = Resources.Load<Sprite>("Pieces/" + selectablePiecesArray[i].Name + "/" + selectablePiecesArray[i].Team);
                    selectablePiecesObj[i].GetComponent<SpriteRenderer>().sprite = selectablePiecesArray[i].PieceSprite;
                }
            }
        }
    }
    public void ChangeBoardDimensions()
    {
        string inputWidth = GameObject.Find("InputWidth").GetComponent<TMP_InputField>().text;
        string inputHeight = GameObject.Find("InputHeight").GetComponent<TMP_InputField>().text;

        int newWidth = 0;
        int newHeight = 0;

        bool isWidthNumber = int.TryParse(inputWidth, out newWidth);
        bool isHeightNumber = int.TryParse(inputHeight, out newHeight);

        if(!isWidthNumber || !isHeightNumber || newWidth < 2 || newWidth > 100 || newHeight < 2 || newHeight > 100)
        {
            return;
        }

        if(addedPieces.Count != 0)
        {
            return;
        }

        for(int i = 0;  i < boardWidth; i++)
        {
            for(int j = 0; j < boardHeight; j++)
            {
                Destroy(grid[i, j]);
            }
        }

        boardWidth = newWidth;
        boardHeight = newHeight;

        GenerateBoard();
    }
    public void ToggleTimeCanvas()
    {
        toggleTime = GameObject.Find("TimeToggle").GetComponent<Toggle>();
        timeCanvas = GameObject.Find("TimeCanvas").GetComponent<Canvas>();

        if (toggleTime.isOn == true)
        {
            timeCanvas.enabled = true;
        }
        else
        {
            timeCanvas.enabled = false;
        }
    }
    public void ToggleWinCheckmate()
    {
        Toggle tglCheckmate = GameObject.Find("CheckmateToggle").GetComponent<Toggle>();
        Toggle tglLastPiece = GameObject.Find("LastPieceToggle").GetComponent<Toggle>();

        if(tglCheckmate.isOn == true && tglLastPiece.isOn == true)
        {
            tglLastPiece.isOn = false;
        }
    }    
    public void ToggleWinLastPiece()
    {
        Toggle tglCheckmate = GameObject.Find("CheckmateToggle").GetComponent<Toggle>();
        Toggle tglLastPiece = GameObject.Find("LastPieceToggle").GetComponent<Toggle>();

        if (tglCheckmate.isOn == true && tglLastPiece.isOn == true)
        {
            tglCheckmate.isOn = false;
        }
    }
    public void PlayCustomGame()
    {
        if(toggleCheckmate.isOn == false && toggleLastPiece.isOn == false)
        {
            return;
        }

        int numOfKings = 0;
        for(int i = 0; i< addedPieces.Count; i++)
        {
            if(addedPieces[i] is King)
            {
                numOfKings++;

                if(toggleLastPiece.isOn == true)
                {
                    FearlessKing king = new FearlessKing(addedPieces[i].Coords.PosX, addedPieces[i].Coords.PosY, addedPieces[i].Team);

                    foreach(GameObject tile in grid)
                    {
                        if(tile.GetComponent<BoardTile>().ContainsPiece == addedPieces[i])
                        {
                            tile.GetComponent<BoardTile>().ContainsPiece = king;
                            break;
                        }
                    }

                    addedPieces[i] = king;
                }
            }
        }

        if(numOfKings != 2)
        {
            return;
        }

        GameInfo saveData = new GameInfo();

        if(toggleCheckmate.isOn == true)
        {
            saveData.winCondition = WinCondition.Checkmate;
        }
        else
        {
            saveData.winCondition= WinCondition.LastPieceStanding;
        }

        saveData.boardWidth = boardWidth;
        saveData.boardHeight = boardHeight;

        if(toggleTime.isOn == true)
        {
            int minutes = 0;
            float increment = 0;

            bool isMinutesNumber = int.TryParse(inputMinutes.text, out minutes);
            bool isIncrementNumber = float.TryParse(inputIncrement.text, out increment);

            if (!isMinutesNumber || !isIncrementNumber || minutes < 1 || increment < 1)
            {
                return;
            }

            saveData.minutes = minutes;
            saveData.increment = increment;
        }

        List<PieceInfo> addPieces = new List<PieceInfo>();

        foreach (ChessPiece piece in addedPieces)
        {
            addPieces.Add(new PieceInfo(piece.Name, piece.Team, new int[2] { piece.Coords.PosX, piece.Coords.PosY }));
        }

        saveData.addPieces = addPieces;

        DataSaver.saveData(saveData, "gameState");
        SceneManager.LoadScene("Game");
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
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
}