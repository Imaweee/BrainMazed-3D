using TMPro;
using UnityEngine;

public class DiceResultDisplay : MonoBehaviour
{
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private TMP_Text resultText;

    private void OnEnable()
    {
        if (diceManager == null) return;
        diceManager.OnRollStarted += ShowRolling;
        diceManager.OnDiceRolled += ShowResult;
    }

    private void OnDisable()
    {
        if (diceManager == null) return;
        diceManager.OnRollStarted -= ShowRolling;
        diceManager.OnDiceRolled -= ShowResult;
    }

    private void Start()
    {
        resultText.text = "Press SPACE to roll";
    }

    private void ShowRolling()
    {
        resultText.text = "Rolling...";
    }

    private void ShowResult(int value)
    {
        resultText.text = "Dice: " + value;
    }
}