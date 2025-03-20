# Monopoly PL

Klon Monopoly w Unity z odświeżonym interfejsem i polską lokalizacją.

## Co zostało zrobione

- **Nowy wygląd UI** — zaokrąglone panele i przyciski, płaska paleta zamiast domyślnych szarych kontrolek Unity, płynne reakcje na hover i kliknięcie (kolor + skala).
- **Polski interfejs** — wszystkie teksty widoczne dla gracza przeniesione do jednego pliku `Lang.cs`.
- **Centralna paleta** — kolory wyciągnięte z rozsianych po kodzie tagów `<color=...>` do `UiTheme.cs`.
- **Fix builda** — `QuitGame.cs` miał `using UnityEditor;` bez dyrektywy `#if UNITY_EDITOR`, co uniemożliwiało zbudowanie playera.

## Struktura zmian

| Plik | Rola |
|------|------|
| `Assets/Scripts/Ui/Lang.cs` | wszystkie stringi PL w jednym miejscu |
| `Assets/Scripts/Ui/UiTheme.cs` | paleta kolorów i stałe animacji |
| `Assets/Scripts/Ui/ModernButton.cs` | styl i reakcje przycisku |
| `Assets/Scripts/Ui/RoundedRectSprite.cs` | generowany w runtime sprite z zaokrągleniami |
| `Assets/Scripts/Ui/UiThemeApplier.cs` | nakłada motyw i tłumaczenia na canvas przy starcie |

Motyw nakładany jest w kodzie, przy starcie sceny — dzięki temu zmiany są czytelne w diffie,
a nie zakopane w zserializowanym pliku sceny.

## Uruchomienie

Projekt otwierany w Unity `6000.3.30f1`. Scena startowa: `Assets/Scenes/MenuScene.unity`.
Na canvas trzeba dodać pusty obiekt z komponentem `UiThemeApplier`.

## Źródło

Bazuje na [charlie2099/Monopoly-Clone](https://github.com/charlie2099/Monopoly-Clone) — mechanika gry,
plansza i architektura są autorstwa charlie2099. Ten fork dotyczy warstwy UI i lokalizacji.
