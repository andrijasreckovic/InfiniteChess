using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameController;

public class MenuController : MonoBehaviour
{
    //Main menu controls

    #region Data

    private Canvas menu;
    private Canvas credits;
    private Canvas play;
    private Canvas classicGame;

    private Toggle toggleTimeClassic;
    private Canvas classicTimeCanvas;
    private TMP_InputField minutesInputClassic;
    private TMP_InputField incrementInputClassic;

    private Canvas optionsMenu;
    private Canvas gameOptionsMenu;
    private Canvas videoOptionsMenu;
    private Toggle fullscreenToggle;
    private Toggle rotateBoardToggle;
    private TMP_Dropdown resolutionDropdown;

    private Toggle toggleTimeGameModes;
    private Toggle tglCheckmate;
    private Toggle tglLastPiece;
    private TMP_InputField minutesInputGameMode;
    private TMP_InputField incrementInputGameMode;

    private Canvas gameModeCanvas;
    private Canvas gameModeOptionCanvas;
    private Canvas gameModeTimeCanvas;

    private bool rotateBoard = false;
    private bool isFullscreen = false;

    SettingsInfo loadedSettings;

    private GameMode gameMode;

    #endregion

    #region Methods

    private void Start()
    {
        menu = GameObject.Find("MenuCanvas").GetComponent<Canvas>();
        credits = GameObject.Find("CreditsCanvas").GetComponent<Canvas>();
        play = GameObject.Find("PlayCanvas").GetComponent<Canvas>();
        classicGame = GameObject.Find("ClassicGameCanvas").GetComponent<Canvas>();
        gameModeCanvas = GameObject.Find("GameModeCanvas").GetComponent<Canvas>();
        gameModeOptionCanvas = GameObject.Find("GameModeOptionsCanvas").GetComponent<Canvas>();
        gameModeTimeCanvas = GameObject.Find("GameModeTimeCanvas").GetComponent<Canvas>();

        toggleTimeGameModes = GameObject.Find("ToggleTimeGameModes").GetComponent<Toggle>();
        tglCheckmate = GameObject.Find("ToggleCheckmate").GetComponent<Toggle>();
        tglLastPiece = GameObject.Find("ToggleLastPieceStanding").GetComponent<Toggle>();
        minutesInputGameMode = GameObject.Find("MinutesInputGameMode").GetComponent<TMP_InputField>();
        incrementInputGameMode = GameObject.Find("IncrementInputGameMode").GetComponent<TMP_InputField>();

        toggleTimeClassic = GameObject.Find("ToggleTimeClassic").GetComponent<Toggle>();
        classicTimeCanvas = GameObject.Find("ClassicTimeCanvas").GetComponent<Canvas>();
        minutesInputClassic = GameObject.Find("MinutesInputClassic").GetComponent<TMP_InputField>();
        incrementInputClassic = GameObject.Find("IncrementInputClassic").GetComponent<TMP_InputField>();

        optionsMenu = GameObject.Find("OptionsCanvas").GetComponent<Canvas>();
        gameOptionsMenu = GameObject.Find("GameOptionsCanvas").GetComponent<Canvas>();
        videoOptionsMenu = GameObject.Find("VideoOptionsCanvas").GetComponent<Canvas>();
        fullscreenToggle = GameObject.Find("ToggleFullscreen").GetComponent<Toggle>();
        resolutionDropdown = GameObject.Find("DropdownResolution").GetComponent<TMP_Dropdown>();
        rotateBoardToggle = GameObject.Find("ToggleRotation").GetComponent<Toggle>();

        loadedSettings = DataSaver.loadData<SettingsInfo>("gameSettings");

        if (loadedSettings == null)
        {
            SettingsInfo createSettings = new SettingsInfo();

            DataSaver.saveData(createSettings, "gameSettings");

            loadedSettings = DataSaver.loadData<SettingsInfo>("gameSettings");
        }

        rotateBoard = loadedSettings.rotateBoard;
        rotateBoardToggle.SetIsOnWithoutNotify(rotateBoard);

        isFullscreen = loadedSettings.isFullscreen;
        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);

        resolutionDropdown.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = Screen.width + " x " + Screen.height;
    }

    private void Update()
    {
        if (toggleTimeClassic.isOn == true)
        {
            classicTimeCanvas.enabled = true;
        }
        else
        {
            classicTimeCanvas.enabled = false;
        }
    }

    public void PlayClassic()
    {
        GameInfo saveData = new GameInfo();

        if (toggleTimeClassic.isOn == true)
        {
            int minutes = 0;
            float increment = 0;

            bool isMinutesNumber = int.TryParse(minutesInputClassic.text, out minutes);
            bool isIncrementNumber = float.TryParse(incrementInputClassic.text, out increment);

            if (!isMinutesNumber || !isIncrementNumber)
            {
                return;
            }

            saveData.minutes = minutes;
            saveData.increment = increment;
        }

        saveData.addPieces = GamePresets.ClassicGamePieces();

        DataSaver.saveData(saveData, "gameState");
        SceneManager.LoadScene("Game");
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void OpenURL(string link)
    {
        Application.OpenURL(link);
    }
    public void OpenCredits()
    {
        menu.enabled = false;
        credits.enabled = true;
    }
    public void CloseCredits()
    {
        menu.enabled = true;
        credits.enabled = false;
    }
    public void OpenPlay()
    {
        menu.enabled = false;
        play.enabled = true;
    }
    public void ClosePlay()
    {
        menu.enabled = true;
        play.enabled = false;
    }
    public void OpenClassic()
    {
        play.enabled = false;
        classicGame.enabled = true;
    }
    public void CloseClassic()
    {
        classicGame.enabled = false;
        play.enabled = true;
    }
    public void PlayCustom()
    {
        SceneManager.LoadScene("Editor");
    }
    public void OpenOptionsMenu()
    {
        menu.enabled = false;
        optionsMenu.enabled = true;
    }
    public void CloseOptionsMenu()
    {
        optionsMenu.enabled = false;
        menu.enabled = true;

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
    public void OpenGameModeCanvas()
    {
        play.enabled = false;
        gameModeCanvas.enabled = true;
    }
    public void CloseGameModeCanvas()
    {
        gameModeCanvas.enabled = false;
        play.enabled = true;
    }
    public void OpenFirstModeOptions()
    {
        gameMode = GameMode.FischerChess;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void OpenSecondModeOptions()
    {
        gameMode = GameMode.WarOfHammerAndSpear;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void OpenThirdModeOptions()
    {
        gameMode = GameMode.PawnArmyVsElite;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void OpenFourthModeOptions()
    {
        gameMode = GameMode.BattleOfPeasants;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void OpenFifthModeOptions()
    {
        gameMode = GameMode.ColdWar;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void OpenSixthModeOptions()
    {
        gameMode = GameMode.ElitesOnly;

        gameModeCanvas.enabled = false;
        gameModeOptionCanvas.enabled = true;

    }
    public void CloseModeOptionsCanvas()
    {
        gameModeOptionCanvas.enabled = false;
        gameModeCanvas.enabled = true;
    }
    public void ToggleGameModeTimeCanvas()
    {
        gameModeTimeCanvas = GameObject.Find("GameModeTimeCanvas").GetComponent<Canvas>();
        toggleTimeGameModes = GameObject.Find("ToggleTimeGameModes").GetComponent<Toggle>();

        if (toggleTimeGameModes.isOn == true)
        {
            gameModeTimeCanvas.enabled = true;
        }
        else
        {
            gameModeTimeCanvas.enabled = false;
        }
    }
    public void ToggleClassicTimeCanvas()
    {
        toggleTimeClassic = GameObject.Find("ToggleTimeClassic").GetComponent<Toggle>();
        classicTimeCanvas = GameObject.Find("ClassicTimeCanvas").GetComponent<Canvas>();

        if (toggleTimeClassic.isOn == true)
        {
            classicTimeCanvas.enabled = true;
        }
        else
        {
            classicTimeCanvas.enabled = false;
        }
    }
    public void ToggleWinCheckmate()
    {
        Toggle tglCheckmate = GameObject.Find("ToggleCheckmate").GetComponent<Toggle>();
        Toggle tglLastPiece = GameObject.Find("ToggleLastPieceStanding").GetComponent<Toggle>();

        if (tglCheckmate.isOn == true && tglLastPiece.isOn == true)
        {
            tglLastPiece.isOn = false;
        }
    }
    public void ToggleWinLastPiece()
    {
        Toggle tglCheckmate = GameObject.Find("ToggleCheckmate").GetComponent<Toggle>();
        Toggle tglLastPiece = GameObject.Find("ToggleLastPieceStanding").GetComponent<Toggle>();

        if (tglCheckmate.isOn == true && tglLastPiece.isOn == true)
        {
            tglCheckmate.isOn = false;
        }
    }
    public void PlayGameMode()
    {
        if (tglCheckmate.isOn == false && tglLastPiece.isOn == false)
        {
            return;
        }

        GameInfo saveData = new GameInfo();

        if (tglCheckmate.isOn == true)
        {
            saveData.winCondition = WinCondition.Checkmate;
        }
        else
        {
            saveData.winCondition = WinCondition.LastPieceStanding;
        }

        if (toggleTimeGameModes.isOn == true)
        {
            int minutes = 0;
            float increment = 0;

            bool isMinutesNumber = int.TryParse(minutesInputGameMode.text, out minutes);
            bool isIncrementNumber = float.TryParse(incrementInputGameMode.text, out increment);

            if (!isMinutesNumber || !isIncrementNumber)
            {
                return;
            }

            saveData.minutes = minutes;
            saveData.increment = increment;
        }

        int boardWidth = 8;
        int boardHeight = 8;

        if (gameMode == GameMode.PawnArmyVsElite)
        {
            boardWidth = 8;
            boardHeight = 10;
        }
        else if (gameMode == GameMode.BattleOfPeasants)
        {
            boardWidth = 12;
            boardHeight = 12;
        }

        saveData.boardWidth = boardWidth;
        saveData.boardHeight = boardHeight;

        List<PieceInfo> addPieces = null;

        Debug.Log("ok");

        switch (gameMode)
        {
            case GameMode.FischerChess:
                addPieces = GamePresets.FischerGameModePieces();
                break;

            case GameMode.WarOfHammerAndSpear:
                addPieces = GamePresets.HammerSpearGameModePieces();
                break;

            case GameMode.PawnArmyVsElite:
                addPieces = GamePresets.PawnArmyGameModePieces();
                break;

            case GameMode.BattleOfPeasants:
                addPieces = GamePresets.PawnOnlyGameModePieces();
                break;

            case GameMode.ColdWar:
                addPieces = GamePresets.ColdWarGameModePieces();
                break;

            case GameMode.ElitesOnly:
                addPieces = GamePresets.ElitesOnlyGameModePieces();
                break;
        }

        if (addPieces == null)
        {
            return;
        }

        if (tglLastPiece.isOn == true)
        {
            foreach (PieceInfo piece in addPieces)
            {
                if (piece.pieceName == ChessPiece.PieceName.King)
                {
                    piece.pieceName = ChessPiece.PieceName.FearlessKing;
                }
            }
        }

        saveData.addPieces = addPieces;

        DataSaver.saveData(saveData, "gameState");
        SceneManager.LoadScene("Game");
    }

    #endregion

    #region Enums

    enum GameMode
    {
        FischerChess,
        WarOfHammerAndSpear,
        PawnArmyVsElite,
        BattleOfPeasants,
        ColdWar,
        ElitesOnly
    }

    #endregion
}