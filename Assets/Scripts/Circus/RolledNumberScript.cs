using TMPro;
using UnityEngine;

public class RolledNumberScript : MonoBehaviour
{
    DiceRollScript diceRollScript;
    [SerializeField]
    TMP_Text rolledNumberText;
    PlayerPiece player;
    bool alreadyMoved = false;

    void Awake()
    {
        diceRollScript = FindFirstObjectByType<DiceRollScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(diceRollScript != null && rolledNumberText != null) 
        { 
            if (diceRollScript.isLanded)
            {
                rolledNumberText.text = diceRollScript.diceFaceNumb;

                if (!alreadyMoved)
                {
                    alreadyMoved = true;

                    if (player == null)
                        player = FindFirstObjectByType<PlayerPiece>();

                    if (int.TryParse(diceRollScript.diceFaceNumb, out int steps))
                        player.Walk(steps);
                    else
                        Debug.LogWarning("Dice result is not a number: " + diceRollScript.diceFaceNumb);
                }
            } else
            {
                rolledNumberText.text = "?";
                alreadyMoved = false;
            }
        } else
        {
            Debug.LogWarning("RolledNumberScript: DiceRollScript or rolledNumberText is not assigned.");
        }
    }
}
