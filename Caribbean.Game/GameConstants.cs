namespace GlobalConstants;

/// <summary>
/// Game specific constants of Caribbean Nightmare (version of the game, beta flag, ports, paths). The constants of the framework
/// (IFF version) are in IFF.Core: GlobalConstants.GlobalConstants.
/// </summary>
public static class GameConstants
{
    /// <summary>false = no savegames: no load / save in the menus, orders load / save refused, no autosave (BaseIFGame.HasSavegames).</summary>
    public const bool Game_Has_Savegames = true;

    public const int Version_Game_Day = 25;
    public const int Version_Game_Month = 12;
    public const int Version_Game_Year = 2026;

    public const int Version_Game_V1 = 1;
    public const int Version_Game_V2 = 1;
    public const int Version_Game_V3 = 1;

    public const int Version_Beta_Day = 3;
    public const int Version_Beta_Month = 9;
    public const int Version_Beta_Year = 2025;

    public const bool Version_Beta = false;

    // currently unused (taken over from the former common GlobalConstants)
    public const int Port_Debug = 7139;
    public const int Port_Release = 446;

    public const string Init_Path = "/MrBeaverNew/";
    public const string Base_Path = "/MrBeaverNew";
    public const string RSC_Path = "_content/MrBeaverRSC/";
    public const string Title_Pic = "_content/MrBeaverRSC/mb_titel.jpg";
}