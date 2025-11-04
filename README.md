# ImageTimelineApp
# 📸 Image Timeline Viewer

Egy modern, production‑ready WPF (.NET 9) alkalmazás, amely egy mappában található JPEG képeket idővonalon jeleníti meg.  
A projekt célja, hogy demonstrálja a **MVVM (CommunityToolkit)**, a **Dependency Injection**, valamint a modern **UI/UX** megoldások használatát.

---

## ✨ Funkciók

- **Mappa kiválasztása** modern Vista‑stílusú folder pickerrel (Ookii.Dialogs.Wpf)
- **Aszinkron betöltés** több ezer kép kezelésére optimalizálva
- **Idővonal nézet**
  - Képek időbélyeg alapján elhelyezve
  - Zoomolható és vízszintesen görgethető
  - Időosztások és tick jelölések
- **Képnéző**
  - Mindig az idővonal közepén lévő kép jelenik meg
  - Smooth fade animáció képváltáskor
- **Thumbnail előnézet** tooltipben hover esetén
- **Navigáció**
  - Következő/előző képre ugrás
  - Slideshow lejátszás / szüneteltetés
- **Billentyűparancsok**
  - `Ctrl+O` – mappa megnyitása
  - `+ / -` – zoom in/out
  - `← / →` – előző / következő kép
  - `Space` – lejátszás / szünet
- **Modern UI/UX**
  - Reszponzív elrendezés
  - Stílusos menük és státuszsor
  - Animációk és vizuális visszajelzések

---

## 🏗️ Technológia

- **.NET 9 / WPF**
- **MVVM** – [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/windows/communitytoolkit/mvvm/introduction)
- **DI** – Microsoft.Extensions.DependencyInjection
- **EXIF metaadat olvasás** – [MetadataExtractor](https://github.com/drewnoakes/metadata-extractor-dotnet)
- **Vista Folder Picker** – [Ookii.Dialogs.Wpf](https://github.com/ookii-dialogs/ookii-dialogs-wpf)

---

## 📂 Projekt felépítés


src/ ├─ ImageTimelineApp/ │ ├─ App.xaml / App.xaml.cs │ ├─ Models/ │ ├─ Services/ │ ├─ ViewModels/ │ ├─ Views/ │ │ ├─ MainWindow.xaml │ │ ├─ Controls/ │ ├─ Styles/ │ ├─ Utils/

Kód

---

## 🚀 Futtatás

1. Klónozd a repót:
   ```bash
   git clone https://github.com/<felhasználó>/<repo>.git
   cd <repo>/src/ImageTimelineApp
Telepítsd a NuGet csomagokat:

bash
dotnet restore
Fordítsd és futtasd:

bash
dotnet run
🖼️ Használat
Nyomd meg a Ctrl+O billentyűt vagy válaszd a File → Open folder… menüpontot.

Válassz ki egy mappát, amely JPEG képeket tartalmaz.

Az idővonalon görgethetsz, zoomolhatsz, és a középen lévő kép mindig megjelenik a viewerben.

Hover esetén thumbnail előnézetet kapsz, kattintással középre igazíthatod a képet.

Használd a Space billentyűt a slideshow indításához.

📌 További ötletek
Téma támogatás (dark/light mode)

Kedvencek jelölése

Export / megosztás funkció

Drag & drop mappa betöltés
