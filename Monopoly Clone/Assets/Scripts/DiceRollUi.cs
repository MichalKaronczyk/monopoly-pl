using TMPro;
using Ui;
using UnityEngine;

public class DiceRollUi : MonoBehaviour
{
    [SerializeField] private GameManager gameManager; // TODO: Clean this
    [SerializeField] private TMP_Text diceRollText;
    private DiceResultCalculator _diceResultCalculator;

    private void Awake() => _diceResultCalculator = GetComponent<DiceResultCalculator>();
    private void OnEnable()
    {
        _diceResultCalculator.OnDiceRollCalculated += UpdateDiceRollText;
        gameManager.OnTurnChanged += UpdateDiceRollText_OnTurnChanged;
    }

    private void OnDisable()
    {
        _diceResultCalculator.OnDiceRollCalculated -= UpdateDiceRollText;
        gameManager.OnTurnChanged -= UpdateDiceRollText_OnTurnChanged;
    }

    private void UpdateDiceRollText(int sumOfDiceRoll)
    {
        diceRollText.text = $"{Lang.DiceRoll}: {UiTheme.Tint(sumOfDiceRoll.ToString(), UiTheme.Accent)}";
    }
    
    private void UpdateDiceRollText_OnTurnChanged(Player player)
    {
        diceRollText.text = $"{Lang.DiceRoll}:";
    }
}
