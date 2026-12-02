using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class PlayerScript : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    public GameManager gameManager;
    int characterIndex;
    public GameObject spawnPoint;
    int[] otherPlayers;
    int otherPlayersIndex;
    private const string playerNamesTxt = "playernames";

    void Start()
    {
        List<PlayerPiece> spawned = new List<PlayerPiece>();
        characterIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        GameObject mainCharacter =
            Instantiate(playerPrefabs[characterIndex], spawnPoint.transform.position,
            Quaternion.identity);

        mainCharacter.GetComponent<NameScript>().SetPlayerName(
            PlayerPrefs.GetString("PlayerName", "PlayerName"));

        PlayerPiece mainPiece = mainCharacter.GetComponent<PlayerPiece>();
        mainPiece.isBot = false;
        mainPiece.displayName = PlayerPrefs.GetString("PlayerName", "PlayerName");
        spawned.Add(mainPiece);

        otherPlayers = new int[PlayerPrefs.GetInt("PlayerCount")];
        string[] nameArray = ReadLinesFromFile(playerNamesTxt);
        
        for(int i=0; i<otherPlayers.Length-1; i++)
        {
            spawnPoint.transform.position += new Vector3(0.2f, 0, 0.08f);
            otherPlayersIndex = Random.Range(0, playerPrefabs.Length);
            GameObject character = Instantiate(
                playerPrefabs[otherPlayersIndex],
                spawnPoint.transform.position,
                Quaternion.identity);

            string botName = nameArray.Length > 0 ? nameArray[Random.Range(0, nameArray.Length)] : "Bot " + (i + 1);

            character.GetComponent<NameScript>().SetPlayerName(botName);

            PlayerPiece botPiece = character.GetComponent<PlayerPiece>();
            botPiece.isBot = true;
            botPiece.displayName = botName;
            spawned.Add(botPiece);
        }
        gameManager.StartGame(spawned);
    }

    string[] ReadLinesFromFile(string playerNamesTxt)
    {
        TextAsset textAsset = Resources.Load<TextAsset>(playerNamesTxt);

        if (textAsset != null)
        {
            return textAsset.text.Split(new[] { '\r', '\n'},
                System.StringSplitOptions.RemoveEmptyEntries);
        }
        else
        {
            Debug.Log("Failed to load player names from " + playerNamesTxt);
            return new string[0];
        }
    }
}
