namespace Ui
{
    /// <summary>
    /// Single source of truth for all player-facing strings.
    /// Keeps the Polish translation out of the individual Ui scripts
    /// so a second language can be slotted in later.
    /// </summary>
    public static class Lang
    {
        public const string Turn = "Tura";
        public const string Tile = "Pole";
        public const string DiceRoll = "Rzut";
        public const string Balance = "Saldo";

        public const string RollDice = "Rzuć kostką";
        public const string EndTurn = "Zakończ turę";
        public const string Purchase = "Kup";
        public const string Quit = "Wyjdź";

        public const string CameraFollow = "ŚLEDZĄCA";
        public const string CameraFront = "Z PRZODU";
        public const string CameraTopDown = "Z GÓRY";

        public const string PropertyName = "Nazwa posiadłości";
        public const string TileName = "Nazwa pola";
        public const string TaxName = "Nazwa podatku";

        /// <summary>
        /// Maps the original English scene labels onto their Polish
        /// equivalents. Used by <see cref="UiThemeApplier"/> so the
        /// serialised scene text does not have to be edited by hand.
        /// </summary>
        public static readonly (string English, string Polish)[] SceneLabels =
        {
            ("Roll Dice", RollDice),
            ("End Turn", EndTurn),
            ("Purchase", Purchase),
            ("Quit", Quit),
            ("FOLLOW", CameraFollow),
            ("FRONT", CameraFront),
            ("TOP-DOWN", CameraTopDown),
            ("Property Name", PropertyName),
            ("Tile Name", TileName),
            ("Tax Name", TaxName),
            ("Dice Roll:", DiceRoll + ":"),
            ("Tile:", Tile + ":"),
            ("Turn: Player 1", Turn + ": Gracz 1"),
            ("Player 1: Balance", "Gracz 1: " + Balance),
            ("Player 2: Balance", "Gracz 2: " + Balance),
            ("Player 3: Balance", "Gracz 3: " + Balance),
            ("Player 4: Balance", "Gracz 4: " + Balance)
        };
    }
}
