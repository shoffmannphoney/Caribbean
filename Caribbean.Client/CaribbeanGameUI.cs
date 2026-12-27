using System.Reflection;
using GameCore;
using GameCore.Core;
using GlobalDefines;
using IFF.Client;
using Caribbean.Client.Map;

namespace Caribbean.Client;

/// <summary>
/// Game specific parts of the UI of Caribbean Nightmare for the IFF framework (IFF.Client):
/// additional menu entries depending on the game state, map component, size and id convention of the map.
/// Registered at startup of the client: GameUI.Extension = new CaribbeanGameUI();
/// </summary>
public class CaribbeanGameUI : IGameUIExtension
{
    private static IFGame G => IFGame.CG;

    // ---- Identity of the game --------------------------------------------------------------------------------------

    public string GameTitle => IFGame.Game_Title;

    /// <summary>"CaribbeanNightmare": unchanged, so the existing savegames of the players stay visible.</summary>
    public string StorageName => IFGame.Current_IDB_Collection;

    /// <summary>Content of the info page (texts: UI_Info_Block* in Caribbean.Game/loca_game.cs).</summary>
    public Type? InfoComponentType => typeof(Info.InfoContent);

    /// <summary>Game specific part of the title screen (texts: Game_Subtitle* in Caribbean.Game/loca_game.cs, image: wwwroot/title_small.jpg).</summary>
    public Type? HomeComponentType => typeof(Home.HomeContent);

    // ---- Menus -----------------------------------------------------------------------------------------------------

    public List<string> ExtraToolEntries()
    {
        List<string> walk = new();

        // "Remember": Caribbean specific order (not part of the framework)
        walk.Add(IFGame.UI_Menu_Order_Remember);

        if (G.Hero.Location == G.L21_Boat_Shore || G.Hero.Location == G.L22_Boat_Sea)
            walk.Add(IFGame.UI_Menu_Order_Climb_Out);

        if (G.ST_Poetry_Sentence1.Val > 0) walk.Add(IFGame.UI_Menu_Stomp);
        if (G.ST_Poetry_Sentence2.Val > 0) walk.Add(IFGame.UI_Menu_Turn);
        if (G.ST_Poetry_Sentence3.Val > 0) walk.Add(IFGame.UI_Menu_Bow);
        if (G.ST_Poetry_Sentence4.Val > 0) walk.Add(IFGame.UI_Menu_Clap);

        return walk;
    }

    public List<(string Name, string CallString)> ExtraTreeEntries(GameUITree tree)
    {
        List<(string Name, string CallString)> entries = new();

        // "Remember": Caribbean specific order (not part of the framework), in both trees
        entries.Add((IFGame.UI_Menu_Remember, IFGame.UI_Menu_Order_Remember));

        // "Other": the poetry gestures only after the chat with the skeletons, as long as the treasure is not allowed yet
        if (tree == GameUITree.Other && (G.SC_Chat_Skeletons.Val <= 0 || G.ST_Treasure_Allowed.Val != 0))
            return entries;

        if (G.ST_Poetry_Sentence1.Val > 0) entries.Add((IFGame.UI_Menu_Stomp, IFGame.UI_Menu_Order_Stomp));
        if (G.ST_Poetry_Sentence2.Val > 0) entries.Add((IFGame.UI_Menu_Turn, IFGame.UI_Menu_Order_Turn));
        if (G.ST_Poetry_Sentence3.Val > 0) entries.Add((IFGame.UI_Menu_Bow, IFGame.UI_Menu_Order_Bow));
        if (G.ST_Poetry_Sentence4.Val > 0) entries.Add((IFGame.UI_Menu_Clap, IFGame.UI_Menu_Order_Clap));

        return entries;
    }

    // ---- Map -------------------------------------------------------------------------------------------------------

    public Type? MapComponentType => typeof(CN_Map);

    public int MapWidth => 4000;
    public int MapHeight => 3500;

    public double MapScaleBaseWidth => 2000d;
    public double MapScaleBaseHeight => 1500d;

    /// <summary>"Loc" + the 2 digits of the field name of the location (e.g. L14_Jungle_Clearing -> "Loc14").</summary>
    public string? LocToMapButtonId(IFObject? location)
    {
        if (location == null)
            return null;

        var game = G;
        FieldInfo? field = game.GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(f => ReferenceEquals(f.GetValue(game), location));

        if (field == null || field.Name.Length < 3)
            return null;

        return "Loc" + field.Name[1] + field.Name[2];
    }

    public int MapButtonIdToLocId(string buttonId)
    {
        return Int32.Parse(buttonId.SubString(3, 2)) + G.L01_Beach.Id - 1;
    }
}
