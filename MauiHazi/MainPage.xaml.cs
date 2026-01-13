using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace MauiHazi
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel();
        }
    }

    public sealed class MainPageViewModel
    {
        public IReadOnlyList<DesignPatternItem> DesignPatterns { get; } = new List<DesignPatternItem>
        {
            new("Kártya alapú elrendezés", "Gyors áttekintés és fókuszált információk." , "Mobilon jól érinthető, rövid blokkokkal."),
            new("Alsó navigáció", "Fő funkciók egyetlen érintésre.", "Hüvelykujjal elérhető a fontos útvonalakon."),
            new("Progresszív feltárás", "Csak a lényeg látszik elsőre.", "Csökkenti a kognitív terhelést."),
            new("Állapot visszajelzés", "Műveletek után azonnali visszajelzés.", "Loading, siker és hiba állapotok egységesen."),
            new("Üres állapotok", "Útmutató, amikor még nincs adat.", "Segít a következő lépésben és motivál."),
        };

        public IReadOnlyList<PerspectiveItem> UserPerspective { get; } = new List<PerspectiveItem>
        {
            new("Áttekinthető kezdőképernyő", "Kártyák és rövid szövegek segítik a gyors tájékozódást."),
            new("Könnyű navigáció", "Alsó navigációval a legfontosabb funkciók elérhetők."),
            new("Visszajelzés minden lépésnél", "Animációk és üzenetek jelzik a sikeres műveleteket."),
        };

        public IReadOnlyList<PerspectiveItem> DeveloperPerspective { get; } = new List<PerspectiveItem>
        {
            new("Komponens újrahasznosítás", "Közös stílusok és kártya komponensek gyorsítják a fejlesztést."),
            new("Egységes design tokenek", "Színek, tipográfia és térközök erőforrásokból jönnek."),
            new("Skálázható navigáció", "Shell alapú navigáció könnyen bővíthető új oldalakkal."),
        };
    }

    public sealed record DesignPatternItem(string Name, string Description, string MobileTip);

    public sealed record PerspectiveItem(string Title, string Detail);
}
