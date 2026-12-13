using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ChooseCharacterScript : MonoBehaviour
{
    public GameObject[] characters;
    int characterIndex;

    public GameObject inputField;
    string characterName;
    public GameObject playerDropdownCount;
    public int playerCount = 3;
    public SceneChangerScript sceneChangerScript;
   public TMPro.TMP_Dropdown gameDropdown;        // 0 = Circus, 1 = Chess
    public TMPro.TMP_Dropdown difficultyDropdown;  // Easy / Normal / Hard (only Chess vs Bot)
    public TMPro.TMP_Text playerLabel;             // optional: the text next to the player dropdown

    List<string> circusOptions = new List<string>();   // "1".."7", read from the dropdown at the start
    int savedCircusValue;
    int savedChessValue;
    int currentGame = 0;
    public TMPro.TMP_Dropdown colorDropdown;   // 0 = White, 1 = Random, 2 = Black (only Chess vs Bot)

    TMPro.TMP_Dropdown CountDropdown => playerDropdownCount.GetComponent<TMPro.TMP_Dropdown>();


    void Awake()
    {
        characterIndex = 0;
        foreach(GameObject character in characters)
        {
            character.SetActive(false);
        }

        characters[characterIndex].SetActive(true);
    }
    
    void Start()
    {
        // remember the Circus options exactly as you made them in the Inspector
        foreach (TMPro.TMP_Dropdown.OptionData o in CountDropdown.options)
            circusOptions.Add(o.text);

        CountDropdown.onValueChanged.AddListener(_ => UpdateDifficultyVisibility());

        if (gameDropdown != null)
        {
            gameDropdown.onValueChanged.AddListener(OnGameChanged);
            OnGameChanged(gameDropdown.value);
        }
    }

    public void NextCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex++;
        if(characterIndex == characters.Length) 
        {
            characterIndex = 0;
        }

        characters[characterIndex].SetActive(true);
    }

    public void PreviousCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex--;
        if (characterIndex == -1)
        {
            characterIndex = characters.Length - 1;
        }

        characters[characterIndex].SetActive(true);
    }

    public void Play()
    {
        characterName = inputField.GetComponent<TMPro.TMP_InputField>().text;
        int choice = CountDropdown.value;
        bool chess = gameDropdown != null && gameDropdown.value == 1;

        if (chess)
        {
            PlayerPrefs.SetInt("ChessColor", colorDropdown != null ? colorDropdown.value : 0);
            PlayerPrefs.SetInt("ChessMode", choice);   // 0 = vs Bot, 1 = 2 Players
            PlayerPrefs.SetInt("ChessDifficulty", difficultyDropdown != null ? difficultyDropdown.value : 1);
            playerCount = choice == 0 ? 1 : 2;
        }
        else
        {
            playerCount = choice + 1;   // Circus: "1" is at position 0
        }
        print(playerCount);
        if (characterName.Length > 2)
        {
            PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
            PlayerPrefs.SetString("PlayerName", characterName);
            PlayerPrefs.SetInt("PlayerCount", playerCount);
            PlayerPrefs.SetInt("SelectedGame", chess ? 1 : 0);

            string action = chess ? "chess" : "play";
            StartCoroutine(sceneChangerScript.Delay(action, characterIndex, characterName, playerCount));
        }
        else
            inputField.GetComponent<TMPro.TMP_InputField>().Select();
    }

    void OnGameChanged(int game)
    {
        TMPro.TMP_Dropdown dd = CountDropdown;

        // remember the choice of the game we're leaving
        if (currentGame == 0) savedCircusValue = dd.value;
        else savedChessValue = dd.value;

        dd.ClearOptions();

        if (game == 1)   // Chess
        {
            dd.AddOptions(new List<string> { "Player vs Bot", "2 Players" });
            dd.SetValueWithoutNotify(savedChessValue);
            if (playerLabel != null) playerLabel.text = "Mode";
        }
        else             // Circus
        {
            dd.AddOptions(circusOptions);
            dd.SetValueWithoutNotify(savedCircusValue);
            if (playerLabel != null) playerLabel.text = "Players";
        }

        dd.RefreshShownValue();   // update the text shown on the closed dropdown
        currentGame = game;
        UpdateDifficultyVisibility();
    }

    // color and difficulty only make sense in Chess vs Bot
    void UpdateDifficultyVisibility()
    {
        bool show = currentGame == 1 && CountDropdown.value == 0;

        if (colorDropdown != null) colorDropdown.gameObject.SetActive(show);
        if (difficultyDropdown != null) difficultyDropdown.gameObject.SetActive(show);
    }
}
