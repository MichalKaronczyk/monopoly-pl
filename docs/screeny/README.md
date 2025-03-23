# Screeny

## Z gry (prawdziwe)

`gra_4s.png`, `gra_12s.png`, `gra_22s.png`, `gra_34s.png`, `gra_46s.png` oraz `ui_przed.png`
— klatki wycięte z demo wideo dołączonego do repo źródłowego
[charlie2099/Monopoly-Clone](https://github.com/charlie2099/Monopoly-Clone).
Pokazują stan **przed** zmianami: angielski interfejs i domyślne kontrolki Unity.

## Makieta nowego UI

`ui_po.png` i `porownanie.png` to **makiety**, nie zrzuty z działającej gry.
Nowy interfejs został złożony na prawdziwej klatce z rozgrywki, w kolorach i proporcjach
zgodnych z `UiTheme.cs` i `Lang.cs`. Każda makieta jest tak oznaczona na obrazku.

Powód: na maszynie, na której powstawały te pliki, nie było zainstalowanego Unity Editora,
więc gry z nowym UI nie dało się uruchomić ani zbudować. Żeby mieć prawdziwe zrzuty
nowego interfejsu, trzeba otworzyć projekt w Unity 6000.3.30f1, podpiąć `UiThemeApplier`
do canvasu w `GameScene.unity` i uruchomić scenę.
