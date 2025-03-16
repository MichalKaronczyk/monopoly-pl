using System.Collections.Generic;
using Tiles;
using TMPro;
using UnityEngine;

namespace Ui
{
    /// <summary>
    /// Responsible for rendering all non-interactive Ui elements
    /// that relay information to the player about the current status
    /// of the game.
    /// </summary>
    public class PlayerStatusHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text tileText;
        [SerializeField] private TMP_Text playerTurnText;
        [SerializeField] private List<TMP_Text> playerBalancesText;

        private void OnEnable()
        {
            GameManager.Instance.OnTokenMoved += UpdateUiOnTokenMoved;
            GameManager.Instance.OnTurnChanged += UpdateUiOnTurnChanged;
        }

        private void OnDisable()
        {
            GameManager.Instance.OnTokenMoved -= UpdateUiOnTokenMoved;
            GameManager.Instance.OnTurnChanged -= UpdateUiOnTurnChanged;
        }

        private void Start()
        {
            playerTurnText.text = $"{Lang.Turn}: {UiTheme.Tint(GameManager.Instance.ActivePlayer.Username, UiTheme.Accent)}"; 
            tileText.text = $"{Lang.Tile}: {UiTheme.Tint(GameManager.Instance.Tiles[0].TileName, UiTheme.TextMuted)}";
        }
        
        private void Update()
        {
            // TODO: Clean up
            for (var i = 0; i < GameManager.Instance.PlayerCount; i++)
            {
                playerBalancesText[i].text = $"{GameManager.Instance.Players[i].Username}: {UiTheme.Tint(GameManager.Instance.Players[i].BankAccount.BalanceRemaining.ToString(), UiTheme.Money)}";
            }
        }

        private void UpdateUiOnTokenMoved(Tile tile)
        {
            tileText.text = $"{Lang.Tile}: {UiTheme.Tint(tile.TileName, UiTheme.TextMuted)}";
        }
        
        private void UpdateUiOnTurnChanged(Player player)
        {
            playerTurnText.text = $"{Lang.Turn}: {UiTheme.Tint(player.Username, UiTheme.Accent)}";
            tileText.text = $"{Lang.Tile}: {UiTheme.Tint(player.Token.CurrentTile.TileName, UiTheme.TextMuted)}";
        }
    }
}
