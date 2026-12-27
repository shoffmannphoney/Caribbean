using GameCore.Core;
using GameCore.Defs;
using GlobalDefines;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GameCore;

public partial class IFGame : BaseIFGame
{
    public static int instCt = 0;

    IFObject? P_Me;
    IFObject? P_Exit;
    IFObject? P_Exits;
    IFObject? P_Paul;
    IFObject? I_Knife;
    IFObject? I_CL_Drawer;
    IFObject? I_Bag;
    IFObject? I_Pot_Plant;
    IFObject? I_Pot_Plant_blue;
    IFObject? I_Pot_Plant_red;
    IFObject? I_Plant_Pot;
    IFObject? I_Plant_Pot_blue;
    IFObject? I_Plant_Pot_red;
    IFObject? I_CL_Shelf;
    IFObject? I_CL_Door;
    IFObject? I_FL_Door;
    IFObject? I_Jacket;
    IFObject? I_Air;
    IFObject? I_Dial;
    IFObject? I_Red_Coin1;
    IFObject? I_Red_Coin2;
    IFObject? I_Cookies;
    IFObject? I_Key;

    IFObject? IUI00_Golden_Coin;
    IFObject? IUI00_Key;
    IFObject? IUI00_Golden_Box;


    IFObject? IUI01_Forest;
    IFObject? IUI01_Roadside;
    IFObject? IUI01_Path;
    IFObject? IUI01_Grass;
    IFObject? IUI01_Oaktree;
    IFObject? IUI01_Anthill;
    IFObject? IUI01_Ants;

    IFObject? IUI02_Path;
    IFObject? IUI02_Forest;
    IFObject? IUI02_Hut;
    IFObject? IUI02_Thicket;
    IFObject? IUI02_Door;
    IFObject? IUI02_Gingerbread;
    IFObject? IUI02_Voice;

    IFObject? IUI03_Path;
    IFObject? IUI03_Forest;
    IFObject? IUI03_Trees;
    IFObject? IUI03_Tree_Stump;
    IFObject? IUI03_Hole;

    public IFObject? I00_Zerotank;
    IFObject? I00_Zerotank2;
    IFObject? I00_Zerotank3;
    IFObject? I00_Zerotank4;
    IFObject? I00_Captain;
    public IFObject? I00_Dead_Fish;
    IFObject? I00_Arrow;
    IFObject? I00_Hat;
    IFObject? I00_Microspikes;
    IFObject? I00_Note;
    IFObject? I00_Tin_Bowl;
    public IFObject? I00_Parotti;
    IFObject? I00_Crowbar;
    public IFObject? I00_Bow;
    IFObject? I00_Bamboo_Stick;
    IFObject? I00_Zombie_Arm;
    IFObject? I00_Leaf_Blower;
    IFObject? I00_Suitcase;
    IFObject? I00_Protein_Bar;
    public IFObject? I00_Blaster_Box;

    IFObject? I01_Bay;
    IFObject? I01_Beach;
    IFObject? I01_Dunes;
    IFObject? I01_Horizon;
    IFObject? I01_Parachute;
    IFObject? I01_Sand;
    IFObject? I01_Sea;
    IFObject? I01_Shipwreck;
    IFObject? I01_Water;
    IFObject? I01_Island;
    IFObject? I01_Jungle;
    IFObject? I01_Green_Arrow;
    IFObject? I01_Mountains;
    IFObject? I01_Hill;

    IFObject? I02_Sand;
    IFObject? I02_Sea_Oats;
    IFObject? I02_Dunes;
    IFObject? I02_Beach;
    IFObject? I02_Green_Arrow;
    IFObject? I02_Jungle;

    IFObject? I03_Sand;
    IFObject? I03_Bay;
    IFObject? I03_Beach;
    IFObject? I03_Horizon;
    public IFObject? I03_Seaweed;
    IFObject? I03_Sea;
    IFObject? I03_Stonepath;
    IFObject? I03_Green_Arrow;
    IFObject? I03_Mountains;
    IFObject? I03_Hill;

    IFObject? I04_Bay;
    IFObject? I04_Sea;
    IFObject? I04_Stonepath;
    IFObject? I04_Water;
    IFObject? I04_Waterfall;
    IFObject? I04_Cave_Entrance;
    IFObject? I04_Hill;
    IFObject? I04_Mountains;

    IFObject? I06_Writing;

    IFObject? I07_Beach;
    IFObject? I07_Horizon;
    IFObject? I07_Railing;
    IFObject? I07_Sand;
    IFObject? I07_Sea;
    IFObject? I07_Shipwreck;
    IFObject? I07_Water;
    IFObject? I07_Path;
    IFObject? I07_Green_Arrow;
    IFObject? I07_Mountains;
    IFObject? I07_Hill;

    IFObject? I11_Bushwork;
    IFObject? I11_Trees;
    IFObject? I11_Jungle;
    IFObject? I11_Path;
    IFObject? I11_Green_Arrow;

    IFObject? I12_Tree_House;
    IFObject? I12_Low_Leaf;
    IFObject? I12_Leaves;
    IFObject? I12_Bushes;
    public IFObject? I12_Anaconda;
    IFObject? I12_Tree;
    IFObject? I12_Trees;
    IFObject? I12_Jungle;
    IFObject? I12_Path;
    IFObject? I12_Green_Arrow;

    IFObject? I13_Bushes;
    IFObject? I13_Trees;
    IFObject? I13_Plaque;
    IFObject? I13_Jungle;
    IFObject? I13_Path;
    IFObject? I13_Green_Arrow;


    IFObject? I16_Lookout;
    IFObject? I16_Mountains;
    IFObject? I16_Hill;
    IFObject? I16_Path;
    IFObject? I16_Mast;
    IFObject? I16_Slope;
    IFObject? I16_Rubble;
    IFObject? I16_Island;
    IFObject? I16_Slime;
    IFObject? I16_River;
    IFObject? I16_Pirate_Flag;

    IFObject? I17_Hole;
    IFObject? I17_Mountain;
    IFObject? I17_River;
    IFObject? I17_Sluice_Gate;
    IFObject? I17_Bay;
    IFObject? I17_Waterfall;
    IFObject? I17_Side_Arm;
    IFObject? I17_Water;
    IFObject? I17_Sea;

    IFObject? I18_Bush;
    IFObject? I18_Chest;
    IFObject? I18_Gravecross_Shabby;
    IFObject? I18_Graves;
    IFObject? I18_Small_Hole;
    IFObject? I18_Gravecross_Crooked;
    IFObject? I18_Big_Hole;
    IFObject? I18_Camp;
    IFObject? I18_Path;
    IFObject? I18_Huts;
    IFObject? I18_Jungle;
    IFObject? I18_Pirate_Flag;

    IFObject? I19_Shade_Sail;
    public IFObject? I19_Garden_Shed;
    IFObject? I00_Zombie_Horde;
    IFObject? I19_Camp;
    IFObject? I19_Huts;
    public IFObject? I19_Pole;
    IFObject? I19_Pirate_Flag;
    IFObject? I19_Path;

    IFObject? I23_Dr_Brown;
    IFObject? I23_Hut;
    IFObject? I23_Wall;
    IFObject? I23_Insect_Box;
    IFObject? I23_Bed;
    IFObject? I23_Beams;
    IFObject? I23_Boards;
    IFObject? I23_Door;

    IFObject? I24_Tools;
    IFObject? I24_Shelf;
    public IFObject? I24_Perch;
    IFObject? I24_Wall;
    IFObject? I24_Hole;
    IFObject? I24_Tree_House;

    IFObject? I26_Shaft;
    IFObject? I26_Ladder;
    IFObject? I26_Table;
    IFObject? I26_Oak_Door;
    IFObject? I26_Stone_Door;
    IFObject? I26_Cleaning_Cabinet;
    IFObject? I26_Lair;


    IFObject? I16_Leaf_Litter;
    IFObject? I16_Rum_Soaked_Leaf_Litter;


    IFObject? I15_Slope;
    IFObject? I15_Tree;
    public IFObject? I15_Leaf_Pile;
    public IFObject? I15_Dry_Leaves;
    IFObject? I15_Hill;
    IFObject? I15_Rubble;
    IFObject? I15_Planting_Hole;

    public IFObject? I06_Oak_Door;
    IFObject? I06_Wall;

    IFObject? I05_Boxes;
    public IFObject? I05_Book_Box;
    IFObject? I05_Flotsam;

    IFObject? I00_Thick_Book;
    public IFObject? I00_String;
    public IFObject? I00_Smartwatch;
    IFObject? I00_Angry_Zombie;
    public IFObject? I00_Small_Zombie;
    IFObject? I00_Sack_With_Foliage;
    IFObject? I00_Sack;
    IFObject? I00_Rake;
    IFObject? I00_Old_Ghostpirate;
    public IFObject? I00_Monkey;
    IFObject? I00_Lighter;
    public IFObject? I00_Jacket;
    IFObject? I00_Hip_Flask;
    IFObject? I00_Ghostpirates;
    IFObject? I00_Golden_Trumpet;
    IFObject? I00_Diary;
    IFObject? I00_Coconut;
    IFObject? I00_Book;
    public IFObject? I00_Big_Zombie;
    IFObject? I00_Beardy_Ghostpirate;
    IFObject? I00_Arrow_Cord;
    IFObject? I00_Dynamic_Ghostpirate;

    IFObject? I38_Valley_Basin;
    IFObject? I38_Table_Mountain;
    IFObject? I38_Stepped_Path;
    IFObject? I38_Underbrush;

    IFObject? I37_End;

    IFObject? I36_Winch_Line_End;
    IFObject? I36_Line_Winch;
    IFObject? I36_Sand;
    IFObject? I36_Crank;
    IFObject? I36_Connected_Winch_Line;
    IFObject? I36_Beach;
    IFObject? I36_Hill;
    IFObject? I36_Path;
    IFObject? I36_Shipwreck;
    IFObject? I36_Sea;
    IFObject? I36_Railing;

    IFObject? I35_Hole;
    IFObject? I35_Geyser;
    IFObject? I35_Gravel;
    IFObject? I35_Valley_Basin;

    IFObject? I34_Treasure;
    IFObject? I34_Stoneplate;
    IFObject? I34_Skeletons;
    IFObject? I34_Small_Skeleton;
    IFObject? I34_Medium_Skeleton;
    IFObject? I34_Large_Skeleton;
    IFObject? I34_Valley_Basin;
    IFObject? I34_Hole;
    IFObject? I34_River;
    IFObject? I34_Table_Mountain;
    IFObject? I34_Stepped_Path;

    IFObject? I33_Rock;
    IFObject? I33_River;
    IFObject? I33_Riverbank;
    IFObject? I33_Valley;
    IFObject? I33_Valley_Basin;
    IFObject? I33_Wall;
    IFObject? I33_Water;

    IFObject? I32_Crevice;
    IFObject? I32_Hill;
    IFObject? I32_Rocks;
    IFObject? I32_Slope;

    IFObject? I31_Water;
    IFObject? I31_UFO;
    IFObject? I31_Lock_Gate;
    IFObject? I31_Tow_Hook;
    IFObject? I31_Sand;
    IFObject? I31_Button;
    IFObject? I31_Ground;
    IFObject? I31_Sea;
    IFObject? I31_Surface;

    IFObject? I30_Bed;
    IFObject? I30_Cupboard;
    IFObject? I30_Passage;
    IFObject? I30_Chamber;


    IFObject? I28_Sculpture;
    IFObject? I28_Drawer;
    IFObject? I28_Radio;
    IFObject? I28_Photo;
    IFObject? I28_Painting;
    IFObject? I28_Console;
    IFObject? I28_Command_Chair;
    IFObject? I28_Charging_Cable;
    IFObject? I28_Door;
    IFObject? I28_HQ;
    IFObject? I28_Wall;
    IFObject? I28_Passage;
    IFObject? I28_Shaft;

    IFObject? I27_Handscanner;
    IFObject? I27_Ladder;
    public IFObject? I27_Door;
    IFObject? I27_Lair;
    IFObject? I27_Shaft;
    IFObject? I27_Wall;

    IFObject? I22_Water;
    IFObject? I22_UFO;
    IFObject? I22_Sea;
    IFObject? I22_Island;
    IFObject? I22_Horizon;
    IFObject? I22_Boat;
    IFObject? I22_Bench;

    IFObject? I21_Water;
    IFObject? I21_Island;
    IFObject? I21_Sea;
    IFObject? I21_Horizon;
    IFObject? I21_Boat;
    IFObject? I21_Beach;
    IFObject? I21_Bench;

    IFObject? I20_Rocket;
    IFObject? I20_Horizon;
    IFObject? I20_Island;
    IFObject? I20_Jungle;
    IFObject? I20_Launching_Device;
    IFObject? I20_Lookout;
    IFObject? I20_Mast;
    IFObject? I20_Mountains;
    IFObject? I20_Sea;
    IFObject? I20_Pirate_Flag;


    IFObject? I16_Wet_Leaf_Litter;
    IFObject? I16_Burning_Leaf_Litter;

    // IFObject? I14_Slippery_Grass;
    IFObject? I14_Palm_Right;
    // IFObject? I14_Bush;
    IFObject? I14_Palm_Left;
    IFObject? I14_Palms;
    IFObject? I14_Grass;
    IFObject? I14_Clearing;
    IFObject? I14_Jungle;
    IFObject? I14_Bushes;
    IFObject? I14_Trees;
    IFObject? I14_Stone_Statue;
    public IFObject? I14_Open_Stone_Statue;
    IFObject? I14_Shed;
    IFObject? I14_Door;
    IFObject? I14_Path;

    IFObject? I10_Cut_Up_Bench;
    public IFObject? I10_Bench;
    IFObject? I10_Door;
    IFObject? I10_Window;
    IFObject? I10_Cabin;
    IFObject? I10_Wall_Panels;
    IFObject? I10_Hole;
    IFObject? I10_Plaque;
    IFObject? I10_Wall_Panel;
    IFObject? I10_Ledge;

    IFObject? I09_Bilge;
    IFObject? I09_Water_Leak;
    IFObject? I09_Water_Tub;

    public IFObject? I09_Tub;
    IFObject? I09_Ladder;
    IFObject? I09_Barrel;
    IFObject? I09_Rum_Bottles;
    IFObject? I09_Right_Box;
    IFObject? I09_Left_Box;
    IFObject? I09_Leak;

    IFObject? I08_Stuff;
    IFObject? I08_Hatch;
    IFObject? I08_Locker;
    IFObject? I08_Deck;
    IFObject? I08_Steering_Wheel;
    IFObject? I08_Door;
    IFObject? I08_Shipwreck;
    IFObject? I08_Sail;
    public IFObject? I08_Mast;
    IFObject? I08_Rope;

    IFObject? I07_UFO;
    IFObject? I07_Lock_Gate;
    IFObject? I07_Tank;
    public IFObject? I07_Seat;
    IFObject? I07_Switch;
    IFObject? I07_Display;
    IFObject? I07_Button;
    IFObject? I07_Bow;
    IFObject? I07_Connected_Winch_Line;
    IFObject? I07_Pirate_Flag;
    IFObject? I08_Railing;


    IFObject? I06_Stalactites;
    IFObject? I06_Stalagmites;
    IFObject? I06_Small_Windhole;
    IFObject? I05_Red_Box;
    IFObject? I05_Cave;
    IFObject? I05_Wall;
    IFObject? I05_Water;
    IFObject? I05_Stonepath;
    IFObject? I05_Green_Box;
    IFObject? I06_Big_Windhole;
    IFObject? I06_Cave;
    IFObject? I06_Niche;
    IFObject? I03_Water;
    IFObject? I03_Boat;
    IFObject? I00_Wrapped_Fruit_Mush;
    IFObject? I00_Fruit_Mush;
    IFObject? I00_Treasure_Map;
    IFObject? I00_Tennis_Rackets;
    IFObject? I00_Sack_With_Treasure;
    IFObject? I00_Rum_Bottle;
    public IFObject? I00_Rope_End;
    IFObject? I00_Line;
    IFObject? I00_Rag;
    IFObject? I00_Pulser;
    IFObject? I00_Plastic_Skull;
    IFObject? I00_Plastic_Bucket_Water;
    IFObject? I00_Plastic_Bucket;
    IFObject? I00_Neopren_Suit;
    IFObject? I00_Neopren_Suit_Protected;
    public IFObject? I00_Pennant;
    IFObject? I00_Mussel;
    IFObject? I00_Metal_Bucket_Slime;
    IFObject? I00_Metal_Bucket;
    public IFObject? I00_Makeshift_Paddle;
    IFObject? I00_Long_Rope;
    public IFObject? I00_Long_Fabric_Strips;
    IFObject? I00_Hand;
    IFObject? I00_Hands;
    IFObject? I00_Face;
    IFObject? I00_Mind;
    IFObject? I00_Head;
    IFObject? I00_Skin;
    IFObject? I00_Gray_Fabric_Strips;
    IFObject? I00_Flashlight;
    IFObject? I00_Extended_Winch_Line_End;
    IFObject? I00_Extended_Winch_Line;
    public IFObject? I00_Drift_Bottle;
    IFObject? I00_Doubloon;
    IFObject? I00_Cling_Film;
    IFObject? I00_Clean_Cling_Film;
    IFObject? I00_Canister;
    IFObject? I00_Beige_Fabric_Strips;
    IFObject? I00_Algae;
    IFObject? I31_Connected_Winch_Line;

    IFObject? L_Cellar;
    IFObject? L_Floor;
    IFObject? L_Nowhere;

    IFObject? LUI01_Forest;
    IFObject? LUI02_In_Front_Hut;
    IFObject? LUI03_Tree_Stump;


    public IFObject? L01_Beach;
    public IFObject? L02_Dunes;
    public IFObject? L03_Bay;
    public IFObject? L04_Stone_Path;
    public IFObject? L05_Stone_Path_Cave;
    public IFObject? L06_Cave;
    public IFObject? L07_Beach_Ship;
    public IFObject? L08_Ship_Deck;
    public IFObject? L09_Ship_Below_Deck;
    public IFObject? L10_Captains_Cabin;
    public IFObject? L11_Jungle;
    public IFObject? L12_Jungle;
    public IFObject? L13_Jungle;
    public IFObject? L14_Jungle_Clearing;
    public IFObject? L15_Slope;
    public IFObject? L16_Hill;
    public IFObject? L17_River;
    public IFObject? L18_Outside_Pirates_Lair;
    public IFObject? L19_Inside_Pirates_Lair;
    public IFObject? L20_Lookout;
    public IFObject? L21_Boat_Shore;
    public IFObject? L22_Boat_Sea;
    public IFObject? L23_Shed;
    public IFObject? L24_Treehouse;
    public IFObject? L26_Lair;
    public IFObject? L27_Shaft;
    public IFObject? L28_Alien_HQ;
    public IFObject? L29_UFO;
    public IFObject? L30_Chamber;
    public IFObject? L31_Under_Water;
    public IFObject? L32_Crevice;
    public IFObject? L33_Valley_River;
    public IFObject? L34_Valley_Stoneplate;
    public IFObject? L35_Valley_Geyser;
    public IFObject? L36_Small_Hill;
    public IFObject? L37_Game_Over;
    public IFObject? L38_Valley_Center;
    public IFObject? L39_Startpoint;


    IFStatus? ST_Witch;

    IFStatus? ST_Total;
    IFStatus? ST_Dial_Number;
    public IFStatus? ST_L07_Rope_Pulled;
    public IFStatus? ST_Try_Bench_Cut;
    public IFStatus? ST_Try_Hole;
    public IFStatus? ST_Try_Take_Leaves;
    public IFStatus? ST_Try_Take_Drift_Bottle;
    public IFStatus? ST_Try_L07_Rope_Pulled;
    public IFStatus? ST_Waterfall_Removed;
    public IFStatus? ST_Waterfall_Try;
    public IFStatus? ST_Book_Box_Open_Try;
    public IFStatus? ST_Jacket_Try;
    IFStatus? ST_Vegetarian_Book;
    IFStatus? ST_Brown_Bow_Know;
    IFStatus? ST_Examine_Insects;
    IFStatus? ST_Tin_Bowl_Taken;
    public IFStatus? ST_Try_Take_Bow;
    IFStatus? ST_Leaves_Removed;
    IFStatus? ST_Cave_Entered;
    public IFStatus? ST_String_Untied;
    IFStatus? ST_Door_Password;
    public IFStatus? ST_Door_Password_Try;
    IFStatus? ST_Door_Password_Request;
    IFStatus? ST_Parrot_Talk;
    IFStatus? ST_Word1;
    IFStatus? ST_Word2;
    IFStatus? ST_Ghostpirates_Talk;
    IFStatus? ST_Microspikes;
    IFStatus? ST_Round_Door;
    public IFStatus? ST_Round_Door_Dialog;
    IFStatus? ST_Pulser_Know;
    public IFStatus? ST_Shed_Blocked;
    public IFStatus? ST_Big_Zombie;
    public IFStatus? ST_Try_Take_Blaster_Box;
    IFStatus? ST_Read_Book;
    IFStatus? ST_Read_Crooked_Gravecross;
    public IFStatus? ST_Take_Plastic_Bucket;
    IFStatus? ST_Code_Console;
    IFStatus? ST_Doubloon_Examined;
    IFStatus? ST_Code_Console_Know;
    public IFStatus? ST_Pennant_Know;
    IFStatus? ST_New_Boxes_Grotto;
    IFStatus? ST_Skull_Loaded;
    IFStatus? ST_Ufo_Hint;
    IFStatus? ST_String_Palms;
    IFStatus? ST_Grass_Slippery;
    IFStatus? ST_Stripes_Ship_Mast;
    IFStatus? ST_Stripes_Ship_Wheel;
    IFStatus? ST_Rope_Ufo;
    public IFStatus? ST_Fuel_Empty;
    public IFStatus? ST_Treasure_Allowed;
    public IFStatus? ST_Try_Stoneplate;
    IFStatus? ST_Poetry_Puzzle;
    public IFStatus? ST_Poetry_Sentence1;
    public IFStatus? ST_Poetry_Sentence2;
    public IFStatus? ST_Poetry_Sentence3;
    public IFStatus? ST_Poetry_Sentence4;
    public IFStatus? ST_Parotti_Try_Take;
    IFStatus? ST_Tub_Filled;
    IFStatus? ST_Dance;
    public IFStatus? ST_Tank_Filled;
    public IFStatus? ST_Path_Crevice_Try;
    IFStatus? ST_Monkey_Exhausted;
    public IFStatus? ST_Try_Take_Fish;
    IFStatus? ST_View_Smartwatch;
    IFStatus? ST_Big_Zombie_Watch;
    IFStatus? ST_Mountain_Visited;
    public IFStatus? ST_Climb_Slope_Try;
    IFStatus? ST_Sluice_Gate_Try;
    public IFStatus? ST_Climb_Lookout_Try;
    IFStatus? ST_Curtz_Know;
    IFStatus? ST_Curtz_Know_Parrot;
    IFStatus? ST_Curtz_Know_Cross;
    IFStatus? ST_Alien_HQ_Visit;
    IFStatus? ST_Curtz_Info;
    IFStatus? ST_Merch_Mania;
    IFStatus? ST_Brown_Know;
    IFStatus? ST_Alien_Know;
    IFStatus? ST_UFO_Know;
    IFStatus? ST_Log_Read;
    IFStatus? ST_Tekkno_Silent;
    IFStatus? ST_Tekkno_Shelf_Active;
    IFStatus? ST_Watch_Dunes;
    public IFStatus? ST_Watch_Desire;
    public IFStatus? ST_Boat_Tried;
    public IFStatus? ST_Listen_Big_Windhole;

    IFStatus? ST_First_Clearing;
    IFStatus? ST_First_Camp;
    IFStatus? ST_First_Dunes;
    IFStatus? ST_Monkey_Nonexhausted;
    IFStatus? ST_Zombie_Talk;
    public IFStatus? ST_Try_Climb_Treehouse;

    IFKind? K_Red_Coins;
    IFKind? K_Blue_Coins;
    IFKind? K_Cookies;

    IFScore? SC_Bamboo_Stick;
    IFScore? SC_Chest_Found;
    IFScore? SC_Climb_Slope;
    IFScore? SC_Arrow_Note_Pulled;
    IFScore? SC_Hat_Taken;
    IFScore? SC_Microspikes_Taken;
    IFScore? SC_Microspikes_Worn;

    IFScore? SC_Can_Taken;
    IFScore? SC_Fish_Taken;
    IFScore? SC_Coconut_Found;
    IFScore? SC_Coconut_Taken;
    public IFScore? SC_Treehouse_Found;
    IFScore? SC_Snake_scared_away;
    IFScore? SC_Treehouse_Entered;
    IFScore? SC_Crowbar_Taken;
    IFScore? SC_Parrot_Info;
    IFScore? SC_Waterfall_Redirected;
    IFScore? SC_Cave_Entered;
    IFScore? SC_Open_Box;
    IFScore? SC_Book_Taken;
    IFScore? SC_Bow_Taken;
    IFScore? SC_String_untied;
    IFScore? SC_Arrow_String;
    IFScore? SC_Rope_End_Shot;
    IFScore? SC_Rope_End_Pulled;
    IFScore? SC_Ship_Entered;
    IFScore? SC_Panel_Moved;
    IFScore? SC_Diary_Taken;
    IFScore? SC_Trumpet_Taken;
    IFScore? SC_Password_Found;
    IFScore? SC_Password_Used;
    IFScore? SC_Veggie_Book_Given;
    IFScore? SC_Chapter_1_Finished;

    IFScore? SC_Ligher_Received;
    IFScore? SC_Sack_Taken;
    IFScore? SC_Watch_Thrown;
    IFScore? SC_Rake_Taken;
    IFScore? SC_Watch_Zombie;
    IFScore? SC_Sack_Leaves;
    IFScore? SC_Leaves_Mast;
    IFScore? SC_Rum_Taken;
    IFScore? SC_Book_Opened;
    IFScore? SC_Gravecross_Removed;
    IFScore? SC_Hole_Enlarged;
    IFScore? SC_Bucket_Taken;
    IFScore? SC_Bucket_Filled;
    IFScore? SC_Rum_Leaves;
    IFScore? SC_Leaves_Burning;
    IFScore? SC_Lookout_Entered;
    IFScore? SC_Pulser_Taken;
    IFScore? SC_Doubloon_Taken;
    IFScore? SC_Skull_Taken;
    IFScore? SC_Skull_Loaded;
    IFScore? SC_Skull_Activated;
    IFScore? SC_Jacket_Received;
    IFScore? SC_Parotti_Friends;
    IFScore? SC_Pennant_Received;
    IFScore? SC_Code_Received;
    IFScore? SC_Code_Entered;
    IFScore? SC_Chapter_2_Finished;

    IFScore? SC_Metal_Bucket_Taken;
    IFScore? SC_Pour_Goo_Grass;
    IFScore? SC_Attach_String_Palms;
    IFScore? SC_Arm_Lost;
    IFScore? SC_Arm_Taken;
    IFScore? SC_Watch_Taken_Second;
    IFScore? SC_Racket_Taken;
    IFScore? SC_Clinge_Taken;
    IFScore? SC_Clinge_Cleaned;
    IFScore? SC_Paddle_Built;
    IFScore? SC_Paddle_Boat;
    IFScore? SC_Dig_Sand;
    IFScore? SC_Sunsail_Strips;
    IFScore? SC_Sail_Strips;
    IFScore? SC_Strips_Tied;
    IFScore? SC_Strips_Rope;
    IFScore? SC_UFO_Attached;
    IFScore? SC_UFO_Pulled;
    IFScore? SC_UFO_Opened;
    IFScore? SC_Chapter_3_Finished;
    IFScore? SC_Rake_Leaves;
    IFScore? SC_Leaf_Extinguished;
    IFScore? SC_Door_Open;
    IFScore? SC_Winchline_Extended;

    IFScore? SC_Flashlight_Taken;
    public IFScore? SC_Bush_Path_Found;
    IFScore? SC_Treasure_Map_Taken;
    IFScore? SC_Crevice_Found;
    IFScore? SC_Valley_Entered;
    IFScore? SC_Suit_Taken;
    IFScore? SC_Algae_Taken;
    public IFScore? SC_Chat_Skeletons;
    IFScore? SC_Suit_Algae;
    public IFScore? SC_Return_From_Valley;
    IFScore? SC_Found_Sentence1;
    IFScore? SC_Found_Sentence2;
    IFScore? SC_Found_Sentence3;
    IFScore? SC_Found_Sentence4;
    IFScore? SC_Drift_Bottle_Taken;
    IFScore? SC_Rag_Taken;
    IFScore? SC_Hole_Reduced;
    IFScore? SC_Danced_Well;
    IFScore? SC_Treasure_Found;
    IFScore? SC_Treasure_Taken;
    IFScore? SC_Canister_Taken;
    IFScore? SC_UFO_Fueled;
    IFScore? SC_Chapter_4_Finished;
    IFScore? SC_Diary_Parrot;
    IFScore? SC_Protein_Bar_Taken;
    IFScore? SC_Blaster_Thrown;
    IFScore? SC_Blaster_Taken;
    IFScore? SC_Blaster_Placed;
    IFScore? SC_Protein_Bar_Given;
    IFScore? SC_Watch_Found;

    IFScore? SC_Stone_Door;
    IFScore? SC_Pirate_Look;


    IFChapter? CH_01;
    IFChapter? CH_02;
    IFChapter? CH_03;
    IFChapter? CH_04;
    IFChapter? CH_End;


    IFToken? Test_Dialog;
    IFToken? Brown_Standard;
    IFToken? Parrot_Standard;
    IFToken? Dynamic_Ghostpirate_Standard;
    IFToken? Beardy_Ghostpirate_Standard;
    IFToken? Diary_Standard;
    IFToken? Door_Standard;
    IFToken? Big_Zombie_Standard;
    IFToken? Small_Zombie_Standard;
    IFToken? Monkey_Standard;
    IFToken? Console_Standard;
    IFToken? Skeletons_Standard;

    IF? CaribbeanNightmare;
  

    public IFGame(DelIF Initializer ) : base()
    {
        instNo = ++instCt;

        _initializerCB = Initializer;
        if( Initializer == null )
        {
            _initializerCBName = null;
        }
        else
        {
            _initializerCBName = Initializer.Method.Name;
        }
        // IF-Objekt wird angelegt
        CaribbeanNightmare = new IF(Initializer, this);
    }

    public override void IFInit()
    {
        GG.Tense = Tenses.Past;

        GG.ItemCompleter = DoItemCompleter;
        // Die Wortschätze werden angelegt
        Init_Spanish_Dictionary(CaribbeanNightmare);
        Init_English_Dictionary(CaribbeanNightmare);
        Init_German_Dictionary(CaribbeanNightmare);

        Init_Orders(CaribbeanNightmare);

        Init_Spanish_Parse_Syntaxes(CaribbeanNightmare);
        Init_English_Parse_Syntaxes(CaribbeanNightmare);
        Init_German_Parse_Syntaxes(CaribbeanNightmare);

        Init_Verb_Tenses(CaribbeanNightmare);

        Init_Globals(CaribbeanNightmare);

        // Erst alle Locations definieren, bevor man sie verlinkt
        L_Nowhere = new IFObject(true);
        L_Cellar = new IFObject(true);
        L_Floor = new IFObject(true);

        LUI01_Forest = new IFObject(true);
        LUI01_Forest.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        LUI01_Forest.SetLocationId((TypeID)1001);
        LUI01_Forest.GetLocation().Accessible = true;

        LUI02_In_Front_Hut = new IFObject(true);
        LUI02_In_Front_Hut.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        LUI02_In_Front_Hut.SetLocationId((TypeID)1002);
        LUI02_In_Front_Hut.GetLocation().Accessible = true;

        LUI03_Tree_Stump = new IFObject(true);
        LUI03_Tree_Stump.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        LUI03_Tree_Stump.SetLocationId((TypeID)1002);
        LUI03_Tree_Stump.GetLocation().Accessible = true;

        L01_Beach = new IFObject(true);
        L01_Beach.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L01_Beach.SetLocationId((TypeID) 1);
        L01_Beach.GetLocation().Accessible = true;
        L01_Beach.PictureFile = "L01.jpg";

        L02_Dunes = new IFObject(true);
        L02_Dunes.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L02_Dunes.SetLocationId((TypeID)2);
        L02_Dunes.GetLocation().Accessible = true;

        L03_Bay = new IFObject(true);
        L03_Bay.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L03_Bay.SetLocationId((TypeID)3);
        L03_Bay.GetLocation().Accessible = true;

        L04_Stone_Path = new IFObject(true);
        L04_Stone_Path.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L04_Stone_Path.SetLocationId((TypeID)4);
        L04_Stone_Path.GetLocation().Accessible = true;

        L05_Stone_Path_Cave = new IFObject(true);
        L05_Stone_Path_Cave.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L05_Stone_Path_Cave.SetLocationId((TypeID)5);
        L06_Cave = new IFObject(true);
        L06_Cave.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L06_Cave.SetLocationId((TypeID)6);

        L07_Beach_Ship = new IFObject(true);
        L07_Beach_Ship.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L07_Beach_Ship.SetLocationId((TypeID)7);
        L07_Beach_Ship.GetLocation().Accessible = true;

        L08_Ship_Deck = new IFObject(true);
        L08_Ship_Deck.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L08_Ship_Deck.SetLocationId((TypeID)8);

        L09_Ship_Below_Deck = new IFObject(true);
        L09_Ship_Below_Deck.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L09_Ship_Below_Deck.SetLocationId((TypeID)9);

        L10_Captains_Cabin = new IFObject(true);
        L10_Captains_Cabin.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L10_Captains_Cabin.SetLocationId((TypeID)10);

        L11_Jungle = new IFObject(true);
        L11_Jungle.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L11_Jungle.SetLocationId((TypeID)11);
        L11_Jungle.GetLocation().Accessible = true;

        L12_Jungle = new IFObject(true);
        L12_Jungle.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L12_Jungle.SetLocationId((TypeID)12);
        L12_Jungle.GetLocation().Accessible = true;

        L13_Jungle = new IFObject(true);
        L13_Jungle.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L13_Jungle.SetLocationId((TypeID)13);
        L13_Jungle.GetLocation().Accessible = true;

        L14_Jungle_Clearing = new IFObject(true);
        L14_Jungle_Clearing.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L14_Jungle_Clearing.SetLocationId((TypeID)14);
        L14_Jungle_Clearing.GetLocation().Accessible = true;

        L15_Slope = new IFObject(true);
        L15_Slope.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L15_Slope.SetLocationId((TypeID)15);
        L15_Slope.GetLocation().Accessible = true;

        L16_Hill = new IFObject(true);
        L16_Hill.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L16_Hill.SetLocationId((TypeID)16);

        L17_River = new IFObject(true);
        L17_River.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L17_River.SetLocationId((TypeID)17);

        L18_Outside_Pirates_Lair = new IFObject(true);
        L18_Outside_Pirates_Lair.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L18_Outside_Pirates_Lair.SetLocationId((TypeID)18);
        L18_Outside_Pirates_Lair.GetLocation().Accessible = true;

        L19_Inside_Pirates_Lair = new IFObject(true);
        L19_Inside_Pirates_Lair.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L19_Inside_Pirates_Lair.SetLocationId((TypeID)19);
        L19_Inside_Pirates_Lair.GetLocation().Accessible = true;

        L20_Lookout = new IFObject(true);
        L20_Lookout.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L20_Lookout.SetLocationId((TypeID)20);

        L21_Boat_Shore = new IFObject(true);
        L21_Boat_Shore.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L21_Boat_Shore.SetLocationId((TypeID)21);
        L21_Boat_Shore.GetLocation().Accessible = true;

        L22_Boat_Sea = new IFObject(true);
        L22_Boat_Sea.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L22_Boat_Sea.SetLocationId((TypeID)22);

        L23_Shed = new IFObject(true);
        L23_Shed.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L23_Shed.SetLocationId((TypeID)23);
        L23_Shed.GetLocation().Accessible = true;

        L24_Treehouse = new IFObject(true);
        L24_Treehouse.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L24_Treehouse.SetLocationId((TypeID)24);

        new IFObject(true);

        L26_Lair = new IFObject(true);
        L26_Lair.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L26_Lair.SetLocationId((TypeID)26);

        L27_Shaft = new IFObject(true);
        L27_Shaft.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L27_Shaft.SetLocationId((TypeID)27);

        L28_Alien_HQ = new IFObject(true);
        L28_Alien_HQ.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L28_Alien_HQ.SetLocationId((TypeID)28);

        L29_UFO = new IFObject(true);
        L29_UFO.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L29_UFO.SetLocationId((TypeID)29);

        L30_Chamber = new IFObject(true);
        L30_Chamber.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L30_Chamber.SetLocationId((TypeID)30);

        L31_Under_Water = new IFObject(true);
        L31_Under_Water.SetLocationId((TypeID)31);

        L32_Crevice = new IFObject(true);
        L32_Crevice.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L32_Crevice.SetLocationId((TypeID)32);

        L33_Valley_River = new IFObject(true);
        L33_Valley_River.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L33_Valley_River.SetLocationId((TypeID)33);

        L34_Valley_Stoneplate = new IFObject(true);
        L34_Valley_Stoneplate.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L34_Valley_Stoneplate.SetLocationId((TypeID)34);

        L35_Valley_Geyser = new IFObject(true);
        L35_Valley_Geyser.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L35_Valley_Geyser.SetLocationId((TypeID)35);

        L36_Small_Hill = new IFObject(true);
        L36_Small_Hill.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L36_Small_Hill.SetLocationId((TypeID)36);
        L36_Small_Hill.GetLocation().Accessible = true;

        L37_Game_Over = new IFObject(true);
        L37_Game_Over.SetLocationId((TypeID)37);

        L38_Valley_Center = new IFObject(true);
        L38_Valley_Center.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L38_Valley_Center.SetLocationId((TypeID)38);

        L39_Startpoint = new IFObject(true);
        L39_Startpoint.SetLocation(LocRef.In, CaribbeanNightmare.L_Outdoor);
        L39_Startpoint.SetLocationId((TypeID)39);

        L_Cellar.AddLocation(() => L_Cellar_Short, () => L_Cellar_Long);
        L_Floor.AddLocation(() => L_Floor_Short, () => L_Floor_Long);

        LUI01_Forest.AddLocation(() => LUI01_Forest_Short, () => LUI01_Forest_Long);
        LUI02_In_Front_Hut.AddLocation(() => LUI02_In_Front_Hut_Short, () => LUI02_In_Front_Hut_Long);
        LUI03_Tree_Stump.AddLocation(() => LUI03_Tree_Stump_Short, () => LUI03_Tree_Stump_Long);

        L01_Beach.AddLocation(() => L01_Beach_Short, () => L01_Beach_Long);
        L02_Dunes.AddLocation(() => L02_Dunes_Short, () => L02_Dunes_Long);
        L03_Bay.AddLocation(() => L03_Bay_Short, () => L03_Bay_Long);
        L04_Stone_Path.AddLocation(() => L04_Stone_Path_Short, () => L04_Stone_Path_Long);
        L05_Stone_Path_Cave.AddLocation(() => L05_Stone_Path_Cave_Short, () => L05_Stone_Path_Cave_Long);
        L06_Cave.AddLocation(() => L06_Cave_Short, () => L06_Cave_Long);
        L07_Beach_Ship.AddLocation(() => L07_Beach_Ship_Short, () => L07_Beach_Ship_Long);
        L08_Ship_Deck.AddLocation(() => L08_Ship_Deck_Short, () => L08_Ship_Deck_Long);
        L09_Ship_Below_Deck.AddLocation(() => L09_Ship_Below_Deck_Short, () => L09_Ship_Below_Deck_Long);
        L10_Captains_Cabin.AddLocation(() => L10_Captains_Cabin_Short, () => L10_Captains_Cabin_Long);
        L11_Jungle.AddLocation(() => L11_Jungle_Short, () => L11_Jungle_Long);
        L12_Jungle.AddLocation(() => L12_Jungle_Short, () => L12_Jungle_Long);
        L13_Jungle.AddLocation(() => L13_Jungle_Short, () => L13_Jungle_Long);
        L14_Jungle_Clearing.AddLocation(() => L14_Jungle_Clearing_Short, () => L14_Jungle_Clearing_Long);
        L15_Slope.AddLocation(() => L15_Slope_Short, () => L15_Slope_Long);
        L16_Hill.AddLocation(() => L16_Hill_Short, () => L16_Hill_Long);
        L17_River.AddLocation(() => L17_River_Short, () => L17_River_Long);
        L18_Outside_Pirates_Lair.AddLocation(() => L18_Outside_Pirates_Lair_Short, () => L18_Outside_Pirates_Lair_Long);
        L19_Inside_Pirates_Lair.AddLocation(() => L19_Inside_Pirates_Lair_Short, () => L19_Inside_Pirates_Lair_Long);
        L20_Lookout.AddLocation(() => L20_Lookout_Short, () => L20_Lookout_Long);
        L21_Boat_Shore.AddLocation(() => L21_Boat_Shore_Short, () => L21_Boat_Shore_Long);
        L22_Boat_Sea.AddLocation(() => L22_Boat_Sea_Short, () => L22_Boat_Sea_Long);
        L23_Shed.AddLocation(() => L23_Shed_Short, () => L23_Shed_Long);
        L24_Treehouse.AddLocation(() => L24_Treehouse_Short, () => L24_Treehouse_Long);
        L26_Lair.AddLocation(() => L26_Lair_Short, () => L26_Lair_Long);
        L27_Shaft.AddLocation(() => L27_Shaft_Short, () => L27_Shaft_Long);
        L28_Alien_HQ.AddLocation(() => L28_Alien_HQ_Short, () => L28_Alien_HQ_Long);
        L29_UFO.AddLocation(() => L29_UFO_Short, () => L29_UFO_Long);
        L30_Chamber.AddLocation(() => L30_Chamber_Short, () => L30_Chamber_Long);
        L31_Under_Water.AddLocation(() => L31_Under_Water_Short, () => L31_Under_Water_Long);
        L32_Crevice.AddLocation(() => L32_Crevice_Short, () => L32_Crevice_Long);
        L33_Valley_River.AddLocation(() => L33_Valley_River_Short, () => L33_Valley_River_Long);
        L34_Valley_Stoneplate.AddLocation(() => L34_Valley_Stoneplate_Short, () => L34_Valley_Stoneplate_Long);
        L35_Valley_Geyser.AddLocation(() => L35_Valley_Geyser_Short, () => L35_Valley_Geyser_Long);
        L36_Small_Hill.AddLocation(() => L36_Small_Hill_Short, () => L36_Small_Hill_Long);
        L37_Game_Over.AddLocation(() => L37_Game_Over_Short, () => L37_Game_Over_Long);
        L38_Valley_Center.AddLocation(() => L38_Valley_Center_Short, () => L38_Valley_Center_Long);
        L39_Startpoint.AddLocation(() => L39_Startpoint_Short, () => L39_Startpoint_Long);


        CaribbeanNightmare.L_Indoor.AddContainer(1000);
        CaribbeanNightmare.L_Outdoor.AddContainer(1000);

        L_Cellar.SetLocation(LocRef.In, CaribbeanNightmare.L_Indoor);
        L_Cellar.AddPicture("cellar01.jpg");
        L_Floor.AddPicture("floor01.jpeg");

        P_Me = new IFObject(LocRef.In, L01_Beach, Handle_P_Me);
        P_Me.AddNamesG(Sex.neuter, Article.none, N_G_Ich);
        P_Me.AddNamesE(Sex.neuter, Article.none, VN_E_I);
        P_Me.AddNamesS(Sex.neuter, Article.none, N_S_Yo);
        P_Me.AddSynNamesG(N_G_Mich, N_G_Mir, N_G_Dich);
        P_Me.AddSynNamesE(N_E_Me);
        P_Me.AddSynNamesS(VN_S_Mi);
        P_Me.AddPerson();
        P_Me.Probability = 0.1d;
        P_Me.AddContainer(10000);
        P_Me.AddDescription(() => Examine_P_Me);
        P_Me.IsMentionable = false;
        P_Me.SetDialogPartnerId( (TypeID) 101);
        L01_Beach.LocationProp.Visited = true;

#if UITEST
        P_Me.SetLocationSolo( LUI01_Forest );
#elif BETATEST
        P_Me.SetLocationSolo(L39_Startpoint);

#endif

        P_Exit = new IFObject(LocRef.In, I00_Zerotank);
        P_Exit.AddNamesG(Sex.male, Article.yes, N_G_Ausgang);
        P_Exit.AddNamesE(Sex.neuter, Article.yes, VN_E_Exit);
        P_Exit.AddNamesS(Sex.neuter, Article.yes, N_S_Salida);

        P_Exits = new IFObject(LocRef.In, I00_Zerotank);
        P_Exits.AddNamesG(Sex.male_pl, Article.yes, VN_G_Ausgaenge);
        P_Exits.AddNamesE(Sex.neuter_pl, Article.yes, VN_E_Exits);
        P_Exits.AddNamesS(Sex.neuter_pl, Article.yes, VN_S_Salidas);

        P_Paul = new IFObject(LocRef.In, L_Cellar, Handle_P_Paul);
        P_Paul.AddNamesG(Sex.male, Article.none, N_G_Paul);
        P_Paul.AddNamesE(Sex.male, Article.none, N_E_Paul);
        P_Paul.AddNamesS(Sex.male, Article.none, N_S_Paul);
        P_Paul.AddPerson();
        P_Paul.AddProperties(Property.talkable, Property.soundemitter, Property.barkable);
        P_Paul.SetController(DoPaul);
        P_Paul.SetDialogPartnerId((TypeID)102);
        // Mandatory step: Definition of CurrentChar
        CaribbeanNightmare.CurrentChar = CaribbeanNightmare.CurrentCharI = CaribbeanNightmare.CurrentCharYou = P_Me;

        // Cellar-Objects
        I_CL_Shelf = new IFObject(LocRef.In, L_Cellar, Handle_I_CL_Shelf, null, ObjectMetaType.background);
        I_CL_Shelf.AddNamesG(Sex.neuter, Article.yes, A_G_wackelig, N_G_Regal);
        I_CL_Shelf.AddNamesE(Sex.neuter, Article.yes, A_E_rickety, N_E_Shelf);
        I_CL_Shelf.AddNamesS(Sex.neuter, Article.yes, N_S_Estanteria, A_S_inestable);
        I_CL_Shelf.AddProperties(Property.pushable, Property.pullable, Property.climbable, Property.climbdownable, Property.climbupable, Property.climbinable, Property.climbonable, Property.climbthroughable, Property.cuttable, Property.moveable, Property.digable, Property.jumponable, Property.jumpinable, Property.jumpthroughable);
        I_CL_Shelf.AddContentOn(10);
        I_CL_Shelf.AddContentAt(10);
        I_CL_Shelf.AddContainer(10);
        I_CL_Shelf.AddContentBehind(10);
        I_CL_Shelf.AddContentUnder(10);

        I_CL_Door = new IFObject(LocRef.In, L_Cellar, Handle_I_CL_Door, null, ObjectMetaType.background);
        I_CL_Door.AddNamesG(Sex.female, Article.yes, A_G_hoelzern, N_G_Tuer);
        I_CL_Door.AddNamesE(Sex.female, Article.yes, A_E_wooden, N_E_Door);
        I_CL_Door.AddNamesS(Sex.female, Article.yes, N_S_Puerta, P_S_De, NA_S_madera);
        I_CL_Door.AddProperties(Property.closeableP1, Property.closed, Property.pushable, Property.pullable, Property.lockable, Property.pushtarget, Property.knockable, Property.usable, Property.usetarget);
        I_CL_Door.IsLocked = true;

        I_CL_Drawer = new IFObject(LocRef.In, L_Cellar, Handle_I_CL_Drawer, null, ObjectMetaType.background);
        I_CL_Drawer.AddNamesG(Sex.female, Article.yes, N_G_Schublade);
        I_CL_Drawer.AddNamesE(Sex.neuter, Article.yes, N_E_Drawer);
        I_CL_Drawer.AddNamesS(Sex.neuter, Article.yes, N_S_Cajon);
        I_CL_Drawer.AddContainer(10);
        I_CL_Drawer.AddProperties(Property.closeableP1, Property.closed, Property.pushable, Property.pullable, Property.throwtarget, Property.attachtarget, Property.throwtarget, Property.enterable, Property.beatable, Property.brushable, Property.chopable, Property.cleanable, Property.compareable);
        I_CL_Drawer.AddDescription(() => Examine_CL_Drawer);

        I_Bag = new IFObject(LocRef.In, I_CL_Drawer, Handle_I_Bag);
        I_Bag.AddNamesG(Sex.female, Article.yes, N_G_Tasche);
        I_Bag.AddNamesE(Sex.neuter, Article.yes, N_E_Bag);
        I_Bag.AddNamesS(Sex.neuter, Article.yes, N_S_Bolsa);
        I_Bag.AddContainer(10);
        I_Bag.AddProperties(Property.closeableP1, Property.closed, Property.takeable);
        I_Bag.Size = IFObject.SizeTypes.Small;

        I_Dial = new IFObject(LocRef.In, L_Cellar, Handle_I_Dial);
        I_Dial.AddNamesG(Sex.female, Article.yes, N_G_Scheibe);
        I_Dial.AddNamesE(Sex.neuter, Article.yes, N_E_Dial);
        I_Dial.AddNamesS(Sex.neuter, Article.yes, N_S_Dial);
        I_Dial.AddProperties(Property.turnable, Property.pushtool, Property.readable, Property.beatTool, Property.brushtool, Property.choptool, Property.cleantool, Property.comparetarget);
        I_Dial.AddDescription(() => Dial_Desc);

        // Floor-Objects
        I_FL_Door = new IFObject(LocRef.In, L_Cellar, Handle_I_FL_Door, null, ObjectMetaType.background);
        I_FL_Door.AddNamesG(Sex.female, Article.yes, A_G_hoelzern, A_G_gruen, N_G_Tuer);
        I_FL_Door.AddNamesE(Sex.female, Article.yes, A_E_wooden, A_E_green, N_E_Door);
        I_FL_Door.AddNamesS(Sex.female, Article.yes, N_S_Puerta, A_S_verde, P_S_De, NA_S_madera);
        I_FL_Door.AddProperties(Property.closeableP1, Property.closed, Property.lockable);
        I_CL_Door.AddDoor(I_FL_Door);
        I_FL_Door.AddDoor(I_CL_Door);

        // Mobile Objects
        I_Knife = new IFObject(LocRef.In, L_Cellar, Handle_I_Knife);
        I_Knife.AddNamesG(Sex.neuter, Article.yes, A_G_gelb, A_G_scharf, N_G_Messer);
        I_Knife.AddNamesE(Sex.neuter, Article.yes, A_E_ancient, A_E_yellow, A_E_sharp, N_E_Knife);
        I_Knife.AddNamesS(Sex.male, Article.yes, A_S_antigua, N_S_Cuchillo, A_S_amarilla, P_S_Y, A_S_afilada);
        I_Knife.AddProperties(Property.takeable, Property.drinkable, Property.soaktool, Property.cuttool, Property.attachtool, Property.breakable, Property.throwableP3);

        I_Pot_Plant = new IFObject(LocRef.In, L_Cellar);
        I_Pot_Plant.AddNamesG(Sex.female, Article.yes, A_G_gruen, N_G_Topfpflanze);
        I_Pot_Plant.AddSynNamesGPrio(NV_G_Pflanze);
        I_Pot_Plant.AddSynNamesG(N_G_Topf);
        I_Pot_Plant.AddNamesE(Sex.female, Article.yes, A_E_green, N_E_Pot, NV_E_Plant);
        I_Pot_Plant.AddNamesS(Sex.female, Article.yes, VN_S_Planta, A_S_verde, P_S_De, N_S_Maceta);
        I_Pot_Plant.AddDescription(() => Examine_Green_Potplant);
        I_Pot_Plant.AddProperties(Property.takeable, Property.plantableP1);
        I_Pot_Plant.Size = IFObject.SizeTypes.Medium;

        I_Pot_Plant_red = new IFObject(LocRef.In, I00_Zerotank);
        I_Pot_Plant_red.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Topfpflanze);
        I_Pot_Plant_red.AddSynNamesGPrio(NV_G_Pflanze);
        I_Pot_Plant_red.AddSynNamesG(N_G_Topf);
        I_Pot_Plant_red.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Pot, NV_E_Plant);
        I_Pot_Plant_red.AddNamesS(Sex.female, Article.yes, VN_S_Planta, A_S_roja, P_S_De, N_S_Maceta);
        I_Pot_Plant_red.AddProperties(Property.takeable, Property.plantableP1);
        I_Pot_Plant_red.Size = IFObject.SizeTypes.Medium;

        I_Pot_Plant_blue = new IFObject(LocRef.In, L_Cellar);
        I_Pot_Plant_blue.AddNamesG(Sex.female, Article.yes, A_G_blau, N_G_Topfpflanze);
        I_Pot_Plant_blue.AddSynNamesGPrio(NV_G_Pflanze);
        I_Pot_Plant_blue.AddSynNamesG(N_G_Topf);
        I_Pot_Plant_blue.AddNamesE(Sex.female, Article.yes, A_E_blue, N_E_Pot, NV_E_Plant);
        I_Pot_Plant_blue.AddNamesS(Sex.female, Article.yes, VN_S_Planta, A_S_azul, P_S_De, N_S_Maceta);
        I_Pot_Plant_blue.AddProperties(Property.takeable, Property.plantableP1);
        I_Pot_Plant_blue.Size = IFObject.SizeTypes.Medium;

        I_Plant_Pot = new IFObject(LocRef.In, L_Cellar);
        I_Plant_Pot.AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Blumentopf);
        I_Plant_Pot.AddSynNamesG(NV_G_Pflanze);
        I_Plant_Pot.AddSynNamesGPrio(N_G_Topf);
        I_Plant_Pot.AddNamesE(Sex.male, Article.yes, A_E_green, NV_E_Plant, N_E_Pot);
        I_Plant_Pot.AddNamesS(Sex.female, Article.yes, N_S_Maceta, A_S_verde );
        I_Plant_Pot.AddDescription(() => Examine_Green_Plantpot);
        I_Plant_Pot.SetTakeable();
        I_Plant_Pot.AddProperties(Property.takeable, Property.planttargetP1);
        I_Plant_Pot.Size = IFObject.SizeTypes.Medium;

        I_Plant_Pot_red = new IFObject(LocRef.In, L_Cellar);
        I_Plant_Pot_red.AddNamesG(Sex.male, Article.yes, A_G_rot, N_G_Blumentopf);
        I_Plant_Pot_red.AddSynNamesG(NV_G_Pflanze);
        I_Plant_Pot_red.AddSynNamesGPrio(N_G_Topf);
        I_Plant_Pot_red.AddNamesE(Sex.male, Article.yes, A_E_red, NV_E_Plant, N_E_Pot);
        I_Plant_Pot_red.AddNamesS(Sex.female, Article.yes, N_S_Maceta, A_S_roja);
        I_Plant_Pot_red.SetTakeable();
        I_Plant_Pot_red.AddProperties(Property.takeable, Property.planttargetP1);
        I_Plant_Pot_red.Size = IFObject.SizeTypes.Medium;

        I_Plant_Pot_blue = new IFObject(LocRef.In, L_Floor);
        I_Plant_Pot_blue.AddNamesG(Sex.male, Article.yes, A_G_blau, N_G_Blumentopf);
        I_Plant_Pot_blue.AddNamesS(Sex.female, Article.yes, N_S_Maceta, A_S_azul);
        I_Plant_Pot_blue.AddSynNamesG(NV_G_Pflanze);
        I_Plant_Pot_blue.AddSynNamesGPrio(N_G_Topf);
        I_Plant_Pot_blue.AddNamesE(Sex.male, Article.yes, A_E_blue, NV_E_Plant, N_E_Pot);
        I_Plant_Pot_blue.AddProperties(Property.takeable, Property.planttargetP1);
        I_Plant_Pot_blue.Size = IFObject.SizeTypes.Medium;


        I_Jacket = new IFObject(LocRef.In, I00_Zerotank);
        I_Jacket.AddNamesG(Sex.female, Article.yes, N_G_Jacke);
        I_Jacket.AddSynNamesG(A_G_blau);
        I_Jacket.AddNamesE(Sex.neuter, Article.yes, N_E_Jacket);
        I_Jacket.AddNamesS(Sex.female, Article.yes, N_S_Chaqueta);
        I_Jacket.AddProperties(Property.takeable, Property.dressableP1, Property.readtool, Property.attachable, Property.lightable, Property.searchable, Property.digtool);
        I_Jacket.Size = IFObject.SizeTypes.Large;

        I_Air = new IFObject(LocRef.In, CaribbeanNightmare.L_Indoor);
        I_Air.AddNamesG(Sex.female, Article.yes, N_G_Luft);
        I_Air.AddNamesE(Sex.neuter, Article.yes, N_E_Air);
        I_Air.AddNamesS(Sex.male, Article.yes, N_S_Aire);

        K_Red_Coins = new IFKind();
        K_Blue_Coins = new IFKind();
        K_Cookies = new IFKind();

        I_Red_Coin1 = new IFObject(LocRef.In, I00_Zerotank);
        I_Red_Coin1.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        I_Red_Coin1.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        I_Red_Coin1.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja );
        I_Red_Coin1.AddProperties(Property.takeable);
        I_Red_Coin1.AddCountableG(5, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        I_Red_Coin1.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        I_Red_Coin1.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        I_Red_Coin2 = new IFObject(LocRef.In, L_Cellar);
        I_Red_Coin2.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        I_Red_Coin2.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        I_Red_Coin2.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        I_Red_Coin2.AddProperties(Property.takeable);
        I_Red_Coin2.AddCountableG(12, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        I_Red_Coin2.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        I_Red_Coin2.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        IFObject temp;
        temp = new IFObject(LocRef.In, I_CL_Shelf);
        temp.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        temp.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        temp.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        temp.AddProperties(Property.takeable);
        temp.AddCountableG(1, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        temp.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        temp.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        temp = new IFObject(LocRef.On, I_CL_Shelf);
        temp.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        temp.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        temp.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        temp.AddProperties(Property.takeable);
        temp.AddCountableG(3, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        temp.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        temp.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        temp = new IFObject(LocRef.At, I_CL_Shelf);
        temp.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        temp.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        temp.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        temp.AddProperties(Property.takeable);
        temp.AddCountableG(1, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        temp.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        temp.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        temp = new IFObject(LocRef.Behind, I_CL_Shelf);
        temp.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        temp.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        temp.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        temp.AddProperties(Property.takeable);
        temp.AddCountableG(1, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        temp.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        temp.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        temp = new IFObject(LocRef.Under, I_CL_Shelf);
        temp.AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Muenze);
        temp.AddNamesE(Sex.female, Article.yes, A_E_red, N_E_Coin);
        temp.AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_roja);
        temp.AddProperties(Property.takeable);
        temp.AddCountableG(1, K_Red_Coins, Sex.female_pl, Article.yes, A_G_rot, N_G_Muenzen);
        temp.AddCountableE(Sex.female_pl, Article.yes, A_E_red, N_E_Coins);
        temp.AddCountableS(Sex.female_pl, Article.yes, N_S_Monedas, A_S_roja);

        I_Cookies = new IFObject(LocRef.In, L_Cellar, Handle_I_Cookies);
        I_Cookies.AddNamesG(Sex.male, Article.yes, A_G_lecker, N_G_Keks);
        I_Cookies.AddNamesE(Sex.male, Article.yes, A_E_delicious, N_E_Cookie);
        I_Cookies.AddNamesS(Sex.female, Article.yes, N_S_Galleta, A_S_deliciosa );
        I_Cookies.AddProperties(Property.takeable, Property.eatable);
        I_Cookies.AddCountableG(12, K_Cookies, Sex.neuter_pl, Article.yes, A_G_lecker, N_G_Kekse);
        I_Cookies.AddCountableE(Sex.neuter_pl, Article.yes, A_E_delicious, N_E_Cookies);
        I_Cookies.AddCountableE(Sex.female_pl, Article.yes, N_S_Galletas, A_S_deliciosa);

        I_Key = new IFObject(LocRef.In, L_Cellar);
        I_Key.AddNamesG(Sex.male, Article.yes, A_G_rostig, N_G_Schluessel);
        I_Key.AddNamesE(Sex.male, Article.yes, A_E_rusty, N_E_Key);
        I_Key.AddNamesS(Sex.female, Article.yes, N_S_Llave, A_S_oxidada);
        I_Key.AddProperties(Property.takeable, Property.key, Property.lighter, Property.searchtool, Property.usable, Property.usetarget);

         IUI01_Forest = new IFObject(LocRef.In, LUI01_Forest)
        .AddNamesG(Sex.male, Article.yes, N_G_Wald)
        .AddNamesE(Sex.male, Article.yes, N_E_Forest)
        .AddNamesS(Sex.male, Article.yes, N_S_Bosque)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI01_Forest);

        IUI01_Roadside = new IFObject(LocRef.In, LUI01_Forest)
        .AddNamesG(Sex.male, Article.yes, N_G_Wegesrand)
        .AddNamesE(Sex.male, Article.yes, N_E_Roadside)
        .AddNamesS(Sex.male, Article.yes, N_S_Borde, P_S_De, Art_S_El, N_S_Camino)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI01_Roadside);

        IUI01_Path = new IFObject(LocRef.In, LUI01_Forest, Handle_IUI01_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.male, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
        .SetBackground(true)
        .AddProperties(Property.followable )
        .AddDescription(() => Examine_IUI01_Path);

        IUI01_Grass = new IFObject(LocRef.In, LUI01_Forest)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Waldgras)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Forest, N_E_Grass)
        .AddNamesS(Sex.female, Article.yes, N_S_Hierba, P_S_De, Art_S_El, N_S_Bosque)
        .AddSynNamesG( N_G_Gras)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI01_Grass);

        IUI01_Oaktree = new IFObject(LocRef.In, LUI01_Forest, Handle_IUI01_Oaktree )
        .AddNamesG(Sex.female, Article.yes, N_G_Eiche)
        .AddNamesE(Sex.female, Article.yes, N_E_Oak, N_E_Tree)
        .AddNamesS(Sex.male, Article.yes, N_S_Roble )
        .AddSynNamesE(VN_E_Bark)
        .SetBackground(true)
        .AddProperties( Property.climbable, Property.climbupableP3)
        .AddDescription(() => Examine_IUI01_Oaktree);

        IUI01_Anthill = new IFObject(LocRef.In, LUI01_Forest, Handle_IUI01_Anthill)
        .AddNamesG(Sex.female, Article.yes, N_G_Ameisenhaufen)
        .AddNamesE(Sex.female, Article.yes, N_E_Ant, N_E_Hill)
        .AddNamesS(Sex.male, Article.yes, N_S_Hormiguero)
        .AddSynNamesG( N_G_Haufen )
         .AddSynNamesE(N_E_Anthill)
       .SetBackground(true)
        .AddProperties( Property.digable)
        .AddContentOn(1)
        .AddDescription(() => Examine_IUI01_Anthill);

        IUI01_Ants = new IFObject(LocRef.In, LUI01_Forest, Handle_IUI01_Ants)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Ameisen)
        .AddNamesE(Sex.female_pl, Article.yes, N_E_Ants)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Hormigas)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties(Property.strokeable, Property.eatable, Property.touchable )
        .AddDescription(() => Examine_IUI01_Ants);

        IUI02_Path = new IFObject(LocRef.In, LUI02_In_Front_Hut, Handle_IUI02_Path)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
        .SetBackground(true)
        .AddProperties(Property.followable)
        .AddDescription(() => Examine_IUI02_Path);

        IUI02_Forest = new IFObject(LocRef.In, LUI02_In_Front_Hut)
        .AddNamesG(Sex.male, Article.yes, N_G_Wald)
        .AddNamesE(Sex.male, Article.yes, N_E_Forest)
        .AddNamesS(Sex.male, Article.yes, N_S_Bosque)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_IUI02_Forest);

        IUI02_Hut = new IFObject(LocRef.In, LUI02_In_Front_Hut)
        .AddNamesG(Sex.female, Article.yes, N_G_Huette)
        .AddNamesE(Sex.female, Article.yes, N_E_Hut)
        .AddNamesS(Sex.female, Article.yes, N_S_Choza)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI02_Hut);

        IUI02_Thicket = new IFObject(LocRef.In, LUI02_In_Front_Hut)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Dickicht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Thicket)
        .AddNamesS(Sex.male, Article.yes, N_S_Matorral)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_IUI02_Thicket);

        IUI02_Door = new IFObject(LocRef.In, LUI02_In_Front_Hut, Handle_IUI02_Door )
        .AddNamesG(Sex.female, Article.yes, N_G_Tuer)
        .AddNamesE(Sex.female, Article.yes, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties( Property.closeableP1, Property.closed, Property.knockable)
        .AddDescription(() => Examine_IUI02_Door);

        IUI02_Gingerbread = new IFObject(LocRef.In, LUI02_In_Front_Hut, Handle_IUI02_Gingerbread )
        .AddNamesG(Sex.male, Article.yes, N_G_Lebkuchen)
        .AddNamesE(Sex.male, Article.yes, N_E_Gingerbread)
        .AddNamesS(Sex.male, Article.yes, N_S_Pan, P_S_De, N_S_Jengibre)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties( Property.eatable, Property.breakable)
        .AddDescription(() => Examine_IUI02_Gingerbread);

        IUI02_Voice = new IFObject(LocRef.In, LUI02_In_Front_Hut)
        .AddNamesG(Sex.female, Article.yes, N_G_Stimme)
        .AddNamesE(Sex.female, Article.yes, N_E_Voice)
        .AddNamesS(Sex.female, Article.yes, N_S_Voz)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_IUI02_Voice);

        IUI03_Path = new IFObject(LocRef.In, LUI03_Tree_Stump, Handle_IUI03_Path)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.neuter, Article.yes, N_S_Sendero)
        .SetBackground(true)
        .AddProperties(Property.followable)
        .AddDescription(() => Examine_IUI03_Path);

        IUI03_Forest = new IFObject(LocRef.In, LUI03_Tree_Stump)
        .AddNamesG(Sex.male, Article.yes, N_G_Wald)
        .AddNamesE(Sex.male, Article.yes, N_E_Forest)
        .AddNamesS(Sex.male, Article.yes, N_S_Bosque)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI03_Forest);

        IUI03_Trees = new IFObject(LocRef.In, LUI03_Tree_Stump)
        .AddNamesG(Sex.male, Article.yes, N_G_Baeume)
        .AddNamesE(Sex.male, Article.yes, N_E_Trees)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arboles)
        .AddSynNamesE(VN_E_Bark)
        .SetBackground(true)
        .AddProperties( Property.climbupable, Property.climbable )
        .AddDescription(() => Examine_IUI03_Trees);

        IUI03_Tree_Stump = new IFObject(LocRef.In, LUI03_Tree_Stump)
        .AddNamesG(Sex.male, Article.yes, N_G_Baumstumpf)
        .AddNamesE(Sex.male, Article.yes, N_E_Tree, N_E_Stump)
        .AddNamesS(Sex.male, Article.yes, N_S_Tocon )
        .AddSynNamesE(VN_E_Bark)
        .AddSynNamesG( N_G_Stumpf)
        .SetBackground(true)
        .AddDescription(() => Examine_IUI03_Tree_Stump);

        IUI03_Hole = new IFObject(LocRef.In, LUI03_Tree_Stump)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero)
        .SetBackground(true)
        .AddContainer(10)
        .AddDescription(() => Examine_IUI03_Hole);

        IUI00_Key = new IFObject(LocRef.On, IUI01_Anthill, Handle_IUI00_Key, Handle_IUI00_Key )
         .AddNamesG(Sex.male, Article.yes, N_G_Schluessel)
         .AddNamesE(Sex.male, Article.yes, N_E_Key)
         .AddNamesS(Sex.female, Article.yes, N_S_Llave)
         .AddDescriptionLoc(() => LocDesc_IUI00_Key)
         .AddProperties( Property.takeable, Property.key)
         .AddDescription(() => Examine_IUI00_Key);

        IUI00_Golden_Box = new IFObject(LocRef.In, IUI03_Hole )
        .AddNamesG(Sex.neuter, Article.yes, A_G_golden, N_G_Kaestchen)
        .AddNamesE(Sex.neuter, Article.yes, A_E_golden, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, A_S_dorada)
         .AddProperties(Property.takeable, Property.closeableP1, Property.closed, Property.lockable )
         .AddLock( IUI00_Key)
         .AddContainer(1)
        .AddDescription(() => Examine_IUI00_Golden_Box);
        IUI00_Golden_Box.IsLocked = true;

        IUI00_Golden_Coin = new IFObject(LocRef.In, IUI00_Golden_Box)
        .AddNamesG(Sex.neuter, Article.yes, A_G_golden, N_G_Muenze)
        .AddNamesE(Sex.neuter, Article.yes, A_E_golden, N_E_Coin)
        .AddNamesS(Sex.female, Article.yes, N_S_Moneda, A_S_dorada)
         .AddProperties(Property.takeable)
        .AddDescription(() => Examine_IUI00_Golden_Coin);


        I_CL_Door.AddLock(I_Key);
        I_FL_Door.AddLock(I_Key);

        Test_Dialog = new IFToken();
        Brown_Standard = new IFToken();
        Parrot_Standard = new IFToken();
        Dynamic_Ghostpirate_Standard = new IFToken();
        Beardy_Ghostpirate_Standard = new IFToken();
        Diary_Standard = new IFToken();
        Door_Standard = new IFToken();
        Big_Zombie_Standard = new IFToken();
        Small_Zombie_Standard = new IFToken();
        Monkey_Standard = new IFToken();
        Console_Standard = new IFToken();
        Skeletons_Standard = new IFToken();

        ST_Dial_Number = new IFStatus(7);
        ST_Witch = new IFStatus();
        ST_Total = new IFStatus(5);
        ST_L07_Rope_Pulled = new IFStatus();
        ST_Try_Bench_Cut = new IFStatus();
        ST_Try_Hole = new IFStatus();
        ST_Try_Take_Leaves = new IFStatus();
        ST_Try_Take_Drift_Bottle = new IFStatus();
        ST_Try_L07_Rope_Pulled = new IFStatus();
        ST_Waterfall_Removed = new IFStatus();
        ST_Jacket_Try = new IFStatus();
        ST_Waterfall_Try = new IFStatus();
        ST_Book_Box_Open_Try = new IFStatus();
        ST_Vegetarian_Book = new IFStatus();
        ST_Brown_Bow_Know = new IFStatus();
        ST_Examine_Insects = new IFStatus();
        ST_Try_Take_Bow = new IFStatus();
        ST_Tin_Bowl_Taken = new IFStatus();
        ST_Leaves_Removed = new IFStatus();
        ST_Cave_Entered = new IFStatus();
        ST_String_Untied = new IFStatus();
        ST_Door_Password = new IFStatus();
        ST_Door_Password_Try = new IFStatus();
        ST_Door_Password_Request = new IFStatus();
        ST_Parrot_Talk = new IFStatus();
        ST_Word1 = new IFStatus();
        ST_Word2 = new IFStatus();
        ST_Ghostpirates_Talk = new IFStatus();
        ST_Microspikes = new IFStatus();
        ST_Round_Door = new IFStatus();
        ST_Round_Door_Dialog = new IFStatus();
        ST_Pulser_Know = new IFStatus();
        ST_Shed_Blocked = new IFStatus();
        ST_Big_Zombie = new IFStatus();
        ST_Try_Take_Blaster_Box = new IFStatus();
        ST_Read_Book = new IFStatus();
        ST_Read_Crooked_Gravecross = new IFStatus();
        ST_Take_Plastic_Bucket = new IFStatus();
        ST_Code_Console = new IFStatus();
        ST_Doubloon_Examined = new IFStatus();
        ST_Code_Console_Know = new IFStatus();
        ST_Pennant_Know = new IFStatus();
        ST_New_Boxes_Grotto = new IFStatus();
        ST_Skull_Loaded = new IFStatus();
        ST_Ufo_Hint = new IFStatus();
        ST_String_Palms = new IFStatus();
        ST_Grass_Slippery = new IFStatus();
        ST_Stripes_Ship_Mast = new IFStatus();
        ST_Stripes_Ship_Wheel = new IFStatus();
        ST_Rope_Ufo = new IFStatus();
        ST_Fuel_Empty = new IFStatus();
        ST_Treasure_Allowed = new IFStatus();
        ST_Try_Stoneplate = new IFStatus();
        ST_Poetry_Puzzle = new IFStatus();
        ST_Poetry_Sentence1 = new IFStatus();
        ST_Poetry_Sentence2 = new IFStatus();
        ST_Poetry_Sentence3 = new IFStatus();
        ST_Poetry_Sentence4 = new IFStatus();
        ST_Parotti_Try_Take = new IFStatus();
        ST_Tub_Filled = new IFStatus();
        ST_Dance = new IFStatus();
        ST_Tank_Filled = new IFStatus();
        ST_Path_Crevice_Try = new IFStatus();
        ST_Monkey_Exhausted = new IFStatus();
        ST_Try_Take_Fish = new IFStatus();
        ST_View_Smartwatch = new IFStatus();
        ST_Big_Zombie_Watch = new IFStatus();
        ST_Mountain_Visited = new IFStatus();
        ST_Climb_Slope_Try = new IFStatus();
        ST_Sluice_Gate_Try = new IFStatus();
        ST_Climb_Lookout_Try = new IFStatus();
        ST_Curtz_Know = new IFStatus();
        ST_Curtz_Know_Parrot = new IFStatus();
        ST_Curtz_Know_Cross = new IFStatus();
        ST_Alien_HQ_Visit = new IFStatus();
        ST_Curtz_Info = new IFStatus();
        ST_Merch_Mania = new IFStatus();
        ST_Brown_Know = new IFStatus();
        ST_Alien_Know = new IFStatus();
        ST_UFO_Know = new IFStatus();
        ST_Log_Read = new IFStatus();
        ST_Tekkno_Silent = new IFStatus();
        ST_Tekkno_Shelf_Active = new IFStatus();
        ST_Watch_Dunes = new IFStatus();
        ST_Watch_Desire = new IFStatus();
        ST_Boat_Tried = new IFStatus();
        ST_Listen_Big_Windhole = new IFStatus();
        ST_First_Clearing = new IFStatus();
        ST_First_Camp = new IFStatus();
        ST_First_Dunes = new IFStatus();
        ST_Monkey_Nonexhausted = new IFStatus();
        ST_Zombie_Talk = new IFStatus();
        ST_Try_Climb_Treehouse = new IFStatus();

        SC_Arrow_Note_Pulled = new IFScore(ScoreVal.Simple, () => Score_Arrow_Note_Pulled, (TypeID) 1);
        SC_Bamboo_Stick = new IFScore(ScoreVal.Easy, () => Score_Bamboo_Stick, (TypeID)2);
        SC_Chest_Found = new IFScore(ScoreVal.Simple, () => Score_Chest_Found, (TypeID)3);
        SC_Climb_Slope = new IFScore(ScoreVal.Mediocre, () => Score_Climb_Slope, (TypeID)4);
        SC_Hat_Taken = new IFScore(ScoreVal.Easy, () => Score_Hat_Taken, (TypeID)5);
        SC_Microspikes_Taken = new IFScore(ScoreVal.Easy, () => Score_Microspikes_Taken, (TypeID)6);
        SC_Microspikes_Worn = new IFScore(ScoreVal.Easy, () => Score_Microspikes_Worn, (TypeID)7);

        SC_Can_Taken = new IFScore(ScoreVal.Easy, () => Score_Can_Taken, (TypeID)8);
        SC_Fish_Taken = new IFScore(ScoreVal.Simple, () => Score_Fish_Taken, (TypeID)9);
        SC_Coconut_Found = new IFScore(ScoreVal.Simple, () => Score_Coconut_Found, (TypeID)10);
        SC_Coconut_Taken = new IFScore(ScoreVal.Easy, () => Score_Coconut_Taken, (TypeID)11);
        SC_Treehouse_Found = new IFScore(ScoreVal.Mediocre, () => Score_Treehouse_Found, (TypeID)12);
        SC_Snake_scared_away = new IFScore(ScoreVal.Advanced, () => Score_Snake_scared_away, (TypeID)13);
        SC_Treehouse_Entered = new IFScore(ScoreVal.Simple, () => Score_Treehouse_Entered, (TypeID)14);
        SC_Crowbar_Taken = new IFScore(ScoreVal.Easy, () => Score_Crowbar_Taken, (TypeID)15);
        SC_Parrot_Info = new IFScore(ScoreVal.Simple, () => Score_Parrot_Info, (TypeID)16);
        SC_Waterfall_Redirected = new IFScore(ScoreVal.Mediocre, () => Score_Waterfall_Redirected, (TypeID)17);
        SC_Cave_Entered = new IFScore(ScoreVal.Mediocre, () => Score_Cave_Entered, (TypeID)18);
        SC_Open_Box = new IFScore(ScoreVal.Simple, () => Score_Open_Box, (TypeID)19);
        SC_Book_Taken = new IFScore(ScoreVal.Easy, () => Score_Book_Taken, (TypeID)20);
        SC_Bow_Taken = new IFScore(ScoreVal.Easy, () => Score_Bow_Taken, (TypeID)21);
        SC_String_untied = new IFScore(ScoreVal.Simple, () => Score_String_untied, (TypeID)22);
        SC_Arrow_String = new IFScore(ScoreVal.Simple, () => Score_Arrow_String, (TypeID)23);
        SC_Rope_End_Shot = new IFScore(ScoreVal.Mediocre, () => Score_Rope_End_Shot, (TypeID)24);
        SC_Rope_End_Pulled = new IFScore(ScoreVal.Mediocre, () => Score_Rope_End_Pulled, (TypeID)25);
        SC_Ship_Entered = new IFScore(ScoreVal.Simple, () => Score_Ship_Entered, (TypeID)26);
        SC_Panel_Moved = new IFScore(ScoreVal.Mediocre, () => Score_Panel_Moved, (TypeID)27);
        SC_Diary_Taken = new IFScore(ScoreVal.Easy, () => Score_Diary_Taken, (TypeID)28);
        SC_Trumpet_Taken = new IFScore(ScoreVal.Easy, () => Score_Trumpet_Taken, (TypeID)29);
        SC_Password_Found = new IFScore(ScoreVal.Advanced, () => Score_Password_Found, (TypeID)30);
        SC_Password_Used = new IFScore(ScoreVal.Mediocre, () => Score_Password_Used, (TypeID)31);
        SC_Veggie_Book_Given = new IFScore(ScoreVal.Mediocre, () => Score_Veggie_Book_Given, (TypeID)32);
        SC_Chapter_1_Finished = new IFScore(ScoreVal.Complex, () => Score_Chapter_1_Finished, (TypeID)33);

        SC_Ligher_Received = new IFScore(ScoreVal.Simple, () => Score_Lighter_Received, (TypeID)34);
        SC_Sack_Taken = new IFScore(ScoreVal.Easy, () => Score_Sack_Taken, (TypeID)35);
        SC_Watch_Thrown = new IFScore(ScoreVal.Mediocre, () => Score_Watch_Thrown, (TypeID)36);
        SC_Rake_Taken = new IFScore(ScoreVal.Easy, () => Score_Rake_Taken, (TypeID)37);
        SC_Watch_Zombie = new IFScore(ScoreVal.Advanced, () => Score_Watch_Zombie, (TypeID)38);
        SC_Sack_Leaves = new IFScore(ScoreVal.Mediocre, () => Score_Sack_Leaves, (TypeID)39);
        SC_Leaves_Mast = new IFScore(ScoreVal.Mediocre, () => Score_Leaves_Mast, (TypeID)40);
        SC_Rum_Taken = new IFScore(ScoreVal.Simple, () => Score_Rum_Taken, (TypeID)41);
        SC_Book_Opened = new IFScore(ScoreVal.Simple, () => Score_Book_Opened, (TypeID)42);
        SC_Gravecross_Removed = new IFScore(ScoreVal.Mediocre, () => Score_Gravecross_Removed, (TypeID)43);
        SC_Hole_Enlarged = new IFScore(ScoreVal.Simple, () => Score_Hole_Enlarged, (TypeID)44);
        SC_Bucket_Taken = new IFScore(ScoreVal.Simple, () => Score_Bucket_Taken, (TypeID)45);
        SC_Bucket_Filled = new IFScore(ScoreVal.Simple, () => Score_Bucket_Filled, (TypeID)46);
        SC_Rum_Leaves = new IFScore(ScoreVal.Mediocre, () => Score_Rum_Leaves, (TypeID)47);
        SC_Leaves_Burning = new IFScore(ScoreVal.Complex, () => Score_Leaves_Burning, (TypeID)48);
        SC_Lookout_Entered = new IFScore(ScoreVal.Mediocre, () => Score_Lookout_Entered, (TypeID)49);
        SC_Pulser_Taken = new IFScore(ScoreVal.Mediocre, () => Score_Pulser_Taken, (TypeID)50);
        SC_Doubloon_Taken = new IFScore(ScoreVal.Simple, () => Score_Doubloon_Taken, (TypeID)51);
        SC_Skull_Taken = new IFScore(ScoreVal.Easy, () => Score_Skull_Taken, (TypeID)52);
        SC_Skull_Loaded = new IFScore(ScoreVal.Simple, () => Score_Skull_Loaded, (TypeID)53);
        SC_Skull_Activated = new IFScore(ScoreVal.Simple, () => Score_Skull_Activated, (TypeID)54);
        SC_Jacket_Received = new IFScore(ScoreVal.Advanced, () => Score_Jacket_Received, (TypeID)55);
        SC_Parotti_Friends = new IFScore(ScoreVal.Complex, () => Score_Parotti_Friends, (TypeID)56);
        SC_Pennant_Received = new IFScore(ScoreVal.Mediocre, () => Score_Pennant_Received, (TypeID)57);
        SC_Code_Received = new IFScore(ScoreVal.Simple, () => Score_Code_Received, (TypeID)58);
        SC_Code_Entered = new IFScore(ScoreVal.Mediocre, () => Score_Code_Entered, (TypeID)59);
        SC_Chapter_2_Finished = new IFScore(ScoreVal.Complex, () => Score_Chapter_2_Finished, (TypeID)60);

        SC_Metal_Bucket_Taken = new IFScore(ScoreVal.Simple, () => Score_Metal_Bucket_Taken, (TypeID)61);
        SC_Pour_Goo_Grass = new IFScore(ScoreVal.Mediocre, () => Score_Pour_Goo_Grass, (TypeID)62);
        SC_Attach_String_Palms = new IFScore(ScoreVal.Mediocre, () => Score_Attach_String_Palms, (TypeID)63);
        SC_Arm_Lost = new IFScore(ScoreVal.Advanced, () => Score_Arm_Lost, (TypeID)64);
        SC_Arm_Taken = new IFScore(ScoreVal.Simple, () => Score_Arm_Taken, (TypeID)65);
        SC_Watch_Taken_Second = new IFScore(ScoreVal.Mediocre, () => Score_Watch_Taken_Second, (TypeID)66);
        SC_Racket_Taken = new IFScore(ScoreVal.Simple, () => Score_Racket_Taken, (TypeID)67);
        SC_Clinge_Taken = new IFScore(ScoreVal.Simple, () => Score_Clinge_Taken, (TypeID)68);
        SC_Clinge_Cleaned = new IFScore(ScoreVal.Mediocre, () => Score_Clinge_Cleaned, (TypeID)69);
        SC_Paddle_Built = new IFScore(ScoreVal.Advanced, () => Score_Paddle_Built, (TypeID)70);
        SC_Paddle_Boat = new IFScore(ScoreVal.Mediocre, () => Score_Paddle_Boat, (TypeID)71);
        SC_Dig_Sand = new IFScore(ScoreVal.Mediocre, () => Score_Dig_Sand, (TypeID)72);
        SC_Sunsail_Strips = new IFScore(ScoreVal.Mediocre, () => Score_Sunsail_Strips, (TypeID)73);
        SC_Sail_Strips = new IFScore(ScoreVal.Mediocre, () => Score_Sail_Strips, (TypeID)74);
        SC_Strips_Tied = new IFScore(ScoreVal.Simple, () => Score_Strips_Tied, (TypeID)75);
        SC_Strips_Rope = new IFScore(ScoreVal.Mediocre, () => Score_Strips_Rope, (TypeID)76);
        SC_UFO_Attached = new IFScore(ScoreVal.Mediocre, () => Score_UFO_Attached, (TypeID)77);
        SC_UFO_Pulled = new IFScore(ScoreVal.Mindblowing, () => Score_UFO_Pulled, (TypeID)78);
        SC_UFO_Opened = new IFScore(ScoreVal.Simple, () => Score_UFO_Opened, (TypeID)79);
        SC_Leaf_Extinguished = new IFScore(ScoreVal.Simple, () => Score_Leaf_Extinguished, (TypeID)80);
        SC_Rake_Leaves = new IFScore(ScoreVal.Simple, () => Score_Rake_Leaves, (TypeID)81);
        SC_Chapter_3_Finished = new IFScore(ScoreVal.Complex, () => Score_Chapter_3_Finished, (TypeID)82);
        SC_Door_Open = new IFScore(ScoreVal.Advanced, () => Score_Door_Opened, (TypeID)83);

        SC_Flashlight_Taken = new IFScore(ScoreVal.Simple, () => Score_Flashlight_Taken, (TypeID)84);
        SC_Bush_Path_Found = new IFScore(ScoreVal.Mediocre, () => Score_Bush_Path_Found, (TypeID)85);
        SC_Treasure_Map_Taken = new IFScore(ScoreVal.Mediocre, () => Score_Treasure_Map_Taken, (TypeID)86);
        SC_Crevice_Found = new IFScore(ScoreVal.Advanced, () => Score_Crevice_Found, (TypeID)87);
        SC_Valley_Entered = new IFScore(ScoreVal.Mediocre, () => Score_Valley_Entered, (TypeID)88);
        SC_Suit_Taken = new IFScore(ScoreVal.Easy, () => Score_Suit_Taken, (TypeID)89);
        SC_Algae_Taken = new IFScore(ScoreVal.Simple, () => Score_Algae_Taken, (TypeID)90);
        SC_Chat_Skeletons = new IFScore(ScoreVal.Mediocre, () => Score_Chat_Skeletons, (TypeID)91);
        SC_Suit_Algae = new IFScore(ScoreVal.Mediocre, () => Score_Suit_Algae, (TypeID)92);
        SC_Return_From_Valley = new IFScore(ScoreVal.Advanced, () => Score_Return_From_Valley, (TypeID)93);
        SC_Found_Sentence1 = new IFScore(ScoreVal.Mediocre, () => Score_Found_Sentence1, (TypeID)94);
        SC_Found_Sentence2 = new IFScore(ScoreVal.Mediocre, () => Score_Found_Sentence2, (TypeID)95);
        SC_Found_Sentence3 = new IFScore(ScoreVal.Mediocre, () => Score_Found_Sentence3, (TypeID)96);
        SC_Found_Sentence4 = new IFScore(ScoreVal.Mediocre, () => Score_Found_Sentence4, (TypeID)97);
        SC_Drift_Bottle_Taken = new IFScore(ScoreVal.Mediocre, () => Score_Drift_Bottle_Taken, (TypeID)98);
        SC_Rag_Taken = new IFScore(ScoreVal.Simple, () => Score_Rag_Taken, (TypeID)99);
        SC_Hole_Reduced = new IFScore(ScoreVal.Mediocre, () => Score_Hole_Reduced, (TypeID)100);
        SC_Danced_Well = new IFScore(ScoreVal.Complex, () => Score_Danced_Well, (TypeID)101);
        SC_Treasure_Found = new IFScore(ScoreVal.Mediocre, () => Score_Treasure_Found, (TypeID)102);
        SC_Treasure_Taken = new IFScore(ScoreVal.Advanced, () => Score_Treasure_Taken, (TypeID)103);
        SC_Canister_Taken = new IFScore(ScoreVal.Complex, () => Score_Canister_Taken, (TypeID)103);
        SC_UFO_Fueled = new IFScore(ScoreVal.Mediocre, () => Score_UFO_Fueled, (TypeID)104);
        SC_Chapter_4_Finished = new IFScore(ScoreVal.Mindblowing, () => Score_Chapter_4_Finished, (TypeID)105);
        SC_Stone_Door = new IFScore(ScoreVal.Simple, () => Score_Stone_Door_Opened, (TypeID)106);
        SC_Pirate_Look = new IFScore(ScoreVal.Mediocre, () => Score_Pirate_Look, (TypeID)107);
        SC_Diary_Parrot = new IFScore(ScoreVal.Mediocre, () => Score_Diary_Parrot, (TypeID)108);
        SC_Protein_Bar_Taken  = new IFScore(ScoreVal.Simple, () => Score_Protein_Bar_Taken, (TypeID)109);
        SC_Blaster_Thrown = new IFScore(ScoreVal.Simple, () => Score_Blaster_Thrown, (TypeID)110);
        SC_Blaster_Taken = new IFScore(ScoreVal.Easy, () => Score_Blaster_Taken, (TypeID)111);
        SC_Blaster_Placed = new IFScore(ScoreVal.Simple, () => Score_Blaster_Placed, (TypeID)112);
        SC_Protein_Bar_Given = new IFScore(ScoreVal.Simple, () => Score_Protein_Bar_Given, (TypeID)113);
        SC_Watch_Found = new IFScore(ScoreVal.Simple, () => Score_Watch_Found, (TypeID)114);
        SC_Winchline_Extended = new IFScore(ScoreVal.Mediocre, () => Score_Winchline_Extended, (TypeID)115);


        CH_01 = new IFChapter(1, () => Chapter_01 );
        CH_02 = new IFChapter(2, () => Chapter_02 );
        CH_03 = new IFChapter(3, () => Chapter_03 );
        CH_04 = new IFChapter(4, () => Chapter_04 );

        GG.CurrentChapter = CH_01.Id;
        GG.LatestLocId = P_Me.Location.Id;
        GG.PlayerName = Player_Name_Anonymous;

        // Das muss auf jeden Fall noch aufgeräumt werden
        if (GG.IFInputList.IT.Count > 0)
            GG.IFInputList.IT[0].Chapter = CH_01.No;


        L_Cellar.TargetNorth(L_Floor, I_CL_Door);
        L_Floor.TargetSouth(L_Cellar, I_FL_Door);


        I00_Zerotank = new IFObject(LocRef.In, Hero, Handle_I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_fragwuerdig, N_G_Nullbehaelter)
        .AddNamesE(Sex.neuter, Article.yes, A_E_questionable, N_E_Zerotank)
        .AddNamesS(Sex.male, Article.yes, N_S_Recipiente, P_S_De, N_S_Cero, A_S_dudosa )
        .AddProperties(Property.closeableP1, Property.closed, Property.usable)
        .SetMCInvis()
        .AddContainer(1000);
        I00_Zerotank.IsMentionable = false;

        I00_Zerotank2 = new IFObject(LocRef.In, Hero, Handle_I00_Zerotank2)
        .AddNamesG(Sex.male, Article.yes, A_G_verdaechtig, N_G_Nullbehaelter)
        .AddNamesE(Sex.neuter, Article.yes, A_E_suspicious, N_E_Zerotank)
        .AddNamesS(Sex.male, Article.yes, N_S_Recipiente, P_S_De, N_S_Cero, A_S_sospechosa)
        .AddProperties(Property.closeableP1, Property.closed)
        .SetMCInvis()
        .AddContainer(1000);
        I00_Zerotank2.IsMentionable = false;

        I00_Zerotank3 = new IFObject(LocRef.In, Hero)
        .AddNamesG(Sex.male, Article.yes, A_G_schaebig, N_G_Nullbehaelter)
        .AddNamesE(Sex.neuter, Article.yes, A_E_shabby, N_E_Zerotank)
        .AddNamesS(Sex.male, Article.yes, N_S_Recipiente, P_S_De, N_S_Cero, A_S_ruinosa)
        .AddProperties(Property.closeableP1, Property.closed)
        .SetMCInvis()
        .AddContainer(1000);
        I00_Zerotank3.IsMentionable = false;

        I00_Zerotank4 = new IFObject(LocRef.In, Hero)
        .AddNamesG(Sex.male, Article.yes, A_G_baertig, N_G_Nullbehaelter)
        .AddNamesE(Sex.neuter, Article.yes, A_E_beardy, N_E_Zerotank)
        .AddNamesS(Sex.male, Article.yes, N_S_Recipiente, P_S_De, N_S_Cero, A_S_barbuda)
        .AddProperties(Property.closeableP1, Property.closed)
        .SetMCInvis()
        .AddContainer(1000);
        I00_Zerotank4.IsMentionable = false;

#if !DEBUG
        CG.TransferObject(I00_Zerotank, (ID)5);
        CG.TransferObject(I00_Zerotank2, (ID)5);
        CG.TransferObject(I00_Zerotank3, (ID)5);
        CG.TransferObject(I00_Zerotank4, (ID)5);
#endif

        I00_Captain = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Zerotank)
        .AddNamesG(Sex.male, Article.none, N_G_Captain, N_G_Curtz)
        .AddNamesE(Sex.male, Article.none, N_E_Captain, N_E_Curtz)
        .AddNamesS(Sex.male, Article.none, N_S_Capitan, N_S_Curtz);

        I01_Parachute = new IFObject(LocRef.In, L01_Beach, Handle_I01_Parachute)
        .AddNamesG(Sex.male, Article.yes, A_G_offen, N_G_Fallschirm)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Parachute)
        .AddNamesS(Sex.male, Article.yes, N_S_Paracaidas)
        .AddSynNamesG(N_G_Schirm, N_G_Fetzen)
        .AddSynNamesE(N_E_Chute, N_E_Scraps, N_E_Shreds)
        .AddSynNamesS(N_S_Harapo, N_S_Jiron )
        .AddProperties(Property.takeable, Property.pullable, Property.lightable, Property.searchableP2, Property.touchableP2)
        .AddDescription(() => Examine_I01_Parachute)
        .AddDescriptionLoc(() => Locinfo_I01_Parachute);

        I01_Sea = new IFObject(LocRef.In, L01_Beach, Handle_I01_Sea)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Sea)
        .AddProperties(Property.swimable, Property.cleantool, Property.drinkfromableP2, Property.soaktool, Property.throwtargetP3 );

        I01_Beach = new IFObject(LocRef.In, L01_Beach, Handle_I01_Beach)
        .AddNamesG(Sex.male, Article.yes, A_G_sandig, N_G_Strand)
        .AddNamesE(Sex.neuter, Article.yes, A_E_sandy, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
        .AddSynNamesG( N_G_Sandstrand )
        .AddProperties(Property.digable, Property.searchableP3 )
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Beach);

        I01_Horizon = new IFObject(LocRef.In, L01_Beach)
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .SetBackground( true )
        .SetMCInvis()
        .AddProperties( Property.throwtargetP3)
        .AddDescription(() => Examine_I01_Horizon);

        I01_Dunes = new IFObject(LocRef.In, L01_Beach, Handle_I01_Dunes)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Duenen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Dunes)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Dunas)
        .AddSynNamesG(N_G_Duene)
        .AddSynNamesE(N_E_Dune)
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Dunes)
        .SetMCInvis()
        .AddProperties(Property.gotoable);

        I01_Bay = new IFObject(LocRef.In, L01_Beach, Handle_I01_Bay)
        .AddNamesG(Sex.female, Article.yes, N_G_Bucht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bay)
        .AddNamesS(Sex.female, Article.yes, N_S_Bahia)
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Bay)
        .SetMCInvis()
        .AddProperties(Property.gotoable );

        I01_Shipwreck = new IFObject(LocRef.In, L01_Beach, Handle_I01_Shipwreck)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Schiffswrack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shipwreck)
        .AddNamesS(Sex.male, Article.yes, N_S_Pecio)
        .AddSynNamesG(N_G_Schiff, N_G_Brigg, N_G_Wrack, N_G_Segelschiff)
        .AddSynNamesE(N_E_Wreck, N_E_Brig, N_E_Wreck, N_E_Sailing, N_E_Ship)
        .AddSynNamesS(N_S_Bergantin, N_S_Naufragio, N_S_Velero, N_S_Barco, N_S_Buque)
        .SetBackground( true )
        .AddProperties(Property.gotoable)
        .AddDescription(() => Examine_I01_Shipwreck);

        I01_Sand = new IFObject(LocRef.In, L01_Beach, Handle_I01_Sand)
        .AddNamesG(Sex.male, Article.onlydef, A_G_fein, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_fine, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .AddProperties(Property.digable, Property.eatable, Property.searchableP2)
        // Alle möglichen Test-Properties
        // .AddProperties(Property.kissable, Property.eatable, Property.drinkable, Property.pushable, Property.pullable, Property.moveable, Property.closeableP1, Property.pickable, Property.pressable, Property.readable, Property.rubable, Property.danceable, Property.diveable, Property.enterable, Property.climbable)
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Sand);

        I01_Island = new IFObject(LocRef.In, L01_Beach )
        .AddNamesG(Sex.female, Article.yes, N_G_Insel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Island)
        .AddNamesS(Sex.female, Article.yes, N_S_Isla )
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Island);

        I01_Jungle = new IFObject(LocRef.In, L01_Beach, Handle_I01_Jungle)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje )
        .AddProperties( Property.gotoable)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Jungle);

        I01_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow )
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde )
        .AddSynNamesG( N_G_Stein )
        .AddSynNamesG( N_E_Stone )
        .AddSynNamesS(N_S_Piedra, A_S_desgastada)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Green_Arrow );

        I01_Mountains = new IFObject(LocRef.In, L01_Beach )
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa )
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Mountains);

        I01_Hill = new IFObject(LocRef.In, L01_Beach )
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS( N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .SetBackground(true)
        .AddProperties(Property.throwtargetP3, Property.climbable, Property.climbupable)
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Hill);

        I02_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .AddSynNamesG(N_G_Stein)
        .AddSynNamesE(N_E_Stone)
        .AddSynNamesS( A_S_desgastada ) 
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I02_Green_Arrow);

        I03_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .AddSynNamesS(A_S_desgastada)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I03_Green_Arrow);

        I03_Mountains = new IFObject(LocRef.In, L03_Bay)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa)
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I03_Mountains);

        I03_Hill = new IFObject(LocRef.In, L03_Bay)
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .AddSynNamesG( N_G_Berge, N_G_Berg)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties(Property.throwtargetP3, Property.climbable, Property.climbupable)
        .AddDescription(() => Examine_I03_Hill);

        I07_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .AddSynNamesS(A_S_desgastada)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I07_Green_Arrow);

        I11_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I11_Green_Arrow);

        I12_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .AddSynNamesS(A_S_desgastada)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I12_Green_Arrow);

        I13_Green_Arrow = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha, A_S_verde)
        .AddSynNamesS(A_S_desgastada)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I13_Green_Arrow);

        I06_Writing = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, A_G_gruen, N_G_Schrift)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Writing)
        .AddNamesS(Sex.female, Article.yes, N_S_Inscripcion, A_S_verde)
        .AddSynNamesS( N_S_Escritura, N_S_Texto )
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I06_Writing);

        I01_Water = new IFObject(LocRef.In, L01_Beach, Handle_I01_Water)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua )
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Water)
        .SetMCInvis()
        .AddProperties(Property.drinkable, Property.soaktool, Property.cleantool, Property.fillitem);

        I02_Beach = new IFObject(LocRef.In, L02_Dunes, Handle_I02_Beach)
        .AddNamesG(Sex.male, Article.yes, A_G_sandig, N_G_Strand)
        .AddNamesE(Sex.neuter, Article.yes, A_E_sandy, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
          .AddSynNamesG(N_G_Sandstrand)
      .AddProperties(Property.gotoable)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I02_Beach);

        I02_Jungle = new IFObject(LocRef.In, L02_Dunes, Handle_I02_Jungle)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG( N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove )
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .AddProperties(Property.gotoable)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I02_Jungle);

        I02_Sand = new IFObject(LocRef.In, L02_Dunes, Handle_I02_Sand)
        .AddNamesG(Sex.male, Article.onlydef, A_G_fein, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_fine, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .AddProperties(Property.digable, Property.eatable, Property.searchableP3)
        .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I02_Sand);

        I02_Dunes = new IFObject(LocRef.In, L02_Dunes, Handle_I02_Dunes)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Duenen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Dunes)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Dunas)
        .AddSynNamesG(N_G_Duene)
         .AddSynNamesE(N_E_Dune)
       .SetBackground( true )
        .AddDescription(() => Examine_I02_Dunes)
        .AddProperties(Property.gotoable, Property.searchableP3, Property.digable);

        I02_Sea_Oats = new IFObject(LocRef.In, L02_Dunes, Handle_I02_Sea_Oats )
        .AddNamesG(Sex.male, Article.onlydef, N_G_Meerhafer)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Sea, N_E_Oats)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Grama, P_S_De, N_S_Mar )
        .AddProperties(Property.eatable, Property.pluckable, Property.lightable, Property.searchable)
        .AddSynNamesG(N_G_Hafer)
        .AddSynNamesE(N_E_Oat)
        .AddSynNamesS(N_S_Avena)
        .SetBackground( true )
        .AddDescription(() => Examine_I02_Sea_Oats);

        I03_Sea = new IFObject(LocRef.In, L03_Bay, Handle_I03_Sea )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Sea)
        .SetMCInvis()
        .AddProperties(Property.swimable, Property.drinkfromableP2, Property.soaktoolP3, Property.cleantoolP3, Property.fillitemP3);

        I03_Beach = new IFObject(LocRef.In, L03_Bay, Handle_I03_Beach)
       .AddNamesG(Sex.male, Article.yes, A_G_sandig, N_G_Strand)
       .AddNamesE(Sex.neuter, Article.yes, A_E_sandy, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
         .AddSynNamesG(N_G_Sandstrand)
      .AddProperties(Property.digable, Property.gotoable, Property.followableP3)
       .SetBackground( true )
       .AddDescription(() => Examine_I03_Beach);

        I03_Water = new IFObject(LocRef.In, L03_Bay, Handle_I03_Water)
        .AddNamesG(Sex.male, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground( true )
        .AddDescription(() => Examine_I03_Water)
        .SetMCInvis()
        .AddProperties(Property.swimable, Property.drinkableP2, Property.soaktoolP3, Property.cleantool, Property.fillitem);

        I03_Horizon = new IFObject(LocRef.In, L03_Bay)
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties(Property.throwtargetP3)
        .AddDescription(() => Examine_I01_Horizon);

        I03_Stonepath = new IFObject(LocRef.In, L03_Bay, Handle_I03_Stonepath)
        .AddNamesG(Sex.male, Article.yes, N_G_Steinpfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Stone, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero, P_S_De, N_S_Piedra )
        .AddSynNamesG(N_G_Stein, N_G_Steine, N_G_Pfad)
        .AddSynNamesE(N_E_Stones )
        .SetBackground( true )
        .AddDescription(() => Examine_I03_Stonepath)
        .AddProperties(Property.gotoable, Property.followable);

        I03_Seaweed = new IFObject(LocRef.In, L03_Bay, Handle_I03_Seaweed )
        .AddNamesG(Sex.male, Article.yes, N_G_Seetang)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Seaweed)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Algas)
        .AddSynNamesG(N_G_Tang)
        .AddSynNamesE(N_E_Weed)
        .AddContentUnder(1)
        .AddDescription(() => Examine_I03_Seaweed)
        .AddProperties(Property.lightable, Property.searchable, Property.eatable)
        .AddDescriptionLoc(() => LocDesc_I03_Seaweed);
        I03_Seaweed.IsInvisibleBelow = true;

        I03_Boat = new IFObject(LocRef.In, L03_Bay, Handle_I03_Boat)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Boot)
        .AddNamesE(Sex.female, Article.yes, N_E_Boat)
        .AddNamesS(Sex.female, Article.yes, N_S_Barca)
        .AddSynNamesS(N_S_Bote, N_S_Embarcacion)
        .SetBackground( true )
        .AddDescription(() => Examine_I03_Boat)
        .AddProperties(Property.enterableP3, Property.climbinable, Property.climbableP3, Property.lightable, Property.searchable, Property.breakable, Property.shinetarget);

        I03_Bay = new IFObject(LocRef.In, L03_Bay)
        .AddNamesG(Sex.female, Article.yes, N_G_Bucht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bay)
        .AddNamesS(Sex.female, Article.yes, N_S_Bahia)
        .SetBackground( true )
        .AddDescription(() => Examine_I03_Bay);

        I03_Sand = new IFObject(LocRef.In, L03_Bay, Handle_I03_Sand)
        .AddNamesG(Sex.male, Article.onlydef, A_G_fein, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_fine, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .AddProperties(Property.digable, Property.eatableP2, Property.searchableP3)
        .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I01_Sand);

        I04_Hill = new IFObject(LocRef.In, L04_Stone_Path, Handle_I04_Hill)
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .SetBackground(true)
        .AddProperties( Property.throwtargetP3, Property.climbableP3, Property.climbupable)
        .AddDescription(() => Examine_I04_Hill);

        I04_Bay = new IFObject(LocRef.In, L04_Stone_Path)
        .AddNamesG(Sex.female, Article.yes, N_G_Bucht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bay)
        .AddNamesS(Sex.female, Article.yes, N_S_Bahia)
        .SetBackground( true )
        .AddDescription(() => Examine_I04_Bay);

        I04_Mountains = new IFObject(LocRef.In, L04_Stone_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa)
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I03_Mountains);

        I04_Cave_Entrance = new IFObject(LocRef.In, I00_Zerotank, Handle_I04_Cave_Entrance)
        .AddNamesG(Sex.male, Article.yes, N_G_Hoehleneingang)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Cave, N_E_Entrance)
        .AddNamesS(Sex.female, Article.yes, N_S_Entrada, P_S_De, Art_S_La, N_S_Cueva )
        .AddSynNamesG(N_G_Hoehlen, N_G_Hoehle, N_G_Eingang, N_G_Grotte)
        .AddSynNamesE(N_E_Grotto)
        .AddSynNamesE(N_S_Gruta)
        .SetBackground( true )
        .AddDescription(() => Examine_I04_Cave_Entrance)
        .AddProperties(Property.enterable);

        I04_Stonepath = new IFObject(LocRef.In, L04_Stone_Path, Handle_I04_Stonepath)
        .AddNamesG(Sex.male, Article.yes, N_G_Steinpfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Stone, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero, P_S_De, N_S_Piedra)
        .AddSynNamesG(N_G_Stein, N_G_Pfad)
        .SetBackground( true )
        .AddDescription(() => Examine_I04_Stonepath)
        .AddProperties(Property.gotoableP3, Property.followable);

        // Dummy-Item zum löschen
        // I04_Waterfall = new IFObject(LocRef.In, I00_Zerotank3, Handle_I04_Waterfall)
        // .AddNamesG(Sex.male, Article.yes, N_G_Wasserfall);

        I04_Waterfall = new IFObject(LocRef.In, L04_Stone_Path, Handle_I04_Waterfall)
        .AddNamesG(Sex.male, Article.yes, N_G_Wasserfall)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Waterfall)
        .AddNamesS(Sex.female, Article.yes, N_S_Cascada)
        .AddSynNamesG(N_G_Wasser, N_G_Fall)
        .AddSynNamesE(N_E_Water, N_E_Fall)
        .AddSynNamesS(N_S_Cascadas)
        .AddSynNamesS(N_S_Catarata)
        .SetBackground( true )
        .AddDescription(() => Examine_I04_Waterfall)
        .AddProperties(Property.gotoableP3, Property.gothroughable, Property.cleantool, Property.fillitem, Property.drinkfromable);

        I04_Water = new IFObject(LocRef.In, L04_Stone_Path, Handle_I04_Water)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground( true )
        .AddDescription(() => Examine_I03_Water)
        .SetMCInvis()
        .AddProperties(Property.swimable, Property.cleantool, Property.fillitem, Property.drinkable, Property.swimableP3);

        I04_Sea = new IFObject(LocRef.In, L04_Stone_Path, Handle_I04_Sea )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .SetBackground( true )
        .AddDescription(() => Examine_I01_Sea )
        .SetMCInvis()
        .AddProperties( Property.cleantoolP3, Property.fillitemP3, Property.drinkfromable, Property.swimableP3);

        I05_Boxes = new IFObject(LocRef.In, L05_Stone_Path_Cave, Handle_I05_Boxes)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Kisten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Boxes)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Cajas)
        .AddSynNamesE(N_E_Crates)
        .AddSynNamesS(N_S_Cajon, N_S_Cajones, N_S_Cofres)
        .AddSynNamesG(N_G_Truhe)
        .SetBackground( true )
        .AddProperties(Property.breakopenable, Property.searchable, Property.throwtargetP3, Property.shinetarget)
        .AddDescription(() => Examine_I05_Boxes);

        I05_Flotsam = new IFObject(LocRef.In, L05_Stone_Path_Cave, Handle_I05_Flotsam)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Strandgut)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Flotsam)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Restos, A_S_flotanta )
        .AddSynNamesG(N_G_Treibgut)
        .AddSynNamesE( N_E_Driftwood )
        .AddSynNamesS(P_S_De, N_S_Naufragio)
        .SetBackground(true)
        .AddProperties(Property.searchable, Property.throwtargetP3, Property.shinetarget)
         .AddDescription(() => Examine_I05_Flotsam);

        I05_Book_Box = new IFObject(LocRef.In, L05_Stone_Path_Cave, Handle_I05_Book_Box)
        .AddNamesG(Sex.female, Article.yes, N_G_Buecherkiste)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Book, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, P_S_De, N_S_Libros )
        .AddSynNamesG(N_G_Buecher, N_G_Kiste, N_G_Truhe)
        .AddSynNamesE(N_E_Crate)
        .AddSynNamesS( N_S_Cofre, N_S_Libro)
        .AddProperties(Property.closeableP1, Property.closed, Property.breakopenable, Property.throwtargetP3, Property.shinetarget)
        .AddContainer(10)
        .SetBackground( true )
        .AddDescription(() => Examine_I05_Book_Box);

        I05_Green_Box = new IFObject(LocRef.In, I00_Zerotank, Handle_I05_Green_Box)
        .AddNamesG(Sex.female, Article.yes, A_G_gruen, N_G_Kiste)
        .AddNamesE(Sex.neuter, Article.yes, A_E_green, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, A_S_verde )
        .AddSynNamesG(N_G_Truhe)
        .AddSynNamesE(N_E_Crate)
        .AddSynNamesS(N_S_Cofre)
        .AddProperties(Property.closeableP1, Property.closed, Property.breakopenable, Property.shinetarget)
        .AddContainer(10)
        .SetController( Do_I05_Green_Box )
        .SetBackground( true )
        .AddDescription(() => Examine_I05_Green_Box);

        I05_Red_Box = new IFObject(LocRef.In, I00_Zerotank, Handle_I05_Red_Box)
        .AddNamesG(Sex.female, Article.yes, A_G_rot, N_G_Kiste)
        .AddNamesE(Sex.neuter, Article.yes, A_E_red, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, A_S_roja )
         .AddSynNamesG(N_G_Truhe)
       .AddSynNamesE(N_E_Crate)
        .AddSynNamesS(N_S_Cofre)
        .AddProperties(Property.closeableP1, Property.closed, Property.breakopenable, Property.shinetarget)
        .AddContainer(10)
        .AddDescriptionLoc(() => LocDesc_I05_Red_Box)
        .AddDescription(() => Examine_I05_Red_Box);

        I05_Cave = new IFObject(LocRef.In, L05_Stone_Path_Cave)
        .AddNamesG(Sex.female, Article.yes, N_G_Hoehle)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Cave)
        .AddNamesS(Sex.female, Article.yes, N_S_Cueva)
        .AddSynNamesG( N_G_Grotte)
        .AddSynNamesE( N_E_Grotto)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I05_Cave);

        I05_Wall = new IFObject(LocRef.In, L05_Stone_Path_Cave)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
        .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
        .AddProperties(Property.knockable, Property.throwtarget, Property.shinetarget)
        .SetBackground(true)
        .AddDescription(() => Examine_I05_Wall);

        I05_Water = new IFObject(LocRef.In, L05_Stone_Path_Cave, Handle_I05_Water )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground(true)
        .AddDescription(() => Examine_I05_Water)
        .SetMCInvis()
        .AddProperties(Property.swimable, Property.cleantool, Property.fillitem, Property.drinkableP3);

        I05_Stonepath = new IFObject(LocRef.In, L05_Stone_Path_Cave, Handle_I05_Stonepath)
        .AddNamesG(Sex.male, Article.yes, N_G_Steinpfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Stone, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero, P_S_De, N_S_Piedra)
        .AddSynNamesG(N_G_Stein, N_G_Pfad)
        .SetBackground(true)
        .AddDescription(() => Examine_I05_Stonepath)
        .AddProperties(Property.gotoable, Property.followable);

        I06_Oak_Door = new IFObject(LocRef.In, L06_Cave, Handle_I06_Oak_Door)
        .AddNamesG(Sex.female, Article.yes, A_G_schwer, N_G_Eichentuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_heavy, N_E_Oak, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, A_S_pesada, N_S_Puerta, P_S_De, N_S_Roble )
        .AddSynNamesG(N_G_Eichen, N_G_Tuer)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.throwtarget, Property.shinetarget, Property.breakable, Property.gothroughableP2)
        .SetBackground( true )
        .SetController(Do_I06_Oak_Door)
        .AddDescription(() => Examine_I06_Oak_Door);

        I06_Wall = new IFObject(LocRef.In, L06_Cave)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall )
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
        .AddSynNamesG( N_G_Waende)
        .AddSynNamesE(N_E_Walls )
        .AddSynNamesS(N_S_Paredes)
        .AddProperties(Property.knockable, Property.throwtarget, Property.shinetarget)
        .SetBackground(true)
        .AddDescription(() => Examine_I06_Wall );

        I06_Big_Windhole = new IFObject(LocRef.In, L06_Cave, Handle_I06_Big_Windhole )
        .AddNamesG(Sex.neuter, Article.yes, A_G_gross, N_G_Windloch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_big, N_E_Windhole)
        .AddNamesS(Sex.male, Article.yes, A_S_gran, N_S_Agujero, P_S_De, N_S_Viento)
        .AddSynNamesG(N_G_Loch, N_G_Wind, N_G_Oeffnung, N_G_Fels, N_G_Felsoeffnung)
        .AddSynNamesE(N_E_Hole, VN_E_Wind, N_E_Opening )
        .AddSynNamesS(N_S_Apertura, N_S_Hueco )
        .AddProperties(Property.plugable, Property.soundemitter, Property.stufftarget)
        .AddContainer(50)
        .AddDescription(() => Examine_I06_Big_Windhole)
        .SetBackground( true );

        I06_Cave = new IFObject(LocRef.In, L06_Cave)
        .AddNamesG(Sex.female, Article.yes, N_G_Hoehle)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Cave)
        .AddNamesS(Sex.female, Article.yes, N_S_Cueva)
        .AddSynNamesG(N_G_Grotte)
        .AddSynNamesE(N_E_Grotto)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I06_Cave);

        I06_Niche = new IFObject(LocRef.In, L06_Cave)
        .AddNamesG(Sex.female, Article.yes, N_G_Nische)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Niche)
        .AddNamesS(Sex.male, Article.yes, N_S_Nicho)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I06_Niche);

        I06_Small_Windhole = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.neuter, Article.yes, A_G_klein, N_G_Windloch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_small, N_E_Windhole)
        .AddNamesS(Sex.male, Article.yes, A_S_pequena, N_S_Agujero, P_S_De, N_S_Viento)
        .AddProperties( Property.plugable, Property.soundemitter)
        .AddSynNamesG(N_G_Loch, N_G_Wind, N_G_Oeffnung, A_G_gross)
        .AddSynNamesE(N_E_Hole, VN_E_Wind, N_E_Opening, A_E_big )
        .AddSynNamesS(N_S_Apertura, N_S_Hueco, A_S_gran)
        .SetBackground( true )
        .AddContainer(10)
        .AddDescription(() => Examine_I06_Small_Windhole);

        I06_Stalactites = new IFObject(LocRef.In, L06_Cave, Handle_I06_Stalactites)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Stalaktiten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Stalactites)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Estalactitas)
        .AddProperties(Property.soundemitter, Property.shinetarget)
          .AddSynNamesG(N_G_Tropfstein, N_G_Tropfsteine, N_G_Stalaktit )
          .AddSynNamesE(N_E_Flowstone, N_E_Flowstones, N_E_Dripstone, N_E_Dripstones, N_E_Stalactite )
      .SetBackground( true )
        .AddDescription(() => Examine_I06_Stalactites);

        I06_Stalagmites = new IFObject(LocRef.In, L06_Cave, Handle_I06_Stalagmites)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Stalagmiten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Stalagmites)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Estalagmitas )
        .AddProperties(Property.soundemitter, Property.shinetarget)
        .SetBackground( true )
          .AddSynNamesG(N_G_Tropfstein, N_G_Tropfsteine, N_G_Stalagmit, N_G_Stalakmit, N_G_Stalakmiten)
          .AddSynNamesE(N_E_Flowstone, N_E_Flowstones, N_E_Dripstone, N_E_Dripstones, N_E_Stalacmite)
        .AddDescription(() => Examine_I06_Stalagmites);

        I07_Mountains = new IFObject(LocRef.In, L07_Beach_Ship)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa)
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I07_Mountains);

        I07_Hill = new IFObject(LocRef.In, L07_Beach_Ship)
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties(Property.throwtargetP3, Property.climbable, Property.climbupable)
        .AddDescription(() => Examine_I07_Hill);

        I07_Path = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Path)
        .AddNamesG(Sex.male, Article.yes, A_G_schmal, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, A_E_narrow, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero, A_S_estrecha)
        .SetBackground(true)
        .AddDescription(() => Examine_I07_Path)
        .SetMCInvis()
        .AddProperties(Property.followable);

        I07_Shipwreck = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Shipwreck)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Schiffswrack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shipwreck)
        .AddNamesS(Sex.male, Article.yes, N_S_Naufragio)
        .AddSynNamesG(N_G_Wrack, N_G_Schiff, N_G_Brigg)
        .AddSynNamesE(N_E_Wreck, N_E_Ship, N_E_Brig)
        .AddSynNamesS(N_S_Bergantin, N_S_Pecio, N_S_Velero, N_S_Barco, N_S_Buque)
        .AddDescription(() => Examine_I07_Shipwreck)
        .AddProperties( Property.enterable, Property.climbable, Property.climbupableP3, Property.knockableP3, Property.throwtarget, Property.shinetarget)
        .SetBackground( true );

        I07_Railing = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Railing, HandleObj_I07_Railing)
        .AddNamesG(Sex.female, Article.yes, N_G_Reling)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Railing)
        .AddNamesS(Sex.female, Article.yes, N_S_Barandilla)
        .AddDescription(() => Examine_I07_Railing)
        .AddProperties( Property.climbuptoable )
        .SetBackground( true );

        I07_Water = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Water )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .AddDescription(() => Examine_I01_Water)
        .AddProperties( Property.cleantool, Property.fillitem, Property.drinkableP3, Property.swimable)
        .SetMCInvis()
        .SetBackground( true );

        I07_Sea = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Sea )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .AddDescription(() => Examine_I01_Sea)
        .AddProperties( Property.cleantoolP3, Property.fillitemP3, Property.drinkfromableP3, Property.swimable)
        .SetMCInvis()
        .SetBackground( true );

        I07_Beach = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Beach)
        .AddNamesG(Sex.male, Article.yes, A_G_sandig, N_G_Strand)
        .AddNamesE(Sex.neuter, Article.yes, A_E_sandy, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
            .AddSynNamesG(N_G_Sandstrand)
    .AddProperties(Property.digable, Property.searchableP3, Property.followable)
        .AddDescription(() => Examine_I07_Beach)
        .SetMCInvis()
        .SetBackground( true );

        I07_Horizon = new IFObject(LocRef.In, L07_Beach_Ship)
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .AddDescription(() => Examine_I01_Horizon)
        .SetMCInvis()
        .AddProperties( Property.throwtargetP3)
        .SetBackground( true );

        I07_Sand = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Sand)
        .AddNamesG(Sex.male, Article.onlydef, A_G_fein, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_fine, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .AddProperties(Property.digable, Property.shinetarget, Property.searchableP3)
        .AddDescription(() => Examine_I01_Sand)
        .SetMCInvis()
        .SetBackground( true );

        I07_UFO = new IFObject(LocRef.In, I00_Zerotank, Handle_I07_UFO)
        .AddNamesG(Sex.female, Article.yes, N_G_Flugkapsel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Flight, N_E_Capsule)
        .AddNamesS(Sex.female, Article.yes, N_S_Capsula, P_S_De, N_S_Vuelo )
        .AddSynNamesG(N_G_UFO, N_G_Flug, N_G_Kapsel, N_G_Untertasse )
        .AddSynNamesE(N_E_UFO, N_E_Flight, N_E_Capsule)
        .AddSynNamesS(N_S_OVNI )
        .AddProperties(Property.closeableP1, Property.closed, Property.throwtarget, Property.knockable)
        .AddContainer(10)
        .AddContentAt(1)
        .AddDescription(() => Examine_I07_Ufo)
        .AddDescriptionLoc(() => LocDesc_I07_Ufo);

        I07_Lock_Gate = new IFObject(LocRef.At, I07_UFO, Handle_I07_Lock_Gate)
        .AddNamesG(Sex.female, Article.yes, N_G_Schleusentuer)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Lock, N_E_Gate)
        .AddNamesS(Sex.female, Article.yes, N_S_Compuerta, P_S_De, Art_S_La, N_S_Esclusa )
        .AddSynNamesG(N_G_Schleuse, N_G_Tuer)
        .AddSynNamesE(N_E_Door, N_E_Airlock)
        .AddSynNamesS(N_S_Puerta, N_S_Aire )
        .AddProperties(Property.closeableP1, Property.closed, Property.gothroughableP2)
        .SetBackground(true)
        .AddDescription(() => Examine_I07_Lock_Gate);

        I07_Display = new IFObject(LocRef.In, I07_UFO, Handle_I07_Display)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Display)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Display)
        .AddNamesS(Sex.female, Article.yes, N_S_Pantalla)
        .AddProperties(Property.readable, Property.activateable)
        .AddSynNamesG(N_G_Anzeige)
        .AddSynNamesS(N_S_Indicacion)
        .AddDescription(() => Examine_I07_Display);

        I07_Tank = new IFObject(LocRef.At, I07_UFO, Handle_I07_Tank)
        .AddNamesG(Sex.male, Article.yes, N_G_Tank)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tank)
        .AddNamesS(Sex.male, Article.yes, N_S_Tanque)
        .AddSynNamesG(N_G_Kappe, N_G_Verschluss, N_G_Tankverschluss)
        .AddSynNamesE(N_E_Cap)
        .AddSynNamesS(VN_S_Tapa, P_S_De, N_S_Cierre, N_S_Deposito )
        .AddProperties(Property.fillable, Property.pourtarget, Property.drinkfromable, Property.soaktoolP3)
        .SetBackground(true)
        .AddDescription(() => Examine_I07_Tank);

        I07_Seat = new IFObject(LocRef.In, I07_UFO, Handle_I07_Seat)
        .AddNamesG(Sex.male, Article.yes, VN_G_Sitz)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Seat)
        .AddNamesS(Sex.male, Article.yes, N_S_Asiento)
        .AddProperties(Property.pushable, Property.sitinable, Property.pullable)
        .AddContentUnder(10)
        .AddDescription(() => Examine_I07_Seat);
        I07_Seat.IsInvisibleBelow = true;

        I07_Switch = new IFObject(LocRef.In, I07_UFO, Handle_I07_Switch)
        .AddNamesG(Sex.male, Article.yes, N_G_Schalter)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Switch)
        .AddNamesS(Sex.male, Article.yes, N_S_Interruptor, A_S_giratoria )
        .AddSynNamesG( N_G_Knueppel, N_G_Steuerknueppel )
        .AddSynNamesE(N_E_Control, N_E_Stick)
        .AddSynNamesS(N_S_Palanca, P_S_De, N_S_Mando )
        .AddProperties(Property.pushable, Property.turnable, Property.switchonable, Property.switchoffable)
        .AddDescription(() => Examine_I07_Switch);

        I07_Button = new IFObject(LocRef.At, I07_UFO, Handle_I07_Button)
        .AddNamesG(Sex.male, Article.yes, N_G_Knopf)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Button)
        .AddNamesS(Sex.male, Article.yes, N_S_Boton)
        .AddSynNamesG(N_G_Button)
        .AddProperties( Property.pushable, Property.pressable)
         .SetBackground(true)
       .AddDescription(() => Examine_I07_Button);

        I07_Bow = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Bow )
        .AddNamesG(Sex.male, Article.yes, N_G_Bug)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Ships, VN_E_Bow)
        .AddNamesS(Sex.female, Article.yes, N_S_Proa, P_S_De, Art_S_El, N_S_Barco)
        .AddSynNamesG( N_G_Rumpf, N_G_Schiffsrumpf, N_G_Verfaerbung, N_G_Stellen, VN_G_Stelle )
        .AddSynNamesE(N_E_Hull, N_E_Ship, N_E_Ships2, N_E_Discoloration, N_E_Spots, N_E_Spot, N_E_Parts, N_E_Part )
        .AddSynNamesS(N_S_Casco, N_S_Decoloracion, N_S_Mancha, N_S_Zonas, N_S_Manchas, N_S_Partes, N_S_Parte )
        .AddDescription(() => Examine_I07_Bow)
        .SetBackground( true )
        .AddProperties(Property.shoottarget, Property.shinetarget, Property.throwtargetP3, Property.pushable, Property.knockableP2, Property.shinetarget);

        I07_Pirate_Flag = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I07_Pirate_Flag )
        .AddNamesG(Sex.female, Article.yes, N_G_Piratenflagge)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Flag)
        .AddNamesS(Sex.female, Article.yes, N_S_Bandera, NA_S_pirata)
        .AddSynNamesS(N_S_Jolly, N_S_Roger)
        .AddSynNamesG(N_G_Flagge, N_G_Jolly, N_G_Roger)
        .AddSynNamesE(N_E_Jolly, N_E_Roger)
        .SetBackground(true)
        .AddDescription(() => Examine_I07_Pirate_Flag);

        I07_Connected_Winch_Line = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.female, Article.yes, A_G_verbunden, N_G_Windenleine)
        .AddNamesE(Sex.neuter, Article.yes, A_E_connected, N_E_Winch, N_E_Line )
        .AddNamesS(Sex.male, Article.yes, N_S_Cable, P_S_De, Art_S_El, N_S_Cabrestante, A_S_conectada)
        .AddSynNamesG(N_G_Winde, N_G_Leine)
        .AddSynNamesS(N_S_Cabestrante, N_S_Linea)
        .AddDescriptionLoc(() => LocDesc_I07_Connected_Winch_Line)
        .AddDescription(() => Examine_I07_Connected_Winch_Line);

        I08_Railing = new IFObject(LocRef.In, L08_Ship_Deck)
        .AddNamesG(Sex.female, Article.yes, N_G_Reling)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Railing)
        .AddNamesS(Sex.female, Article.yes, N_S_Barandilla)
        .AddDescription(() => Examine_I08_Railing)
        .AddProperties(Property.climbdownable)
        .SetBackground(true);

        I08_Rope = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Rope )
        .AddNamesG(Sex.neuter, Article.yes, A_G_dick, N_G_Tau)
        .AddNamesE(Sex.neuter, Article.yes, A_E_thick, N_E_Rope)
        .AddNamesS(Sex.female, Article.yes, N_S_Cuerda, A_S_gruesa)
        .AddSynNamesG(N_G_Seilende, N_G_Ende, N_G_Seil, N_G_Zipfel, N_G_Tauende)
        .AddSynNamesE(N_E_Piece, N_E_End)
        .AddSynNamesS(N_S_Extremo, P_S_De, N_S_Cabo )
        .AddProperties(Property.takeable, Property.pullable, Property.climbdownable, Property.climbable, Property.shoottarget )
        .AddDescription(() => Examine_I08_Rope)
        .AddDescriptionLoc(() => LocDesc_I08_Rope);

        I08_Mast = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Mast)
        .AddNamesG(Sex.male, Article.yes, N_G_Mast)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mast)
        .AddNamesS(Sex.male, Article.yes, N_S_Mastil)
        .AddSynNamesG( N_G_Hauptmast)   
        .AddProperties(Property.climbable, Property.climbupableP3, Property.tietarget)
        .AddDescription(() => Examine_I08_Mast)
        .AddContentAt(1)
        .SetBackground(true);
        I08_Mast.IsInvisibleAt = true;

        I08_Sail = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Sail )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Segel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sail)
        .AddNamesS(Sex.female, Article.yes, N_S_Vela)
        .AddSynNamesG( A_G_gerafft)
        .AddSynNamesE( A_E_reefed )
        .AddSynNamesS( A_S_recogida )
        .AddProperties(Property.cutwithable, Property.greasetarget, Property.lightable)
        .AddDescription(() => Examine_I08_Sail)
        .SetBackground(true);

        I08_Stuff = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Stuff)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Zeug)
        .AddNamesE(Sex.neuter, Article.onlydef, VN_E_Stuff)
        .AddNamesS(Sex.female_pl, Article.onlydef, N_S_Cosas)
        .AddSynNamesS( N_S_Cosa, N_S_Objetos, N_S_Objeto, N_S_Material)
        .AddProperties(Property.digable, Property.searchableP3, Property.lightable)
        .AddDescription(() => Examine_I08_Stuff)
        .SetMCInvis()
        .SetBackground(true);

        I08_Hatch = new IFObject(LocRef.In, L08_Ship_Deck)
        .AddNamesG(Sex.female, Article.yes, N_G_Luke)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hatch)
        .AddNamesS(Sex.female, Article.yes, N_S_Escotilla)
        .AddProperties(Property.closeableP1, Property.closed, Property.throwtargetP3)
        .AddDescription(() => Examine_I08_Hatch)
        .SetBackground(true);

        I08_Deck = new IFObject(LocRef.In, L08_Ship_Deck)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Deck)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Deck)
        .AddNamesS(Sex.female, Article.yes, N_S_Cubierta )
        .AddDescription(() => Examine_I08_Deck)
        .AddSynNamesG( N_G_Achterdeck )
        .AddSynNamesE(N_E_Quarterdeck)
        .AddSynNamesS(N_S_Alcazar)

        .SetBackground(true);

        I08_Locker = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Locker )
        .AddNamesG(Sex.female, Article.yes, N_G_Backskiste)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Locker)
        .AddNamesS(Sex.male, Article.yes, N_S_Cofre, P_S_De, N_S_Estiba )
        .AddProperties(Property.closeableP1, Property.closed, Property.throwtargetP3, Property.breakableP2 )
        .AddSynNamesG(N_G_Kiste, N_G_Truhe)
        .AddSynNamesE(N_E_Storage, N_E_Chest )
        .AddSynNamesS(N_S_Casillero, N_S_Taquilla, N_S_Arcon, N_S_Cubierta, N_S_Armario, N_S_Almacenamiento)
        .AddContainer(150)
        .AddDescription(() => Examine_I08_Locker)
        .SetBackground(true);

        I08_Steering_Wheel = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Steering_Wheel)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Steuerrad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Ships, N_E_Wheel)
        .AddNamesS(Sex.male, Article.yes, N_S_Timon)
        .AddProperties(Property.turnable, Property.throwtargetP3, Property.tietarget)
        .AddSynNamesG(N_G_Steuer, N_G_Rad)
        .AddSynNamesE(N_E_Steering, N_E_Ships2)
        .AddSynNamesS(N_S_Rueda, P_S_De)
        .AddDescription(() => Examine_I08_Steering_Wheel)
        .SetBackground(true);

        I08_Door = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Door )
        .AddNamesG(Sex.female, Article.yes, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, P_S_De, N_S_Camarote )
        .AddSynNamesG( N_G_Kabinentuer)
        .AddSynNamesE(N_E_Cabin)

        .AddProperties(Property.pushable, Property.moveable, Property.closeableP1, Property.closed, Property.gothroughableP2)
        .AddDescription(() => Examine_I08_Door)
        .SetBackground(true);

        I08_Shipwreck = new IFObject(LocRef.In, L08_Ship_Deck, Handle_I08_Shipwreck)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Schiffswrack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shipwreck)
        .AddNamesS(Sex.male, Article.yes, N_S_Pecio)
        .AddSynNamesS(N_S_Bergantin, N_S_Pecio, N_S_Velero, N_S_Barco, N_S_Buque, N_S_Naufragio)
        .AddSynNamesG(N_G_Wrack, N_G_Schiff, N_G_Brigg)
        .AddSynNamesE(N_E_Wreck, N_E_Ship, N_E_Brig)
        .AddDescription(() => Examine_I08_Shipwreck)
        .SetMCInvis()
        .SetBackground(true);

        I09_Barrel = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Barrel)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Fass)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Barrel)
        .AddNamesS(Sex.male, Article.yes, N_S_Barril)
        .SetBackground(true)
        .AddDescription(() => Examine_I09_Barrel)
        .AddProperties( Property.shinetarget, Property.throwtargetP3, Property.knockable, Property.breakableP2)
        .AddContainer(10);
        I09_Barrel.IsInvisibleIn = true;

        I09_Bilge = new IFObject(LocRef.In, I09_Barrel, Handle_I09_Bilge)
        .AddNamesG(Sex.female, Article.onlydef, N_G_Ploerre)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Bilge)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Sentina)
        .SetBackground(true)
        .AddProperties(Property.drinkable, Property.fillitem, Property.soaktoolP3)
        .AddDescription(() => Examine_I09_Bilge);

        I09_Water_Leak = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Water_Leak)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground(true)
        .AddProperties(Property.drinkable, Property.fillitem, Property.soaktoolP3, Property.cleantool)
        .AddDescription(() => Examine_I09_Water_Leak);


        I09_Leak = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Leak, HandleObj_I09_Leak )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Leck)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Leak)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Via, P_S_De, N_S_Agua)
        .AddSynNamesE(N_S_Fuga)
        .SetBackground(true)
        .AddProperties(Property.plugable)
        .AddDescription(() => Examine_I09_Leak);
        I09_Leak.Probability = 2.0d;

        I09_Left_Box = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Left_Box)
        .AddNamesG(Sex.female, Article.yes, A_G_links, N_G_Kiste)
        .AddNamesE(Sex.neuter, Article.yes, A_E_left, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, P_S_De, Art_S_La, N_S_Izquierda)
          .AddSynNamesG(N_G_Truhe)
      .AddSynNamesE( N_E_Crate)
        .AddSynNamesS(N_S_Cajon, N_S_Embalaje, N_S_Cofre )
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.searchableP2)
        .AddContainer(10)
        .SetBackground(true)
        .AddDescription(() => Examine_I09_Left_Box);

        I09_Right_Box = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Left_Box)
        .AddNamesG(Sex.female, Article.yes, A_G_rechts, N_G_Kiste)
        .AddNamesE(Sex.neuter, Article.yes, A_E_right, N_E_Box)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, P_S_De, Art_S_La, N_S_Derecha)
        .AddSynNamesS(N_S_Cajon, N_S_Embalaje, N_S_Cofre)
         .AddSynNamesG(N_G_Truhe)
       .AddSynNamesE(N_E_Crate)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.searchableP2)
        .AddContainer(10)
        .SetBackground(true)
        .AddDescription(() => Examine_I09_Right_Box);

        I09_Rum_Bottles = new IFObject(LocRef.In, I09_Left_Box, Handle_I09_Rum_Bottles)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Rumflaschen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Rum, N_E_Bottles)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Botellas, P_S_De, N_S_Ron )
        .AddSynNamesG(N_G_Rum, N_G_Flasche, N_G_Flaschen)
        .AddSynNamesE(N_E_Bottle)
        .AddSynNamesS(N_S_Botella)
        .AddProperties( Property.takeable, Property.drinkfromable, Property.closed, Property.closeableP2, Property.soaktoolP3)
        .AddDescription(() => Examine_I09_Rum_Bottles)
        .AddDescriptionLoc(() => LocDesc_I09_Rum_Bottles);

        I09_Tub = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Tub)
        .AddNamesG(Sex.female, Article.yes, N_G_Wanne)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tub)
        .AddNamesS(Sex.female, Article.yes, N_S_Tina)
        .AddSynNamesG(N_G_Trog, N_G_Holzwanne, N_G_Holz )
        .AddSynNamesS(N_S_Barreno, N_S_Banera )
        .AddContainer(10)
        .SetBackground(true)
        .AddProperties( Property.knockable, Property.shinetarget, Property.throwtarget, Property.breakableP2, Property.tiptargetP3, Property.pourintarget)
        .AddDescription(() => Examine_I09_Tub);

        I09_Water_Tub = new IFObject(LocRef.In, I00_Zerotank, Handle_I09_Water_Tub)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground( true)
        .AddProperties(Property.drinkable, Property.fillitem, Property.soaktoolP3)
        .AddDescription(() => Examine_I09_Water_Tub);
        I09_Water_Tub.Probability = 0.5d;

        I09_Ladder = new IFObject(LocRef.In, L09_Ship_Below_Deck, Handle_I09_Ladder )
        .AddNamesG(Sex.female, Article.yes, A_G_steil, N_G_Leiter)
        .AddNamesE(Sex.neuter, Article.yes, A_E_steep, N_E_Ladder)
        .AddNamesS(Sex.female, Article.yes, N_S_Escalera, A_S_empinada )
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .AddContainer(10)
        .SetBackground(true)
        .AddDescription(() => Examine_I09_Ladder);

        I10_Wall_Panels = new IFObject(LocRef.In, L10_Captains_Cabin, Handle_I10_Wall_Panels)
        .AddNamesG(Sex.neuter_pl, Article.onlydef, A_G_hoelzern, N_G_Wandpaneele)
        .AddNamesE(Sex.neuter_pl, Article.onlydef, A_E_wooden, N_E_Wall, N_E_Panels)
        .AddNamesS(Sex.male_pl, Article.onlydef, N_S_Paneles, P_S_De, NA_S_madera, P_S_De, Art_S_La, N_S_Pared)
        .AddProperties(Property.pushable, Property.moveable, Property.knockable, Property.breakableP2)
        .AddSynNamesG(N_G_Wand, N_G_Paneele, N_G_Paneel, N_G_Holz, N_G_Holzpaneele, N_G_Holzpaneel)
        .AddSynNamesE(N_E_Panel, N_E_Paneling, N_E_Panelling, N_E_Wood )
        .AddSynNamesS(N_S_Panel, N_S_Panelado, N_S_Revestimiento, NA_S_madera, A_S_raspada )
        .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
        .AddDescription(() => Examine_I10_Wall_Panels)
        .SetBackground( true );

        I10_Plaque = new IFObject(LocRef.In, L10_Captains_Cabin, Handle_I10_Plaque)
        .AddNamesG(Sex.female, Article.yes, N_G_Plakette)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Plaque)
        .AddNamesS(Sex.female, Article.yes, N_S_Placa, N_S_Conmemorativa)
        .AddDescription(() => Examine_I10_Plaque)
        .AddProperties( Property.readable, Property.knockable)
        .SetBackground(true);

        I10_Hole = new IFObject(LocRef.In, I00_Zerotank, Handle_I10_Hole )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero)
        .AddSynNamesE(N_S_Hueco, N_S_Orificio)
        .AddProperties( Property.throwtargetP3)
        .AddContainer(10)
        .AddDescription(() => Examine_I10_Hole)
        .AddDescriptionLoc(() => LocDesc_I10_Hole);

        I10_Wall_Panel = new IFObject(LocRef.In, I00_Zerotank, Handle_I10_Wall_Panel)
        .AddNamesG(Sex.neuter, Article.yes, A_G_zerkratzt, N_G_Wandpaneel)
        .AddNamesE(Sex.neuter, Article.yes, A_E_scratched, N_E_Wall, N_E_Panel)
        .AddNamesS(Sex.male, Article.onlydef, N_S_Panel, P_S_De, NA_S_madera, P_S_De, Art_S_La, N_S_Pared)
        .AddProperties(Property.pushableP3, Property.moveableP3, Property.pressagainstable, Property.knockable)
        .AddSynNamesG(N_G_Wand, N_G_Paneel, N_G_Holz, N_G_Holzpaneel)
        .AddSynNamesE(N_E_Panel, A_E_scraped, N_E_Wood )
        .AddSynNamesS(N_S_Panelado, N_S_Revestimiento, NA_S_madera)
        .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
        .AddDescription(() => Examine_I10_Wall_Panel)
        .AddDescription(() => LocDesc_I10_Wall_Panel);

        I10_Ledge = new IFObject(LocRef.In, I00_Zerotank, Handle_I10_Ledge)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Sims)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Ledge)
        .AddNamesS(Sex.male, Article.yes, N_S_Cornisa)
        .AddSynNamesS(N_S_Saliente, N_S_Repisa, N_S_Borde, N_S_Alfeizar)
        .AddProperties(Property.throwtargetP3)
        .AddContentOn(10)
        .AddDescription(() => Examine_I10_Ledge)
        .AddDescriptionLoc(() => LocDesc_I10_Ledge);

        I10_Door = new IFObject(LocRef.In, L10_Captains_Cabin, Handle_I10_Door )
        .AddNamesG(Sex.female, Article.yes, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Door)
          .AddNamesS(Sex.female, Article.yes, N_S_Puerta)
      .AddProperties(Property.pushable, Property.moveable, Property.closeableP1, Property.closed, Property.knockable, Property.gothroughableP2)
        .AddDescription(() => Examine_I10_Door)
        .AddDoor(I08_Door)
        .SetBackground( true );
        I08_Door.AddDoor(I10_Door);

        I10_Window = new IFObject(LocRef.In, L10_Captains_Cabin, Handle_I10_Window)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Fenster)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Window)
        .AddNamesS(Sex.female, Article.yes, N_S_Ventana)
        .AddSynNamesE(N_E_Windows)
        .AddProperties(Property.pushable, Property.closeableP1, Property.closed, Property.knockable, Property.throwtarget, Property.breakableP2, Property.examinethroughable)
        .AddDescription(() => Examine_I10_Window)
        .SetBackground( true );

        I10_Cabin = new IFObject(LocRef.In, L10_Captains_Cabin)
        .AddNamesG(Sex.female, Article.yes, N_G_Kapitaenskabine)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Captains, N_E_Cabin)
        .AddNamesS(Sex.male, Article.yes, N_S_Camarote, P_S_De, N_S_Capitan )
        .AddSynNamesG( N_G_Kapitaen, N_G_Kabine )
        .AddSynNamesE(N_E_Captains2)
        .AddDescription(() => Examine_I10_Cabin)
        .SetBackground(true);

        I10_Bench = new IFObject(LocRef.In, L10_Captains_Cabin, Handle_I10_Bench)
        .AddNamesG(Sex.female, Article.yes, A_G_lederbezogen, N_G_Sitzbank)
        .AddNamesE(Sex.neuter, Article.yes, A_E_leather_covered, N_E_Bench, N_E_Seat)
        .AddNamesS(Sex.male, Article.yes, N_S_Banco, A_S_tapizada, P_S_En, N_S_Cuero)
        .AddProperties(Property.pushable, Property.cutwithable, Property.knockableP2, Property.lightable, Property.touchableP2)
        .AddSynNamesG(VN_G_Sitz, N_G_Bank, N_G_Leder, N_G_Baenke, N_G_Sitzbaenke)
        .AddSynNamesE(N_E_Leather, N_E_Benches)
        .AddSynNamesS(N_S_Bancos)
        .AddDescription(() => Examine_I10_Bench)
        .SetBackground( true );

        I10_Cut_Up_Bench = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.female, Article.yes, A_G_zerschnitten, N_G_Sitzbank)
        .AddNamesE(Sex.neuter, Article.yes, A_E_cut_up, N_E_Seat)
        .AddNamesS(Sex.male, Article.yes, N_S_Banco, A_S_cortada )
        .AddProperties(Property.pushable, Property.cutwithable, Property.knockable)
        .AddSynNamesG(VN_G_Sitz, N_G_Bank, N_G_Sitzbaenke)
        .AddDescription(() => Examine_I10_Cut_Up_Bench)
        .SetBackground( true );

        I11_Bushwork = new IFObject(LocRef.In, L11_Jungle, Handle_I11_Bushwork )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Gebuesch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bushes )
        .AddNamesS(Sex.male, Article.yes, N_S_Arbusto)
        .AddProperties(Property.lightable, Property.searchableP3)
        .AddSynNamesG(N_G_Busch, N_G_Buesche, N_G_Bueschen, N_G_Straeucher, N_G_Strauch)
        .AddSynNamesE(N_E_Bush, N_E_Bushes, N_E_Work, N_E_Shrubs, N_E_Shrub, N_E_Bushwork)
        .AddSynNamesS(N_S_Maleza, N_S_Arbustos)
        .SetBackground( true )
        .AddDescription(() => Examine_I11_Bushwork);

        I11_Path = new IFObject(LocRef.In, L11_Jungle, Handle_I11_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
          .AddSynNamesG(N_G_Pfade)
          .AddSynNamesE(N_E_Paths)
          .AddSynNamesS(N_S_Senderos)
      .AddProperties(Property.followable)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I11_Path);

        I11_Trees = new IFObject(LocRef.In, L11_Jungle, Handle_I11_Trees)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Baeume)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Trees)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arboles)
        .AddSynNamesG(N_G_Baum, N_G_Blaetter, N_G_Blattwerk, N_G_Rinde)
        .AddSynNamesE(N_E_Tree, VN_E_Bark, N_E_Leaves, VN_E_Bark )
        .AddSynNamesS(N_S_Arbol, N_S_Hojas, N_S_Corteza )
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.shinetarget, Property.shoottarget)
        .SetBackground(true)
        .SetController(Do_I11_Trees)
        .AddDescription(() => Examine_I11_Trees);

        I11_Jungle = new IFObject(LocRef.In, L11_Jungle)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I11_Jungle);

        I12_Bushes = new IFObject(LocRef.In, L12_Jungle, Handle_I12_Bushes)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Buesche)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Bushes)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arbustos)
        .AddSynNamesG(N_G_Busch, N_G_Buschwerk, N_G_Gebuesch, N_G_Bueschen, N_G_Straeucher, N_G_Strauch)
        .AddSynNamesE(N_E_Bush, N_E_Shrubs, N_E_Shrub)
          .AddProperties(Property.lightable, Property.searchableP2)
      .SetBackground( true )
        .AddDescription(() => Examine_I12_Bushes)
        .SetController(Do_I12_Bush)
        .AddContentUnder(1);

        I12_Path = new IFObject(LocRef.In, L12_Jungle, Handle_I12_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
          .AddSynNamesG(N_G_Pfade)
          .AddSynNamesE(N_E_Paths)
          .AddSynNamesS(N_S_Senderos)
        .AddProperties(Property.followable)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I12_Path);

        I12_Leaves = new IFObject(LocRef.In, L12_Jungle, Handle_I12_Leaves)
        .AddNamesG(Sex.neuter_pl, Article.yes, N_G_Blaetter)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Leaves)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Hojas)
        .AddSynNamesG( N_G_Kronendach, N_G_Blaetterdach, N_G_Baldachin, N_G_Blaettern, N_G_Blattwerk)
        .AddSynNamesE(N_E_Canopy, N_E_Overstory, N_E_Ceiling)
        .AddSynNamesE(N_S_Dosel, P_S_De, A_S_arborea)
        .SetBackground( true )
        .AddDescription(() => Examine_I12_Leaves)
        .AddProperties(Property.rakeable, Property.pushwithableP3, Property.pullableP3, Property.moveableP3, Property.pushasideable, Property.lightable);


        I12_Jungle = new IFObject(LocRef.In, L12_Jungle)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I12_Jungle);

        I12_Trees = new IFObject(LocRef.In, L12_Jungle, Handle_I12_Trees)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Baeume)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Trees )
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arboles)
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.lightable, Property.shinetarget, Property.shoottarget)
        .AddSynNamesG(N_G_Baum, N_G_Rinde)
        .AddSynNamesE(N_E_Tree, VN_E_Bark )
        .AddSynNamesS(N_S_Arbol, N_S_Hojas, N_S_Corteza)
        .SetBackground(true)
        .AddDescription(() => Examine_I12_Trees);

        I12_Tree = new IFObject(LocRef.In, I00_Zerotank, Handle_I12_Tree)
        .AddNamesG(Sex.male, Article.yes, N_G_Baumstamm)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tree, N_E_Trunk)
        .AddNamesS(Sex.male, Article.yes, N_S_Tronco, P_S_De, N_S_Arbol )
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.lightable, Property.shinetarget, Property.shoottarget)
        .AddSynNamesG(N_G_Baum, N_G_Stamm)
        .AddSynNamesS(P_S_De)
        .SetBackground( true )
        .AddDescription(() => Examine_I12_Tree);

        I12_Tree_House = new IFObject(LocRef.In, I00_Zerotank, Handle_I12_Tree_House)
        .AddNamesG(Sex.neuter, Article.yes, A_G_hoh, N_G_Baumhaus)
        .AddNamesE(Sex.neuter, Article.yes, A_E_high, N_E_Tree, N_E_House)
        .AddNamesS(Sex.female, Article.yes, N_S_Casa, P_S_De, Art_S_El, N_S_Arbol)
        .AddProperties( Property.climbableP3, Property.climbuptoable, Property.lightable)
        .AddSynNamesG(N_G_Haus)
        .AddSynNamesE(N_E_Treehouse)
        .SetBackground( true )
        .AddDescription(() => Examine_I12_Tree_House);

        I12_Anaconda = new IFObject(LocRef.In, I00_Zerotank, Handle_I12_Anaconda)
        .AddNamesG(Sex.female, Article.yes, N_G_Boa)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Boa)
        .AddNamesS(Sex.female, Article.yes, N_S_Boa)
        .AddSynNamesG(N_G_Schlange)
        .AddSynNamesE(N_E_Snake)
        .AddSynNamesS(N_S_Serpiente)
        .AddDescriptionLoc(() => LocDesc_I12_Anaconda)
        .AddProperties( Property.talkable, Property.beatable, Property.pushable, Property.moveableP3, Property.lightable)
        .AddDescription(() => Examine_I12_Anaconda);

        I12_Low_Leaf = new IFObject(LocRef.In, I00_Zerotank, Handle_I12_Low_Leaf)
        .AddNamesG(Sex.neuter, Article.yes, A_G_niedrig, N_G_Blatt)
        .AddNamesE(Sex.female, Article.yes, A_E_low, N_E_Leaf )
        .AddNamesS(Sex.female, Article.yes, N_S_Hoja, VA_S_baja)
        .AddSynNamesG( A_G_horizontal, A_G_waagerecht )
        .AddSynNamesE(A_E_horizontal)
        .AddSynNamesS(A_S_horizontal)
        .SetBackground( true )
        .AddDescription(() => Examine_I12_Low_Leaf)
        .AddProperties( Property.placeontarget, Property.lightable, Property.touchable)
        .AddContentOn(5);

        I13_Bushes = new IFObject(LocRef.In, L13_Jungle, Handle_I13_Bushes )
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Buesche)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Bushes)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arbustos)
        .AddProperties(Property.lightable, Property.searchableP3, Property.shinetarget)
        .SetBackground(true)
        .AddSynNamesG(N_G_Busch, N_G_Buschwerk, N_G_Gebuesch, N_G_Bueschen, N_G_Straeucher, N_G_Strauch)
        .AddSynNamesE(N_E_Bush, N_E_Shrubs, N_E_Shrub)
        .AddDescription(() => Examine_I13_Bushes)
        .AddContentUnder(1);

        I13_Trees = new IFObject(LocRef.In, L13_Jungle, Handle_I13_Trees)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Baeume)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Trees)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arboles)
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.lightable, Property.shinetarget, Property.shoottarget)
        .AddSynNamesG(N_G_Baum, N_G_Blaetter, N_G_Blattwerk, N_G_Rinde)
        .AddSynNamesE(N_E_Tree, VN_E_Bark, N_E_Leaves, VN_E_Bark)
        .AddSynNamesS(N_S_Arbol, N_S_Hojas, N_S_Corteza)
        .SetBackground(true)
        .AddDescription(() => Examine_I13_Trees);

        I13_Plaque = new IFObject(LocRef.In, L13_Jungle, Handle_I13_Plaque )
        .AddNamesG(Sex.female, Article.yes, N_G_Plakette)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Plaque)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Placa)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I13_Plaque);
        I13_Plaque.IsMentionable = false;

        I13_Path = new IFObject(LocRef.In, L13_Jungle, Handle_I13_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
        .AddProperties(Property.followable)
           .AddSynNamesG(N_G_Pfade)
          .AddSynNamesE(N_E_Paths)
          .AddSynNamesS(N_S_Senderos)
       .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I13_Path);

        I13_Jungle = new IFObject(LocRef.In, L13_Jungle)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I13_Jungle);

        I14_Grass = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Grass )
        .AddNamesG(Sex.neuter, Article.yes, A_G_niedrig, N_G_Gras)
        .AddNamesE(Sex.neuter, Article.yes, A_E_low, N_E_Grass)
        .AddNamesS(Sex.female, Article.yes, N_S_Hierba, VA_S_baja )
        .AddSynNamesE( N_E_Weed)
        .AddDescription(() => Examine_I14_Grass)
        .AddProperties( Property.lightable, Property.eatableP2, Property.touchableP2, Property.pourtarget)
        .SetBackground(true);

        I14_Clearing = new IFObject(LocRef.In, L14_Jungle_Clearing)
        .AddNamesG(Sex.female, Article.yes, N_G_Lichtung)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Clearing)
        .AddNamesS(Sex.male, Article.yes, N_S_Claro)
        .AddDescription(() => Examine_I14_Clearing)
        .SetMCInvis()
        .SetBackground(true);

        I14_Bushes = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Bushes)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Buesche)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Bushes)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Arbustos)
        .AddProperties(Property.lightable, Property.searchableP3)
        .SetBackground(true)
        .AddSynNamesG(N_G_Busch, N_G_Buschwerk, N_G_Gebuesch, N_G_Bueschen, N_G_Straeucher, N_G_Strauch)
        .AddSynNamesE(N_E_Bush, N_E_Shrubs, N_E_Shrub)
        .AddDescription(() => Examine_I14_Bushes)
        .AddContentUnder(1);
        I14_Bushes.IsInvisibleBelow = true;

        /*
        I14_Trees = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Trees)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Baeume)
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.lightable, Property.shinetarget, Property.shoottarget)
         .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Trees)
        .AddSynNamesG(N_G_Baum)
        .AddSynNamesE(N_E_Tree)
        .SetBackground(true)
        .AddDescription(Examine_I14_Trees);
        */

        I14_Stone_Statue = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_II4_Stone_Statue)
        .AddNamesG(Sex.female, Article.yes, N_G_Steinfigur)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Stone, N_E_Statue)
        .AddNamesS(Sex.female, Article.yes, N_S_Figura, P_S_De, N_S_Piedra)
        .AddSynNamesG(N_G_Stein, N_G_Figur, N_G_Statue)
        .AddSynNamesE(N_E_Stone, N_E_Figure)
        .AddSynNamesS(N_E_Estatua)
        .SetBackground(true)
        .AddProperties( Property.pushable, Property.pullable, Property.knockableP2, Property.shoottarget)
        .AddDescription(() => Examine_I14_Stone_Statue);

        I14_Open_Stone_Statue = new IFObject(LocRef.In, I00_Zerotank, Handle_II4_Open_Stone_Statue)
        .AddNamesG(Sex.female, Article.yes, A_G_geoeffnet, N_G_Steinfigur)
        .AddNamesE(Sex.neuter, Article.yes, A_E_opened, N_E_Stone, N_E_Statue)
        .AddNamesS(Sex.female, Article.yes, N_S_Figura, P_S_De, N_S_Piedra, A_S_abierta)
        .AddSynNamesG(N_G_Stein, N_G_Figur)
        .AddSynNamesE(N_E_Stone, N_E_Figure)
        .SetBackground(true)
        .AddProperties(Property.pushable, Property.pullable, Property.shoottarget)
        .AddDescription(() => Examine_I14_Open_Stone_Statue);

        I14_Jungle = new IFObject(LocRef.In, L14_Jungle_Clearing)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I14_Jungle);

        /*
        I14_Slippery_Grass = new IFObject(LocRef.In, L14_Jungle_Clearing)
        .AddNamesG(Sex.neuter, Article.yes, A_G_glitschig, N_G_Gras)
        .AddNamesE(Sex.neuter, Article.yes, A_E_slippery, N_E_Grass)
        .AddDescription(Examine_I14_Slippery_Grass)
        .SetBackground(true);
        */

        I14_Palms = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_II4_Palms)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Palmen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Palm, N_E_Trees)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Palmeras)
        .AddSynNamesG(N_G_Blaetter, N_G_Baeume, N_G_Blattwerk)
        .AddSynNamesE(N_E_Leaves, N_E_Palms, N_E_Trees)
        .AddSynNamesS(N_S_Arboles, N_S_Hojas)
        .AddDescription(() => Examine_I14_Palms)
        .AddProperties( Property.shakeableP3, Property.throwtargetP3, Property.climbableP3, Property.climbupableP2, Property.stretchtargetP3, Property.shoottarget)
          .SetMCInvis()
      .SetBackground(true);

        I14_Palm_Left = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_II4_Palm_Left)
        .AddNamesG(Sex.female, Article.yes, A_G_links, N_G_Palme)
        .AddNamesE(Sex.neuter, Article.yes, A_E_left, N_E_Palm)
        .AddNamesS(Sex.female, Article.yes, N_S_Palmera, P_S_De, Art_S_La, N_S_Izquierda)
        .AddSynNamesG(N_G_Baum)
        .AddSynNamesE(N_E_Tree)
        .AddSynNamesS(N_S_Arbol)
        .AddDescription(() => Examine_I14_Palm_Left)
        .AddProperties(Property.shakeableP3, Property.climbableP3, Property.climbupableP2, Property.tietarget, Property.shoottarget)
        .SetBackground(true);

        I14_Palm_Right = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_II4_Palm_Right)
        .AddNamesG(Sex.female, Article.yes, A_G_rechts, N_G_Palme)
        .AddNamesE(Sex.neuter, Article.yes, A_E_right, N_E_Palm)
        .AddNamesS(Sex.female, Article.yes, N_S_Palmera, P_S_De, Art_S_La, N_S_Derecha)
        .AddSynNamesG(N_G_Baum)
        .AddSynNamesE(N_E_Tree)
        .AddSynNamesS(N_S_Arbol)
        .AddDescription(() => Examine_I14_Palm_Right)
        .AddProperties(Property.shakeableP3, Property.climbableP3, Property.climbupableP2, Property.tietarget, Property.shoottarget)
        .SetBackground(true);

        /*
        I14_Bush = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Bush)
        .AddNamesG(Sex.male, Article.yes, N_G_Busch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bush)
        .AddDescription(Examine_I14_Bush)
        .AddContentUnder(10)
        .SetMCInvis()
        .SetBackground(true);
        */

        I14_Shed = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_II4_Shed )
        .AddNamesG(Sex.female, Article.yes, N_G_Huette)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shed)
        .AddNamesS(Sex.female, Article.yes, N_S_Cabana)
        .AddDescription(() => Examine_I14_Shed)
        .AddSynNamesE(N_E_Hut)
        .AddSynNamesS( N_S_Cobertizo, N_S_Choza )
        .AddProperties( Property.enterable, Property.knockable, Property.throwtargetP3, Property.gotoable )
        .SetBackground(true);

        I14_Door = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Door)
        .AddNamesG(Sex.female, Article.yes, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta)
        .AddDescription(() => Examine_I14_Door)
        .AddProperties(Property.closeableP1, Property.closed, Property.shinetarget, Property.gothroughable, Property.knockable, Property.shoottarget)
        .SetBackground(true);

        I14_Path = new IFObject(LocRef.In, L14_Jungle_Clearing, Handle_I14_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
        .AddProperties(Property.followable)
          .AddSynNamesG(N_G_Pfade)
          .AddSynNamesE(N_E_Paths)
          .AddSynNamesS(N_S_Senderos)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I14_Path);


        I15_Slope = new IFObject(LocRef.In, L15_Slope, Handle_I15_Slope)
        .AddNamesG(Sex.male, Article.yes, A_G_steil, N_G_Hang)
        .AddNamesE(Sex.neuter, Article.yes, A_E_steep, N_E_Slope)
        .AddNamesS(Sex.female, Article.yes, N_S_Pendiente, A_S_pronunciada)
        .AddProperties(Property.climbupable, Property.climbableP3)
        .AddDescription(() => Examine_I15_Slope)
        .AddSynNamesG( N_G_Abhang )
        .SetBackground( true );

        I15_Tree = new IFObject(LocRef.In, L15_Slope, Handle_I15_Tree )
        .AddNamesG(Sex.male, Article.yes, N_G_Baum)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tree)
        .AddNamesS(Sex.male, Article.yes, N_S_Arbol)
        .AddProperties(Property.climbableP3, Property.climbupable, Property.shakeableP3, Property.throwtargetP3, Property.shoottarget)
        .AddSynNamesG( N_G_Baumstamm, N_G_Birke )
        .AddSynNamesE(N_E_Trunk, N_E_Birch, VN_E_Bark)
        .AddSynNamesS(N_S_Tronco, N_S_Abedul)
        .AddDescription(() => Examine_I15_Tree)
        .AddContentAt(1)
        .SetBackground( true );
        I15_Tree.IsInvisibleAt = true;

        I15_Dry_Leaves = new IFObject(LocRef.In, L15_Slope, Handle_I15_Dry_Leaves)
        .AddNamesG(Sex.neuter_pl, Article.yes, A_G_trocken, N_G_Blaetter)
        .AddNamesE(Sex.neuter_pl, Article.yes, A_E_dry, N_E_Leaves)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Hojas, A_S_seca )
        .AddSynNamesG(N_G_Laub, N_G_Blaettern, N_G_Blattwerk)
        .SetController(Do_I15_Dry_Leaves)
        .AddSynNamesE(N_E_Leaf)
        .AddDescription(() => Examine_I15_Dry_Leaves)
        .AddContentAt(1)
        .AddProperties(Property.rakeable, Property.takeable, Property.lightable)
        .SetBackground(true);

        I15_Leaf_Pile = new IFObject(LocRef.In, I00_Zerotank, Handle_I15_Leaf_Pile)
        .AddNamesG(Sex.male, Article.yes, N_G_Laubhaufen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Leaf, N_E_Pile)
        .AddNamesS(Sex.male, Article.yes, N_S_Monton, P_S_De, N_S_Hojas )
        .AddSynNamesG(N_G_Laub, N_G_Haufen, N_G_Blaetter, N_G_Blattwerk)
        .AddSynNamesE(N_E_Leaves )
        .AddDescription(() => Examine_I15_Leaf_Pile)
        .AddDescriptionLoc(() => LocRef_I15_Leaf_Pile)
        .AddContentAt(1)
        .AddProperties(Property.fillitem, Property.rakeable, Property.lightable );

        I15_Planting_Hole = new IFObject(LocRef.In, I00_Zerotank, Handle_I15_Planting_Hole)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Pflanzloch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Planting, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Hoyo, P_S_De, N_S_Plantacion )
        .AddSynNamesG(NV_G_Pflanze, N_G_Loch)
        .AddDescription(() => Examine_I15_Planting_Hole)
        .AddDescriptionLoc(() => LocRef_I15_Planting_Hole)
        .AddContentAt(1)
        .AddProperties(Property.planttargetP1, Property.digableP3);

        I15_Hill = new IFObject(LocRef.In, L15_Slope, Handle_I15_Hill )
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill )
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .AddDescription(() => Examine_I15_Hill)
        .AddProperties( Property.climbupable, Property.climbableP3)
        .SetMCInvis()
        .SetBackground(true);

        I15_Rubble = new IFObject(LocRef.In, L15_Slope, Handle_I15_Rubble )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Geroell)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rubble)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Escombros)
        .AddDescription(() => Examine_I15_Rubble)
        .AddProperties(Property.digable )
        .AddSynNamesE( N_E_Gravel )
        .AddSynNamesS(N_S_Piedras)
        .SetMCInvis()
        .SetBackground(true);


        I16_Slope = new IFObject(LocRef.In, L16_Hill, Handle_I16_Slope)
        .AddNamesG(Sex.male, Article.yes, A_G_steil, N_G_Hang)
        .AddNamesE(Sex.neuter, Article.yes, A_E_steep, N_E_Slope)
        .AddNamesS(Sex.female, Article.yes, N_S_Pendiente, A_S_pronunciada)
        .AddProperties(Property.climbdownable )
        .AddDescription(() => Examine_I16_Slope)
        .AddSynNamesG(N_G_Abhang)
        .SetBackground(true);

        I16_Rubble = new IFObject(LocRef.In, L16_Hill, Handle_I16_Rubble)
          .AddNamesG(Sex.neuter, Article.yes, N_G_Geroell)
          .AddNamesE(Sex.neuter, Article.yes, N_E_Rubble)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Escombros)
          .AddDescription(() => Examine_I16_Rubble)
        .AddSynNamesE(N_E_Gravel)
        .AddSynNamesS(N_S_Piedras)
        .AddProperties(Property.digable)
        .SetMCInvis()
          .SetBackground(true);

        I16_Lookout = new IFObject(LocRef.In, L16_Hill, Handle_I16_Lookout)
        .AddNamesG(Sex.male, Article.yes, N_G_Ausguck)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Lookout)
        .AddNamesS(Sex.male, Article.yes, N_S_Mirador)
        .AddSynNamesS( N_S_Puesto, P_S_De, N_S_Vigilancia, N_S_Vigia, N_S_Cofa)
        .SetBackground(true)
        .AddProperties(Property.climbableP3, Property.climbuptoable, Property.throwtargetP3)
        .AddDescription(() => Examine_I16_Lookout);

        I16_Pirate_Flag = new IFObject(LocRef.In, L16_Hill, Handle_I16_Pirate_Flag)
            .AddNamesG(Sex.female, Article.yes, N_G_Piratenflagge)
            .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Flag)
        .AddNamesS(Sex.female, Article.yes, N_S_Bandera, NA_S_pirata)
        .AddSynNamesS(N_S_Jolly, N_S_Roger)
            .AddSynNamesG(N_G_Flagge)
            .SetBackground(true)
            .AddSynNamesG(N_G_Flagge, N_G_Jolly, N_G_Roger)
            .AddSynNamesE(N_E_Jolly, N_E_Roger)
            .AddDescription(() => Examine_I16_Pirate_Flag);

        I16_Mast = new IFObject(LocRef.In, L16_Hill, Handle_I16_Mast)
        .AddNamesG(Sex.male, Article.yes, N_G_Mast)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mast)
        .AddNamesS(Sex.male, Article.yes, N_S_Mastil)
        .AddSynNamesG( N_G_Brandspuren, N_G_Spuren)
        .AddSynNamesE(N_E_Scorch, N_E_Marks)
        .AddSynNamesS(N_S_Marcas, P_S_De, N_S_Quemaduras)
        .SetBackground( true )
        .AddProperties(Property.climbable, Property.climbupableP3, Property.spreadtarget, Property.throwtargetP3, Property.shoottarget)
        .AddDescription(() => Examine_I16_Mast)
        .AddContentAt(1);
        I16_Mast.IsInvisibleAt = true;

        I16_Slime = new IFObject(LocRef.In, L16_Hill, Handle_I16_Slime)
        .AddNamesG(Sex.male, Article.yes, N_G_Glibber)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Slimes)
        .AddNamesS(Sex.male, Article.yes, N_S_Limo)
        .AddSynNamesE( N_E_Slime, N_E_Goo)
        .AddDescription(() => Examine_I16_Slime)
        .SetBackground( true )
        .AddProperties(Property.eatable, Property.cleanable);

        I16_Mountains = new IFObject(LocRef.In, L16_Hill, Handle_I16_Mountains)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa)
        .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
        .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I16_Mountains);

        I16_Hill = new IFObject(LocRef.In, L16_Hill, Handle_I16_Hill)
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
           .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
     .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I16_Hill);

        I16_Path = new IFObject(LocRef.In, L16_Hill, Handle_I16_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
        .AddProperties(Property.followable )
          .AddSynNamesS(N_S_Senderos)
        .SetBackground( true )
        .SetMCInvis()
        .AddDescription(() => Examine_I16_Path);

        I16_Leaf_Litter = new IFObject(LocRef.In, I00_Zerotank, Handle_I16_Leaf_Litter )
        .AddNamesG(Sex.male, Article.yes, N_G_Laubhaufen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Leaf, N_E_Litter)
        .AddNamesS(Sex.male, Article.yes, N_S_Monton, P_S_De, N_S_Hojas)
        .AddSynNamesG(N_G_Laub, N_G_Haufen, N_G_Blaetter, N_G_Blattwerk)
        .AddSynNamesE(N_E_Leaves, N_E_Pile)
        .AddDescription(() => Examine_I16_Leaf_Litter)
        .AddProperties(Property.rakeable, Property.pourtarget, Property.tiptarget, Property.lightable, Property.soakable)
        .AddDescriptionLoc(() => LocDesc_I16_Leaf_Litter);

        I16_Rum_Soaked_Leaf_Litter = new IFObject(LocRef.In, I00_Zerotank, Handle_I16_Rum_Soaked_Leaf_Litter)
        .AddNamesG(Sex.male, Article.yes, A_G_rumgetraenkt, N_G_Laubhaufen)
        .AddNamesE(Sex.neuter, Article.yes, A_E_rumsoaked, N_E_Leaf, N_E_Litter)
        .AddNamesS(Sex.male, Article.yes, N_S_Monton, P_S_De, N_S_Hojas, A_S_empanada, P_S_En, N_S_Ron)
        .AddSynNamesG(N_G_Laub, N_G_Haufen, N_G_Blaetter, N_G_Blattwerk)
        .AddSynNamesE(N_E_Leaves, N_E_Pile)
        .AddProperties( Property.pourtarget, Property.tiptarget, Property.lightable, Property.soakable)
        .AddDescription(() => Examine_I16_Rum_Soaked_Leaf_Litter);

        I16_Burning_Leaf_Litter = new IFObject(LocRef.In, I00_Zerotank, Handle_I16_Burning_Leaf_Litter)
        .AddNamesG(Sex.male, Article.yes, A_G_brennend, N_G_Laubhaufen)
        .AddNamesE(Sex.neuter, Article.yes, A_E_burning, N_E_Leaf, N_E_Litter)
        .AddNamesS(Sex.male, Article.yes, N_S_Monton, P_S_De, N_S_Hojas, A_S_ardiende)
        .AddSynNamesG(N_G_Laub, N_G_Haufen, N_G_Blaetter, VN_G_Feuer, N_G_Blattwerk)
        .AddSynNamesE(N_E_Pile, N_E_Leaves, VN_E_Fire )
        .AddSynNamesS(N_S_Fuego)
        .AddProperties(Property.pourtarget, Property.tiptarget, Property.lightable, Property.extinguishable, Property.soakable)
        .AddDescription(() => Examine_I16_Burning_Leaf_Litter);

        I16_Wet_Leaf_Litter = new IFObject(LocRef.In, I00_Zerotank, Handle_I16_Wet_Leaf_Litter)
        .AddNamesG(Sex.male, Article.yes, A_G_nass, N_G_Laubhaufen)
        .AddNamesE(Sex.neuter, Article.yes, A_E_wet, N_E_Leaf, N_E_Litter)
        .AddNamesS(Sex.male, Article.yes, N_S_Monton, P_S_De, N_S_Hojas, A_S_mojada)
        .AddSynNamesG(N_G_Laub, N_G_Haufen, N_G_Blaetter, N_G_Blattwerk)
        .AddSynNamesE(N_E_Leaves, N_E_Pile)
        .AddProperties(Property.pourtarget, Property.tiptarget, Property.lightable, Property.eatableP3, Property.soakable)
        .AddDescription(() => Examine_I16_Wet_Leaf_Litter);

        I16_Island = new IFObject(LocRef.In, L16_Hill)
        .AddNamesG(Sex.female, Article.yes, N_G_Insel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Island)
        .AddNamesS(Sex.female, Article.yes, N_S_Isla)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I16_Island);

        I16_River = new IFObject(LocRef.In, L16_Hill, Handle_I16_River )
        .AddNamesG(Sex.male, Article.yes, N_G_Fluss)
        .AddNamesE(Sex.neuter, Article.yes, N_E_River)
        .AddNamesS(Sex.male, Article.yes, N_S_Rio)
        .AddDescription(() => Examine_I16_River)
        .AddProperties(Property.drinkfromable)
        .SetBackground(true);

        I17_River = new IFObject(LocRef.In, L17_River, Handle_I17_River)
        .AddNamesG(Sex.male, Article.yes, N_G_Fluss)
        .AddNamesE(Sex.neuter, Article.yes, N_E_River)
        .AddNamesS(Sex.male, Article.yes, N_S_Rio)
        .AddDescription(() => Examine_I17_River)
        .AddProperties( Property.cleantool, Property.fillitem, Property.drinkfromable, Property.swimableP2)
        .SetBackground( true );

        I17_Water = new IFObject(LocRef.In, L17_River, Handle_I17_Water)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .AddDescription(() => Examine_I17_Water)
        .AddProperties( Property.cleantool, Property.fillitem, Property.drinkable)
        .SetMCInvis()
        .SetBackground(true);

        I17_Waterfall = new IFObject(LocRef.In, L17_River, Handle_I17_Waterfall )
        .AddNamesG(Sex.male, Article.yes, N_G_Wasserfall)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Waterfall)
        .AddNamesS(Sex.female, Article.yes, N_S_Cascada)
        .AddSynNamesG(N_G_Wasser, N_G_Fall)
        .AddSynNamesE(N_E_Water, N_E_Fall)
        .AddSynNamesS(N_S_Catarata)
        .AddDescription(() => Examine_I17_Waterfall)
        .AddProperties( Property.cleantool, Property.fillitem, Property.drinkfromable)
        .SetBackground( true );

        I17_Mountain = new IFObject(LocRef.In, L17_River, Handle_I17_Mountain)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesG(N_G_Bergspitze, N_G_Spitze)
        .AddSynNamesE(N_G_Top, N_E_Mountaintop)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddDescription(() => Examine_I17_Mountain)
          .AddProperties(Property.climbable, Property.climbupableP3, Property.throwtargetP3)
      .SetMCInvis()
        .SetBackground( true );

        I17_Sluice_Gate = new IFObject(LocRef.In, L17_River, Handle_I17_Sluice_Gate)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Schuetzbrett)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sluice, N_E_Gate)
        .AddNamesS(Sex.female, Article.yes, N_S_Tabla, P_S_De, Art_S_La, N_S_Compuerta)
        .AddSynNamesG(N_G_Schuetz, N_G_Brett, N_G_Falle, N_G_Stellfalle, N_G_Brett)
        .AddSynNamesS(N_S_Tablon)
        .AddSynNamesE( VN_E_Board)

        .AddDescription(() => Examine_I17_Sluice_Gate)
        .SetBackground( true )
        .AddProperties(Property.pullableP2, Property.liftable, Property.leverableP3, Property.knockable, Property.throwtargetP3, Property.breakable, Property.pryableP3);

        I17_Side_Arm = new IFObject(LocRef.In, L17_River)
        .AddNamesG(Sex.male, Article.yes, A_G_ausgetrocknet, N_G_Seitenarm)
        .AddNamesE(Sex.neuter, Article.yes, A_E_dry, N_E_Side, N_E_Arm)
        .AddNamesS(Sex.male, Article.yes, N_S_Brazo, A_S_lateral )
        .AddSynNamesG(N_G_Seiten, N_G_Arm)
        .AddDescription(() => Examine_I17_Side_Arm)
        .SetBackground( true );

        I17_Hole = new IFObject(LocRef.In, L17_River, Handle_I17_Hole)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero )
        .AddDescription(() => Examine_I17_Hole)
        .AddProperties( Property.climbdownable)
        .SetBackground( true );

        I17_Bay = new IFObject(LocRef.In, L17_River)
        .AddNamesG(Sex.female, Article.yes, N_G_Bucht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bay)
        .AddNamesS(Sex.female, Article.yes, N_S_Bahia)
        .AddDescription(() => Examine_I17_Bay)
        .AddProperties(Property.throwtargetP3)
        .SetMCInvis()
        .SetBackground( true );

        I17_Sea = new IFObject(LocRef.In, L17_River, Handle_I17_Sea )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .AddProperties(Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I17_Sea);

        I18_Graves = new IFObject(LocRef.In, L18_Outside_Pirates_Lair, Handle_I18_Graves )
        .AddNamesG(Sex.neuter_pl, Article.yes, N_G_Graeber)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Graves)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Tumbas)
        .AddSynNamesG(N_G_Kreuz, NV_G_Grab)
        .AddSynNamesE(N_E_Cross, N_E_Grave)
        .AddSynNamesS(N_S_Tumba )
          .AddProperties(Property.throwtargetP3 )
      .SetBackground( true )
        .AddDescription(() => Examine_I18_Graves);

        I18_Gravecross_Shabby = new IFObject(LocRef.In, L18_Outside_Pirates_Lair, Handle_I18_Gravecross_Shabby)
        .AddNamesG(Sex.neuter, Article.yes, A_G_schaebig, N_G_Grabkreuz)
        .AddNamesE(Sex.neuter, Article.yes, A_E_shabby, N_E_Grave, N_E_Cross)
        .AddNamesS(Sex.female, Article.yes, N_S_Cruz, A_S_destardelada, P_S_De, Art_S_La, N_S_Tumba)
        .AddSynNamesG(N_G_Kreuz, N_G_Holzkreuz, NV_G_Grab, N_G_Schrift, N_G_Buchstaben, N_G_Kreuze, N_G_Holz, N_G_Captain, N_G_Curtz)
        .AddSynNamesS(NA_S_madera, N_S_Letras, N_S_Escritura, P_S_De, Art_S_La, N_S_Tumba, N_S_Capitan, N_S_Curtz, A_S_funeraria)
        .AddSynNamesE( N_E_Captain, N_E_Curtz, N_E_Letters, N_E_Letter)
        .AddContentAt(1)
        .AddProperties(Property.readable, Property.touchable, Property.lightable, Property.pushable, Property.throwtargetP3)
        .AddDescription(() => Examine_I18_Gravecross_Shabby)
        .SetBackground( true )
        .AddDescription(() => Examine_I18_Gravecross_Shabby);
        I18_Gravecross_Shabby.IsInvisibleAt = true;

        I18_Gravecross_Crooked = new IFObject(LocRef.In, I00_Zerotank, Handle_I18_Gravecross_Crooked)
        .AddNamesG(Sex.neuter, Article.yes, A_G_schief, N_G_Grabkreuz)
        .AddNamesE(Sex.neuter, Article.yes, A_E_crooked, N_E_Grave, N_E_Cross)
        .AddNamesS(Sex.female, Article.yes, N_S_Cruz, A_S_torcida, P_S_De, Art_S_La, N_S_Tumba)
        .AddSynNamesG(N_G_Kreuz, N_G_Schrift, N_G_Buchstaben, N_G_Pater, N_G_Quinn, N_G_Quinns, N_G_Kreuze)
        .AddSynNamesE(N_E_Writing, N_E_Letters, N_E_Father, N_E_Quinn, N_E_Quinns, A_E_wry, N_E_Crosses )
        .AddSynNamesS(N_S_Letras, N_S_Escritura, N_S_Padre, N_S_Quinn, A_S_funeraria )
        .AddContentAt(1)
        .AddProperties(Property.takeable, Property.pulloutable, Property.readable, Property.touchable, Property.lightable, Property.pushable, Property.throwtargetP3)
        .AddDescriptionLoc(() => LocDesc_I18_Gravecross_Crooked)
        .AddDescription(() => Examine_I18_Gravecross_Crooked);

        I18_Small_Hole = new IFObject(LocRef.In, I00_Zerotank, Handle_I18_Small_Hole )
        .AddNamesG(Sex.neuter, Article.yes, A_G_klein, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_small, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero, A_S_pequena)
        .AddProperties(Property.digable, Property.searchableP3 )
        .AddDescription(() => Examine_I18_Small_Hole)
        .AddDescriptionLoc(() => LocDesc_I18_Small_Hole);

        I18_Big_Hole = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.neuter, Article.yes, A_G_gross, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_big, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero, A_S_grande)
        .AddProperties(Property.digable, Property.searchableP3)
        .AddContainer(1)
        .AddDescriptionLoc(() => LocDesc_I18_Big_Hole)
       .AddDescription(() => Examine_I18_Big_Hole);

        I18_Bush = new IFObject(LocRef.In, L18_Outside_Pirates_Lair, Handle_I18_Bush)
        .AddNamesG(Sex.male, Article.yes, A_G_eckig, N_G_Busch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_square, N_E_Bush)
        .AddNamesS(Sex.male, Article.yes, N_S_Arbusto, A_S_cuadrada )
        .AddSynNamesG(N_G_Ranke, N_G_Ranken, N_G_Geflecht, N_G_Gebuesch)
        .AddSynNamesE(N_E_Vine, N_E_Vines, A_E_angular)
        .AddSynNamesS(N_S_Enredadera, N_S_Bejuco )
        .AddContentUnder(10)
        .AddProperties(Property.pluckable, Property.takeable, Property.pullableP3, Property.searchableP2, Property.lightable)
        .SetBackground( true )
        .AddDescription(() => Examine_I18_Bush);
        I18_Bush.IsTakeMCAbleP1 = false;
        I18_Bush.IsTakeMCAbleP2 = false;

        I18_Huts = new IFObject(LocRef.In, L18_Outside_Pirates_Lair)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Huetten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Huts)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Cabanas)
        .AddSynNamesG(N_G_Huette)
        .AddSynNamesE(N_E_Hut)
        .SetBackground(true)
        .AddProperties( Property.throwtarget)
        .AddDescription(() => Examine_I18_Huts);

        I18_Camp = new IFObject(LocRef.In, L18_Outside_Pirates_Lair)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Camp)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Camp)
        .AddNamesS(Sex.male, Article.yes, N_S_Campamento)
        .AddSynNamesG(N_G_Lager)
        .AddSynNamesE(N_E_Lair)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I18_Camp);

        I18_Jungle = new IFObject(LocRef.In, L18_Outside_Pirates_Lair)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I18_Jungle);

        I18_Path = new IFObject(LocRef.In, L18_Outside_Pirates_Lair, Handle_I18_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
          .AddSynNamesS(N_S_Senderos)
        .SetBackground(true)
        .AddProperties( Property.followable)
        .AddDescription(() => Examine_I18_Path);

        I18_Chest = new IFObject(LocRef.In, I00_Zerotank, Handle_I18_Chest)
        .AddNamesG(Sex.female, Article.yes, A_G_modrig, N_G_Kiste)
        .AddNamesE(Sex.neuter, Article.yes, A_E_moldy, N_E_Chest)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, A_S_podrida )
           .AddSynNamesG(N_G_Truhe)
     .AddSynNamesS(A_S_humeda, A_S_mohosa, N_S_Cofre )
        .AddContainer(10)
        .AddProperties(Property.closeableP1, Property.closed, Property.digupableP3, Property.knockable)
        .SetBackground( true )
        .AddDescription(() => Examine_I18_Chest);

        I18_Pirate_Flag = new IFObject(LocRef.In, L18_Outside_Pirates_Lair, Handle_I07_Pirate_Flag)
        .AddNamesG(Sex.female, Article.yes, N_G_Piratenflagge)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Flag)
        .AddNamesS(Sex.female, Article.yes, N_S_Bandera, NA_S_pirata)
        .AddSynNamesS(N_S_Jolly, N_S_Roger)
        .AddSynNamesG(N_G_Flagge)
        .SetBackground(true)
        .AddSynNamesG(N_G_Flagge, N_G_Jolly, N_G_Roger)
        .AddSynNamesE(N_E_Jolly, N_E_Roger)
        .AddDescription(() => Examine_I18_Pirate_Flag);

        I19_Garden_Shed = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I19_Garden_Shed )
        .AddNamesG(Sex.male, Article.yes, N_G_Gartenschuppen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Garden, N_E_Shed)
        .AddNamesS(Sex.male, Article.yes, N_S_Cobertizo, P_S_De, N_S_Jardin )
        .AddSynNamesG(N_G_Schuppen, N_G_Tuer)
        .AddSynNamesE(N_G_Schuppen, N_E_Door)
        .AddContainer(10)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.throwtarget, Property.lightable)
        .SetBackground(true)
        .AddDescription(() => Examine_I19_Garden_Shed);

        I19_Path = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I19_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero)
          .AddSynNamesS(N_S_Senderos)
        .SetBackground(true)
        .AddProperties(Property.followable)
        .AddDescription(() => Examine_I19_Path);

        I19_Pirate_Flag = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I07_Pirate_Flag)
        .AddNamesG(Sex.female, Article.yes, N_G_Piratenflagge)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Flag)
        .AddNamesS(Sex.female, Article.yes, N_S_Bandera, NA_S_pirata)
        .AddSynNamesS(N_S_Jolly, N_S_Roger)
        .AddSynNamesG(N_G_Flagge)
        .SetBackground(true)
        .AddSynNamesG(N_G_Flagge, N_G_Jolly, N_G_Roger)
        .AddSynNamesE(N_E_Jolly, N_E_Roger)
        .AddDescription(() => Examine_I19_Pirate_Flag);

        I19_Shade_Sail = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I19_Shade_Sail )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Sonnensegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shade, N_E_Sail)
        .AddNamesS(Sex.male, Article.yes, N_S_Toldo, P_S_De, N_S_Vela)
        .AddSynNamesG(N_G_Segel)
        .AddSynNamesE(N_E_Sun   )
        .AddSynNamesS(N_S_Sombra, N_S_Sombreo)
        .AddProperties(Property.cutwithable, Property.lightable, Property.pullable)
        .SetBackground(true)
        .AddDescription(() => Examine_I19_Shade_Sail);

        I19_Huts = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I19_Huts )
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Huetten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Huts)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Cabanas)
        .AddProperties(Property.knockable, Property.throwtarget, Property.lightable)
        .AddSynNamesG(N_G_Huette)
        .AddSynNamesE(N_E_Hut)
        .AddSynNamesS(N_S_Cabana)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I19_Huts);

        I19_Pole = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I19_Pole, HandleObj_I19_Pole)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfahl)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Pole)
        .AddNamesS(Sex.male, Article.yes, N_S_Poste)
        .AddSynNames( N_E_Stake)
        .AddProperties(Property.knockable, Property.throwtarget, Property.lightable, Property.kickable, Property.climbupable, Property.climbableP3)
        .AddContentOn(1)
        .AddDescription(() => Examine_I19_Pole)
        .AddDescriptionLoc(() => LocDesc_I19_Pole);

        I19_Camp = new IFObject(LocRef.In, L19_Inside_Pirates_Lair)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Camp)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Camp)
        .AddNamesS(Sex.male, Article.yes, N_S_Campamento)
        .AddSynNamesG(N_G_Lager)
        .AddSynNamesE(N_E_Lair)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I19_Camp);

        I20_Rocket = new IFObject(LocRef.In, L20_Lookout, Handle_I20_Rocket )
        .AddNamesG(Sex.female, Article.yes, N_G_Rakete)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rocket)
        .AddNamesS(Sex.male, Article.yes, N_S_Cohete )
        .AddSynNamesE( N_E_Missile )
        .SetBackground(true)
        .AddProperties(Property.takeable, Property.fireable, Property.startable, Property.throwableP3, Property.shootable, Property.knockable)
        .AddDescription(() => Examine_I20_Rocket);

        I20_Launching_Device = new IFObject(LocRef.In, L20_Lookout, Handle_I20_Launching_Device)
        .AddNamesG(Sex.female, Article.yes, N_G_Abschussvorrichtung)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Launching, N_E_Device )
        .AddNamesS(Sex.male, Article.yes, N_S_Dispositivo, P_S_De, N_S_Lanzamiento)
        .AddSynNamesE(N_E_Launcher, N_E_Launch )
        .AddSynNamesG(N_G_Vorrichtung)
        .SetBackground(true)
        .AddProperties( Property.fireable, Property.startable, Property.activateable, Property.usableP3, Property.shootableP3, Property.knockable)
        .AddDescription(() => Examine_I20_Launching_Device);

        I20_Lookout = new IFObject(LocRef.In, L20_Lookout, Handle_I20_Lookout )
        .AddNamesG(Sex.male, Article.yes, N_G_Ausguck)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Lookout)
            .AddNamesS(Sex.male, Article.yes, N_S_Mirador)
        .AddSynNamesS(N_S_Puesto, P_S_De, N_S_Vigilancia, N_S_Vigia)
        .SetBackground(true)
        .AddProperties(Property.leaveable)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Lookout);

        I20_Mast = new IFObject(LocRef.In, L20_Lookout, Handle_I20_Mast)
        .AddNamesG(Sex.male, Article.yes, N_G_Mast)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mast)
        .AddNamesS(Sex.male, Article.yes, N_S_Mastil)
        .SetBackground(true)
        .AddProperties(Property.climbdownable)
        .AddDescription(() => Examine_I20_Mast)
        .AddContentAt(1);

        I20_Mountains = new IFObject(LocRef.In, L20_Lookout)
        .AddNamesG(Sex.male, Article.yes, N_G_Berg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana)
        .AddSynNamesE(N_E_Mountains)
        .AddSynNamesG(N_G_Berge)
        .AddSynNamesS(N_S_Montanas, N_S_Cordillera, N_S_Cadena, P_S_De, A_S_montanosa)
        .AddProperties(Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Mountains);

        I20_Pirate_Flag = new IFObject(LocRef.In, L20_Lookout, Handle_I07_Pirate_Flag)
        .AddNamesG(Sex.female, Article.yes, N_G_Piratenflagge)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Flag)
        .AddNamesS(Sex.female, Article.yes, N_S_Bandera, NA_S_pirata)
        .AddSynNamesS(N_S_Jolly, N_S_Roger)
        .AddSynNamesG(N_G_Flagge)
        .SetBackground(true)
        .AddSynNamesG(N_G_Flagge, N_G_Jolly, N_G_Roger)
        .AddSynNamesE(N_E_Jolly, N_E_Roger)
        .AddDescription(() => Examine_I20_Pirate_Flag);

        I20_Sea = new IFObject(LocRef.In, L20_Lookout, Handle_I20_Sea )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Sea);

        I20_Jungle = new IFObject(LocRef.In, L20_Lookout)
        .AddNamesG(Sex.male, Article.yes, N_G_Dschungel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Jungle)
        .AddNamesS(Sex.female, Article.yes, N_S_Selva)
        .AddSynNamesG(N_G_Urwald, N_G_Dickicht, N_G_Wildnis, N_G_Mangrove)
        .AddSynNamesE(N_E_Rainforest, N_E_Forest, N_E_Wilds, N_E_Bushs)
        .AddSynNamesS(N_S_Jungla, N_S_Bosque, N_S_Maleza, N_S_Arbustos, N_S_Manglar, N_S_Naturaleza, A_S_salvaje)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Jungle);

        I20_Horizon = new IFObject(LocRef.In, L20_Lookout)
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .AddProperties(Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Horizon);

        I20_Island = new IFObject(LocRef.In, L20_Lookout)
        .AddNamesG(Sex.female, Article.yes, N_G_Insel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Island)
        .AddNamesS(Sex.female, Article.yes, N_S_Isla)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I20_Island);

        I21_Sea = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Water )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .SetBackground(true)
        .AddSynNamesG(N_G_See)
        .AddProperties( Property.cleantool, Property.fillitem, Property.drinkfromable, Property.paddletarget)
        .SetMCInvis()
        .AddDescription(() => Examine_I21_Sea);

        I21_Beach = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Beach )
        .AddNamesG(Sex.male, Article.yes, A_G_sandig, N_G_Strand)
        .AddNamesE(Sex.neuter, Article.yes, A_E_sandy, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
               .AddSynNamesG(N_G_Sandstrand)
 .AddProperties(Property.digable)
        .SetBackground(true)
        .AddProperties(Property.paddletargetP3)
        .AddDescription(() => Examine_I21_Beach);

        I21_Water = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Water)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground(true)
        .AddProperties(Property.cleantool, Property.fillitem, Property.drinkable, Property.paddletarget)
        .AddDescription(() => Examine_I21_Water);


        I21_Horizon = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Horizon )
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .AddProperties(Property.throwtargetP3, Property.paddletargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I21_Horizon);

        I21_Boat = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Boat )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Boot)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Boat)
        .AddNamesS(Sex.female, Article.yes, N_S_Barca)
        .AddSynNamesS(N_S_Bote, N_S_Embarcacion)
        .AddProperties(Property.climboutable, Property.leaveableP3, Property.knockable, Property.searchable, Property.breakable, Property.paddleable)
        .SetBackground(true)
        .AddDescription(() => Examine_I21_Boat);

        I21_Island = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Island)
          .AddNamesG(Sex.female, Article.yes, N_G_Insel)
          .AddNamesE(Sex.neuter, Article.yes, N_E_Island)
        .AddNamesS(Sex.female, Article.yes, N_S_Isla)
          .SetBackground(true)
        .AddProperties(Property.paddletargetP3)
        .SetMCInvis()
          .AddDescription(() => Examine_I21_Island);


        I21_Bench = new IFObject(LocRef.In, L21_Boat_Shore, Handle_I21_Bench)
          .AddNamesG(Sex.female_pl, Article.yes, N_G_Baenke)
          .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Benches)
          .AddNamesS(Sex.male_pl, Article.yes, N_S_Bancos)
        .AddProperties(Property.knockable)
          .AddSynNamesG(N_G_Bank, N_G_Sitzbank, N_G_Sitzbaenke)
          .AddSynNamesE(N_E_Bench)
          .AddSynNamesS(N_S_Banco)
          .SetBackground(true)
          .AddDescription(() => Examine_I21_Bench);

        I22_Boat = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Boat)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Boot)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Boat)
        .AddNamesS(Sex.female, Article.yes, N_S_Barca)
        .AddSynNamesS(N_S_Bote, N_S_Embarcacion)
        .AddProperties(Property.climboutable, Property.knockable, Property.searchable, Property.breakable, Property.paddleable)
        .SetBackground(true)
        .AddDescription(() => Examine_I22_Boat);

        I22_Sea = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Water)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .SetBackground(true)
        .AddSynNamesG(N_G_See)
        .AddProperties(Property.cleantool, Property.fillitem, Property.jumpinable, Property.drinkfromable)
        .SetMCInvis()
        .AddDescription(() => Examine_I22_Sea);

        I22_Island = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Island)
        .AddNamesG(Sex.female, Article.yes, N_G_Insel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Island)
        .AddNamesS(Sex.female, Article.yes, N_S_Isla)
        .AddProperties(Property.paddletargetP3)
        .SetBackground(true)
        .AddDescription(() => Examine_I22_Island);

        I22_Water = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Water)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground(true)
        .AddProperties(Property.cleantool, Property.fillitem, Property.jumpinable, Property.drinkable)
        .AddDescription(() => Examine_I22_Water);

        I22_UFO = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_UFO)
        .AddNamesG(Sex.female, Article.yes, N_G_Flugkapsel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Flight, N_E_Capsule)
        .AddNamesS(Sex.female, Article.yes, N_S_Capsula, P_S_De, N_S_Vuelo)
        .AddSynNamesS(N_S_OVNI)
        .AddSynNamesG(N_G_UFO, N_G_Flug, N_G_Kapsel)
        .AddSynNamesE(N_E_UFO)
        .SetBackground(true)
        .AddDescription(() => Examine_I22_UFO);

        I22_Horizon = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Horizon)
        .AddNamesG(Sex.male, Article.yes, N_G_Horizont)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Horizon)
        .AddNamesS(Sex.male, Article.yes, N_S_Horizonte)
        .AddProperties(Property.throwtargetP3)
        .AddProperties(Property.paddletargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I22_Horizon);

        I22_Bench = new IFObject(LocRef.In, L22_Boat_Sea, Handle_I22_Bench)
          .AddNamesG(Sex.female_pl, Article.yes, N_G_Baenke)
          .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Benches)
          .AddNamesS(Sex.male_pl, Article.yes, N_S_Bancos)
            .AddProperties(Property.knockable)
          .AddSynNamesG(N_G_Bank, N_G_Sitzbank, N_G_Sitzbaenke)
          .SetBackground(true)
          .AddSynNamesE(N_E_Bench)
          .AddSynNamesS(N_S_Banco)
          .AddDescription(() => Examine_I22_Bench);

        /*
        I23_Dr_Brown = new IFObject(LocRef.In, L23_Shed, Handle_I23_Dr_Brown)
        .AddNamesG(Sex.male, Article.none, N_G_Dr, N_G_Brown)
        .AddNamesE(Sex.male, Article.none, N_E_Dr, N_E_Brown)
        .AddSynNamesG(N_G_Doktor)
        .AddSynNamesE(N_E_Doctor)
        .AddDescriptionLoc(() => LocDesc_I23_Dr_Brown)
        .AddDescription(() => Examine_I23_Dr_Brown)
        .SetController(Do_I23_Dr_Brown)
        .SetDialogPartnerId((TypeID)103)
        .AddProperties(Property.talkable, Property.beatableP2);
        */

        I23_Dr_Brown = new IFObject(LocRef.In, L23_Shed, Handle_I23_Dr_Brown, HandleObj_I23_Dr_Brown)
           .AddNamesG(Sex.male, Article.yes, A_G_verwirrt, N_G_Mann)
           .AddNamesE(Sex.male, Article.yes, A_E_confused, N_E_Man)
           .AddNamesS(Sex.male, Article.yes, N_S_Hombre, A_S_distraida )
            .AddSynNamesG(N_G_Dr, N_G_Dr2, N_G_Brown)
            .AddSynNamesE(VN_E_Dr, N_E_Dr2, N_E_Brown)
            .AddSynNamesS(N_S_Dr, N_S_Brown, N_S_Dr2, A_S_confundida)
           .AddDescriptionLoc(() => LocDesc_I23_Dr_Brown_Unknown)
           .AddDescription(() => Examine_I23_Dr_Brown)
           .SetController(Do_I23_Dr_Brown)
           .SetDialogPartnerId((TypeID)103)
           .AddProperties(Property.talkable, Property.beatableP2, Property.soundemitter);


        I23_Hut = new IFObject(LocRef.In, L23_Shed)
        .AddNamesG(Sex.female, Article.yes, N_G_Huette)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hut)
        .AddNamesS(Sex.female, Article.yes, N_S_Cabana )
        .AddSynNamesS(N_S_Cobertizo, N_S_Choza)
        .SetBackground( true )
        .AddDescription(() => Examine_I23_Hut);

        I23_Wall = new IFObject(LocRef.In, L23_Shed)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
        .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
        .SetBackground( true )
        .AddDescription(() => Examine_I23_Wall)
        .AddProperties( Property.knockable, Property.throwtargetP3)
        .SetMCInvis()
        .AddContentAt(1);

        I23_Insect_Box = new IFObject(LocRef.In, L23_Shed, Handle_I23_Insect_Box)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Insektenkaesten)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Insect, N_E_Boxes)
        .AddNamesS(Sex.female, Article.yes, N_S_Caja, P_S_Para, N_S_Insectos )
        .AddSynNamesG(N_G_Insekt, N_G_Insekten, N_G_Kasten, N_G_Insektenkasten, N_G_Kaesten)
        .AddSynNamesE( N_E_Box)
        .AddSynNamesS(N_S_Insecto, N_S_Hotel, N_S_Cajas )
        .AddProperties(Property.knockable )
        .SetBackground( true )
        .AddDescription(() => Examine_I23_Insect_Box);

        I23_Bed = new IFObject(LocRef.In, L23_Shed, Handle_I23_Bed )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Bett)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bed)
        .AddNamesS(Sex.female , Article.yes, N_S_Cama)
        .AddSynNamesG(N_G_Lappen, N_G_Laken)
        .AddSynNamesE(N_E_Rags, N_E_Rag, N_E_Sheets)
        .AddSynNamesS( N_S_Sabanas )
        .SetBackground( true )
        .AddProperties(Property.knockable, Property.throwtargetP3, Property.sleepable, Property.sitable, Property.lieonableP3)
        .AddDescription(() => Examine_I23_Bed);

        I23_Door = new IFObject(LocRef.In, L23_Shed, Handle_I23_Door )
        .AddNamesG(Sex.female, Article.yes, A_G_schaebig, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_shabby, N_E_Door )
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, A_S_vieja, P_S_Y, A_S_destardelada)
        .SetBackground(true)
        .AddDescription(() => Examine_I23_Door)
        .AddProperties( Property.closeableP1, Property.closed, Property.knockable, Property.throwtargetP3, Property.gothroughableP2)
        .AddDoor(I14_Door)
        .SetBackground(true);
        I14_Door.AddDoor(I23_Door);

        I23_Boards = new IFObject(LocRef.In, L23_Shed)
        .AddNamesG(Sex.neuter_pl, Article.yes, N_G_Bretter)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Boards)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Tablas)
        .AddSynNamesG(N_G_Brett)
        .AddSynNamesE(VN_E_Board)
        .AddSynNamesS(N_S_Tabla, N_S_Tablones)
        .AddProperties(Property.knockable )
        .SetBackground(true)
        .SetMCInvis()
        .SetMCInvis()
        .AddDescription(() => Examine_I23_Boards);

        I23_Beams = new IFObject(LocRef.In, L23_Shed)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Balken)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Beams)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Vigas)
        .AddProperties(Property.knockable)
        .AddSynNamesE(N_E_Beam)
        .AddSynNamesS(N_S_Viga)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I23_Beams);

        I24_Shelf = new IFObject(LocRef.In, L24_Treehouse, Handle_I24_Shelf)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Regal)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shelf)
        .AddNamesS(Sex.male, Article.yes, N_S_Estante)
        .AddProperties(Property.knockable, Property.throwtargetP3, Property.placeontarget, Property.searchableP3)
        .AddContentOn(10)
        .SetBackground( true )
        .AddDescription(() => Examine_I24_Shelf);

        I24_Tools = new IFObject(LocRef.On, I24_Shelf, Handle_I24_Tools)
        .AddNamesG(Sex.neuter_pl, Article.yes, N_G_Werkzeuge)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Tools)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Herramientas )
        .AddSynNamesG( N_G_Werkzeug)
        .AddSynNamesE(N_E_Tool)
        .AddSynNamesS(N_S_Herramienta)
        .AddProperties(Property.takeable, Property.searchable)
        .AddDescription(() => Examine_I24_Tools);

        I24_Tree_House = new IFObject(LocRef.In, L24_Treehouse, Handle_I24_Tree_House)
        .AddNamesG(Sex.neuter, Article.yes, A_G_hoh, N_G_Baumhaus)
        .AddNamesE(Sex.neuter, Article.yes, A_E_high, N_E_Tree, N_E_House)
        .AddNamesS(Sex.female, Article.yes, N_S_Casa, P_S_De, N_S_Arbol )
        .AddProperties(Property.climbable, Property.climbdownable, Property.knockable, Property.throwtargetP3)
        .AddSynNamesG(N_G_Haus)
        .SetBackground(true)
        .AddDescription(() => Examine_I24_Tree_House);

        I24_Perch = new IFObject(LocRef.In, L24_Treehouse)
        .AddNamesG(Sex.female, Article.yes, N_G_Sitzstange)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Perch)
        .AddNamesS(Sex.female, Article.yes, N_S_Percha )
        .AddDescription(() => Examine_I24_Perch)
        .AddDescriptionLoc(() => LocDesc_I24_Perch)
        .AddSynNamesG(VN_G_Sitz, N_G_Stange)
        .AddContentOn(1);

        I24_Wall = new IFObject(LocRef.In, L24_Treehouse)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
         .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
       .AddDescription(() => Examine_I24_Wall)
         .AddProperties(Property.knockable, Property.throwtargetP3)
       .SetMCInvis()
        .SetBackground(true);

        I24_Hole = new IFObject(LocRef.In, L24_Treehouse, Handle_I24_Hole)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero)
        .AddDescription(() => Examine_I24_Hole)
            .AddProperties(Property.climbdownable, Property.gothroughable)
     .SetMCInvis()
        .SetBackground(true);

        I26_Cleaning_Cabinet = new IFObject(LocRef.In, L26_Lair, Handle_I26_Cleaning_Cabinet)
        .AddNamesG(Sex.male, Article.yes, N_G_Putzschrank)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Cleaning, N_E_Cabinet)
        .AddNamesS(Sex.male, Article.yes, N_S_Armario, P_S_De, N_S_Limpieza)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.throwtargetP3, Property.breakable)
        .AddSynNamesG(N_G_Putz, N_G_Schrank)
        .AddSynNamesE(N_E_Cupboard )
        .AddContainer(10)
        .SetBackground( true )
        .AddDescription(() => Examine_I26_Cleaning_Cabinet);

        I26_Shaft = new IFObject(LocRef.In, L26_Lair, Handle_I26_Shaft)
        .AddNamesG(Sex.male, Article.yes, N_G_Schacht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shaft)
        .AddNamesS(Sex.male, Article.yes, N_S_Conducto)
        .AddSynNamesS(N_S_Pozo)
        .AddProperties(Property.climbableP3, Property.climbupable)
        .SetBackground( true )
        .AddDescription(() => Examine_I26_Shaft);

        I26_Lair = new IFObject(LocRef.In, L26_Lair)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Lager)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Lair)
        .AddNamesS(Sex.female, Article.yes, N_S_Guarida)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I26_Lair);

        I26_Table = new IFObject(LocRef.In, L26_Lair, Handle_I26_Table)
        .AddNamesG(Sex.male, Article.yes, AP_G_rund, N_G_Eichentisch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_round, N_E_Oak, N_E_Table)
        .AddNamesS(Sex.female, Article.yes, N_S_Mesa, P_S_De, N_S_Roble )
        .AddSynNamesG(N_G_Eiche, N_G_Eichen, N_G_Tisch)
        .AddSynNamesS(A_S_redonda)
        .AddProperties(Property.knockable, Property.throwtargetP3)
        .SetBackground( true )
        .AddDescription(() => Examine_I26_Table);

        I26_Ladder = new IFObject(LocRef.In, L26_Lair, Handle_I26_Ladder)
        .AddNamesG(Sex.female, Article.yes, N_G_Leiter)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Ladder)
        .AddNamesS(Sex.female, Article.yes, N_S_Escalera)
        .AddProperties(Property.climbable, Property.knockable, Property.throwtargetP3)
        .SetBackground( true )
        .AddDescription(() => Examine_I26_Ladder);

        I26_Oak_Door = new IFObject(LocRef.In, L26_Lair, Handle_I26_Oak_Door)
        .AddNamesG(Sex.female, Article.yes, A_G_schwer, N_G_Eichentuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_heavy, N_E_Oak, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, P_S_De, N_S_Roble )
        .AddSynNamesG(N_G_Eichen, N_G_Tuer)
        .AddProperties(Property.closeableP1, Property.closed, Property.shinetarget, Property.knockable, Property.throwtargetP3, Property.gothroughableP2)
        .AddDescription(() => Examine_I26_Oak_Door)
        .AddDoor(I06_Oak_Door)
        .SetBackground( true );
        I06_Oak_Door.AddDoor(I26_Oak_Door);

        I26_Stone_Door = new IFObject(LocRef.In, L26_Lair, Handle_I26_Stone_Door)
        .AddNamesG(Sex.female, Article.yes, A_G_schwer, N_G_Steintuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_heavy, N_E_Stone, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, P_S_De, N_S_Piedra)
        .AddSynNamesG(N_G_Stein, N_G_Tuer)
        .AddProperties(Property.closeableP1, Property.closed, Property.shinetarget, Property.knockable, Property.throwtargetP3)
        .AddDescription(() => Examine_I26_Stone_Door)
        .SetBackground(true);

        I27_Door = new IFObject(LocRef.In, L27_Shaft, Handle_I27_Door)
        .AddNamesG(Sex.female, Article.yes, AP_G_rund, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_round, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, A_S_redonda )
        .AddProperties(Property.talkable, Property.closeableP1, Property.closed, Property.knockable, Property.throwtargetP3, Property.breakable, Property.soundemitter)
        .SetBackground(true)
        .SetController( Do_Door )
        .SetDialogPartnerId((TypeID)104)
        .AddDescription(() => Examine_I27_Door);
        I27_Door.IsDoorOpenerBlocked = true;

        I27_Handscanner = new IFObject(LocRef.In, L27_Shaft, Handle_I27_Handscanner)
        .AddNamesG(Sex.male, Article.yes, N_G_Handscanner)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hand, N_E_Scanner)
        .AddNamesS(Sex.male, Article.yes, N_S_Escaner, P_S_De, N_S_Mano)
        .AddSynNamesG(N_G_Hand, N_G_Scanner)
        .AddSynNamesE(N_E_Handscanner)
        .SetBackground(true)
        .AddProperties( Property.touchable, Property.pressableP3, Property.pushableP3, Property.knockable )
        .AddDescription(() => Examine_I27_Handscanner);

        I27_Ladder = new IFObject(LocRef.In, L27_Shaft, Handle_I27_Ladder)
        .AddNamesG(Sex.female, Article.yes, N_G_Leiter)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Ladder)
        .AddNamesS(Sex.female, Article.yes, N_S_Escalera)
       .AddProperties(Property.climbableP3, Property.climbupable, Property.climbdownable)
        .SetBackground( true )
        .AddDescription(() => Examine_I27_Ladder);

        I27_Shaft = new IFObject(LocRef.In, L27_Shaft, Handle_I27_Shaft)
        .AddNamesG(Sex.male, Article.yes, N_G_Schacht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shaft)
        .AddNamesS(Sex.male, Article.yes, N_S_Conducto)
        .AddSynNamesS( N_S_Pozo)
           .AddProperties(Property.climbableP3, Property.climbupable, Property.climbdownable)
     .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I27_Shaft);

        I27_Wall = new IFObject(LocRef.In, L27_Shaft)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
          .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
      .AddProperties(Property.knockable, Property.throwtargetP3)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I27_Wall);

        I27_Lair = new IFObject(LocRef.In, L27_Shaft)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Lager)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Lair)
         .AddNamesS(Sex.female, Article.yes, N_S_Guarida)
       .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I27_Lair);

        I28_Painting = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Painting)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Gemaelde)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Painting)
        .AddNamesS(Sex.male, Article.yes, N_S_Quadro)
        .AddProperties(Property.knockable )
     .AddSynNamesG(N_G_Bild )
        .AddSynNamesE(N_E_Picture)
        .SetBackground(true)
        .AddDescription(() => Examine_I28_Painting);

        I28_Radio = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Radio)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Funkgeraet)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Radio)
        .AddNamesS(Sex.female, Article.yes, N_S_Radio)
        .AddSynNamesG(N_G_Funk, N_G_Geraet, N_G_Radio)
        .SetBackground(true)
        .AddProperties( Property.repairable, Property.switchonable, Property.knockable, Property.switchoffable)
        .AddDescription(() => Examine_I28_Radio);

        I28_Sculpture = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Sculpture)
        .AddNamesG(Sex.female, Article.yes, N_G_Skulptur)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sculpture)
        .AddNamesS(Sex.female, Article.yes, N_S_Escultura)
        .AddProperties(Property.knockable, Property.throwtargetP3)
        .AddSynNamesG(N_G_Statue)
        .AddSynNamesE(N_E_Statue, N_E_Figure)
        .AddSynNamesS(N_S_Estatua, N_S_Figura)
        .SetBackground(true)
        .AddDescription(() => Examine_I28_Sculpture);

        I28_Photo = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Photo  )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Foto)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Photo)
        .AddNamesS(Sex.female, Article.yes, N_S_Foto)
        .SetBackground(true)
        .AddDescription(() => Examine_I28_Photo);

        I28_HQ = new IFObject(LocRef.In, L28_Alien_HQ)
         .AddNamesG(Sex.neuter, Article.yes, N_G_HQ)
         .AddNamesE(Sex.neuter, Article.yes, N_E_HQ)
         .AddNamesS(Sex.female, Article.yes, N_S_Sede, A_S_central)
         .AddSynNamesG(N_G_Raum, N_G_Hauptquartier, N_G_Quartier, N_G_Zentrum )
         .AddSynNamesE(N_E_Room, N_E_Headquarter, N_E_Quarter, N_E_Center)
         .SetBackground(true)
        .SetMCInvis()
         .AddDescription(() => Examine_I28_HQ);

        I28_Wall = new IFObject(LocRef.In, L28_Alien_HQ)
         .AddNamesG(Sex.female, Article.yes, N_G_Wand)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
         .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
        .SetBackground(true)
        .SetMCInvis()
         .AddDescription(() => Examine_I28_Wall);

        I28_Passage = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Passage)
         .AddNamesG(Sex.male, Article.yes, N_G_Durchgang)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Passage)
         .AddNamesS(Sex.male, Article.yes, N_S_Pasilo)
         .AddSynNamesS(N_S_Pasaje)
         .AddSynNamesG(N_G_Gang)
         .AddSynNamesE(N_E_Passageway)
         .SetBackground(true)
        .SetMCInvis()
         .AddDescription(() => Examine_I28_Passage);

        I28_Shaft = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Shaft)
         .AddNamesG(Sex.male, Article.yes, N_G_Schacht)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Shaft)
         .AddNamesS(Sex.male, Article.yes, N_S_Pozo)
        .SetBackground(true)
        .AddProperties(Property.climbdownable)
         .AddDescription(() => Examine_I28_Shaft);

        I28_Command_Chair = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Command_Chair)
        .AddNamesG(Sex.male, Article.yes, N_G_Kommandosessel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Command, N_E_Chair)
        .AddNamesS(Sex.male, Article.yes, N_S_Sillon, P_S_De, N_S_Mando )
        .AddSynNamesG(N_G_Kommando, N_G_Sessel, VN_G_Sitz, N_G_Stuhl)
        .SetBackground(true)
        .AddProperties(Property.sitinable, Property.touchable, Property.throwtargetP3)
        .AddDescription(() => Examine_I28_Command_Chair);

        I28_Console = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Console)
        .AddNamesG(Sex.female, Article.yes, N_G_Konsole)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Console)
        .AddNamesS(Sex.female, Article.yes, N_S_Consola )
        .AddSynNamesG(N_G_Hologramm, N_G_Holo, N_G_Code )
        .AddSynNamesE(N_E_Hologram, N_E_Holo, N_E_Code)
        .AddSynNamesS(N_S_Holograma, N_S_Holo, N_S_Codigo )
        .SetBackground(true)
        .AddProperties(Property.activateable, Property.usable, Property.touchable, Property.knockable)
        .AddDescription(() => Examine_I28_Console);

        I28_Drawer = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Drawer )
        .AddNamesG(Sex.female, Article.yes, N_G_Schublade)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Drawer)
        .AddNamesS(Sex.male, Article.yes, N_S_Cajon)
        .AddSynNamesG(NV_G_Lade)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable, Property.breakable)
        .AddContainer(10)
        .SetBackground(true)
        .AddDescription(() => Examine_I28_Drawer);

        I28_Charging_Cable = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Charging_Cable)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Ladekabel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Charging, N_E_Cable)
        .AddNamesS(Sex.male, Article.yes, N_S_Cable, P_S_De, VN_S_Carga )
        .AddSynNamesG(NV_G_Lade, N_G_Kabel)
        .AddSynNamesE(N_E_Power, N_E_Outlet)
        .AddDescription(() => Examine_I28_Charging_Cable)
        .AddProperties( Property.loadtool, Property.pullable, Property.connectableP3, Property.connectTargetP3, Property.tieableP3, Property.tietargetP3)
     .  AddDescriptionLoc(() => LocDesc_I28_Charging_Cable);

        I28_Door = new IFObject(LocRef.In, L28_Alien_HQ, Handle_I28_Door)
        .AddNamesG(Sex.female, Article.yes, AP_G_rund, N_G_Tuer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_round, N_E_Door)
        .AddNamesS(Sex.female, Article.yes, N_S_Puerta, A_S_redonda)
        .AddProperties(Property.talkable, Property.closeableP1, Property.closed, Property.knockable, Property.throwtargetP3)
        .AddDoor(I27_Door)
        .SetBackground(true)
        .AddDescription(() => Examine_I28_Door );
        I27_Door.AddDoor(I28_Door);
        I28_Door.IsClosed = false;

        I30_Bed = new IFObject(LocRef.In, L30_Chamber, Handle_I30_Bed )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Bett)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bed)
        .AddNamesS(Sex.female, Article.yes, N_S_Cama)
        .AddSynNamesG(N_G_Koje)
        .AddSynNamesE(N_E_Berth, N_E_Bunk, N_E_Bedding, N_E_Mattress )
        .AddProperties( Property.sleepable, Property.knockable, Property.lieonableP3)
        .SetBackground(true)
        .AddDescription(() => Examine_I30_Bett);

        I30_Cupboard = new IFObject(LocRef.In, L30_Chamber)
        .AddNamesG(Sex.male, Article.yes, N_G_Schrank)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Cupboard)
        .AddNamesS(Sex.male, Article.yes, N_S_Armario)
        .AddSynNamesE( N_E_Cabinet)
        .AddContainer(20)
        .AddProperties(Property.closeableP1, Property.closed, Property.knockable)
        .SetBackground(true)
        .AddDescription(() => Examine_I30_Cupboard);

        I30_Passage = new IFObject(LocRef.In, L30_Chamber, Handle_I28_Passage)
         .AddNamesG(Sex.male, Article.yes, N_G_Durchgang)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Passage)
         .AddNamesS(Sex.male, Article.yes, N_S_Pasilo)
         .AddSynNamesS(N_S_Pasaje)
         .AddSynNamesE(N_E_Passageway)
         .AddSynNamesG(N_G_Gang)
        .AddProperties(Property.followable)
         .SetBackground(true)
        .SetMCInvis()
         .AddDescription(() => Examine_I28_Passage);

        I30_Chamber = new IFObject(LocRef.In, L30_Chamber)
        .AddNamesG(Sex.female, Article.yes, N_G_Kammer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Chamber)
        .AddNamesS(Sex.female, Article.yes, N_S_Camara)
        .AddSynNamesG(N_G_Zimmer, N_G_Raum)
        .AddSynNamesE(N_E_Room )
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I30_Bett);

        I31_Water = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Water )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .AddSynNamesG(N_G_Unterwasser)
        .AddSynNamesE(N_E_Underwater)
        .AddProperties(Property.drinkable, Property.soaktool, Property.cleantool, Property.fillitem)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I31_Water);

        I31_UFO = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Ufo )
        .AddNamesG(Sex.female, Article.yes, N_G_Flugkapsel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Flight, N_E_Capsule )
        .AddNamesS(Sex.female, Article.yes, N_S_Capsula, P_S_De, N_S_Vuelo)
        .AddSynNamesS(N_S_OVNI)
        .AddProperties(Property.knockable, Property.pullable, Property.pushable, Property.closeableP2, Property.closed )
        .AddSynNamesG(N_G_UFO, N_G_Flug, N_G_Kapsel)
        .AddSynNamesE(N_E_UFO)
        .SetBackground(true)
        .AddDescription(() => Examine_I31_UFO);

        I31_Lock_Gate = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Lock_Gate )
        .AddNamesG(Sex.female, Article.yes, N_G_Schleusentuer)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Lock, N_E_Gate)
        .AddNamesS(Sex.female, Article.yes, N_S_Compuerta, P_S_De, Art_S_La, N_S_Esclusa)
        .AddSynNamesS(N_S_Puerta, N_S_Aire)
        .AddSynNamesG(N_G_Schleuse, N_G_Tuer, N_G_Tor)
        .AddSynNamesE(N_E_Door, N_E_Airlock)
        .AddProperties( Property.closeableP3, Property.closed )
        .SetBackground(true)
        .AddDescription(() => Examine_I31_Lock_Gate);

        I31_Button = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Button )
        .AddNamesG(Sex.male, Article.yes, N_G_Knopf)
        .AddNamesE(Sex.male, Article.yes, N_E_Button)
        .AddNamesS(Sex.male, Article.yes, N_S_Boton)
        .AddSynNamesG(N_G_Button)
        .AddProperties(Property.pushableP3, Property.pressable)
        .SetBackground(true)
        .AddDescription(() => Examine_I31_Button);

        I31_Sand = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Sand)
        .AddNamesG(Sex.male, Article.yes, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .AddProperties(Property.digable, Property.searchable)
        .SetBackground(true)
        .SetController(Do_I31_Sand)
        .AddDescription(() => Examine_I31_Sand);

        I31_Tow_Hook = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Tow_Hook)
        .AddNamesG(Sex.female, Article.yes, N_G_Abschleppoese)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tow, N_E_Eye)
        .AddNamesS(Sex.female, Article.yes, N_S_Argolla, P_S_De, N_S_Remolque)
        .AddSynNamesG( N_G_Oese )
        .AddSynNamesE(N_E_Hook )
        .AddSynNamesS(N_S_Gancho, N_S_Anillo)
        .AddProperties(Property.pullable, Property.attachtarget, Property.attachable, Property.tietarget)
        .SetBackground(true)
        .AddDescription(() => Examine_I31_Tow_Hook);

        I31_Connected_Winch_Line = new IFObject(LocRef.In, I00_Zerotank, Handle_I31_Connected_Winch_Line)
        .AddNamesG(Sex.female, Article.yes, A_G_verbunden, N_G_Windenleine)
        .AddNamesE(Sex.neuter, Article.yes, A_E_connected, N_E_Winch, N_E_Line)
        .AddNamesS(Sex.male, Article.yes, N_S_Cable, P_S_De, Art_S_El, N_S_Cabrestante, A_S_conectada)
        .AddSynNamesS( N_S_Cabestrante, N_S_Linea )
        .AddDescriptionLoc(() => LocDesc_I31_Connected_Winch_Line)
        .AddDescription(() => Examine_I31_Connected_Winch_Line);

        I31_Sea = new IFObject(LocRef.In, L31_Under_Water )
         .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
         .SetBackground(true)
         .AddSynNamesG(N_G_See)
        .SetMCInvis()
        .AddProperties(Property.cleantool, Property.fillitem, Property.drinkfromable)
         .AddDescription(() => Examine_I31_Sea);

        I31_Ground = new IFObject(LocRef.In, L31_Under_Water, Handle_I31_Ground )
         .AddNamesG(Sex.male, Article.yes, N_G_Meeresgrund)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Sea, N_E_Seabed)
         .AddNamesS(Sex.male, Article.yes, N_S_Fondo, A_S_marina)
        .AddProperties(Property.digable, Property.searchable)
         .SetBackground(true)
         .AddSynNamesG(N_G_Grund)
         .AddSynNamesE(N_E_Ocean, N_E_Floor, N_E_Bed )
        .SetMCInvis()
         .AddDescription(() => Examine_I31_Ground);

        I31_Surface = new IFObject(LocRef.In, L31_Under_Water)
         .AddNamesG(Sex.female, Article.yes, N_G_Wasseroberflaeche)
         .AddNamesE(Sex.neuter, Article.yes, N_E_Water, VN_E_Surface)
         .AddNamesS(Sex.female, Article.yes, N_S_Superficie, P_S_De, Art_S_El, N_S_Agua)
         .SetBackground(true)
         .AddSynNamesG(N_G_Oberflaeche)
         .AddDescription(() => Examine_I31_Surface);


        // Ground
        // Surface


        I32_Crevice = new IFObject(LocRef.In, L32_Crevice, Handle_I32_Crevice)
        .AddNamesG(Sex.female, Article.yes, N_G_Felsspalte)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rock, N_E_Crevice)
        .AddNamesS(Sex.female, Article.yes, N_S_Grieta )
        .AddProperties(Property.climbinable, Property.climbdownable)
        .AddSynNamesG(N_G_Spalte, N_G_Spalt, N_G_Felsspalt)
        .AddSynNamesE(N_E_Crack)
        .AddDescription(() => Examine_I32_Crevice)
        .SetBackground(true);

        I32_Rocks = new IFObject(LocRef.In, L32_Crevice, Handle_I32_Rocks)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Felsen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Rocks)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Rocas)
          .AddProperties(Property.climbupable)
      .AddSynNamesG(N_G_Fels)
        .AddSynNamesE(N_E_Rock)
        .AddSynNamesS(N_S_Roca)
        .AddDescription(() => Examine_I32_Rocks)
        .SetBackground(true);

        I32_Hill = new IFObject(LocRef.In, L32_Crevice, Handle_I32_Hill )
        .AddNamesG(Sex.male, Article.yes, N_G_Huegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
          .AddProperties(Property.climbupable, Property.climbable)
        .AddSynNamesG(N_G_Berg, N_G_Berge)
        .AddSynNamesE(N_E_Mountain)
        .AddDescription(() => Examine_I32_Hill)
        .SetMCInvis()
        .SetBackground(true);

        I32_Slope = new IFObject(LocRef.In, L32_Crevice, Handle_I32_Slope)
        .AddNamesG(Sex.male, Article.yes, N_G_Abhang)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Slope)
        .AddNamesS(Sex.female, Article.yes, N_S_Pendiente)
          .AddProperties(Property.climbupable, Property.climbable)
        .AddSynNamesG(N_G_Hang)
        .AddDescription(() => Examine_I32_Slope)
        .SetBackground(true);

        I33_Rock = new IFObject(LocRef.In, L33_Valley_River, Handle_I33_Rock)
        .AddNamesG(Sex.male, Article.yes, N_G_Fels)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rock)
        .AddNamesS(Sex.female, Article.yes, N_S_Roca)
          .AddProperties(Property.climbupable, Property.climbableP3)
        .AddDescription(() => Examine_I33_Rock)
        .AddContentBehind(1)
        .SetBackground(true);
        I33_Rock.IsInvisibleBehind = true;

        I33_Valley_Basin = new IFObject(LocRef.In, L33_Valley_River)
        .AddNamesG(Sex.male, Article.yes, N_G_Talkessel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Valley, N_E_Basin)
        .AddNamesS(Sex.female, Article.yes, N_S_Cuenca, P_S_De, Art_S_El, N_S_Valle)
        .AddSynNamesG( N_G_Tal, N_G_Kessel, N_G_Vulkan, N_G_Krater, N_G_Vulkankrater )
        .AddSynNamesE(N_E_Vulcan, N_E_Vulcanic, N_E_Crater )
        .AddSynNamesS(N_S_Crater, A_S_volcanica )
        .AddDescription(() => Examine_I33_Valley_Basin)
        .SetMCInvis()
        .SetBackground(true);

        I33_Water = new IFObject(LocRef.In, L33_Valley_River, Handle_I33_Water )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Wasser)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Water)
        .AddNamesS(Sex.female_male, Article.onlydef, N_S_Agua)
        .SetBackground(true)
        .AddDescription(() => Examine_I33_Water)
        .AddProperties(Property.drinkable, Property.soaktoolP3);

        I33_Wall = new IFObject(LocRef.In, L33_Valley_River, Handle_I33_Wall)
        .AddNamesG(Sex.female, Article.yes, N_G_Wand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Wall)
        .AddNamesS(Sex.female, Article.yes, N_S_Pared)
         .AddSynNamesG(N_G_Waende)
        .AddSynNamesE(N_E_Walls)
        .AddSynNamesS(N_S_Paredes)
       .AddProperties(Property.knockable, Property.throwtarget)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I33_Wall);

        I33_Riverbank = new IFObject(LocRef.In, L33_Valley_River, Handle_I33_Riverbank)
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Flussufer)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_River, N_E_Bank)
        .AddNamesS(Sex.female, Article.yes, N_S_Orilla, P_S_De, Art_S_El, N_S_Rio)
        .AddProperties(Property.digable, Property.searchable)
        .AddSynNamesG(N_G_Ufer)
        .SetBackground(true)
        .AddDescription(() => Examine_I33_Riverbank);

        I33_Valley = new IFObject(LocRef.In, L33_Valley_River)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Tal)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Valley)
        .AddNamesS(Sex.male, Article.yes, N_S_Valle)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I33_Valley);

        I33_River = new IFObject(LocRef.In, L33_Valley_River, Handle_I33_River)
        .AddNamesG(Sex.male, Article.yes, N_G_Fluss)
        .AddNamesE(Sex.neuter, Article.yes, N_E_River)
        .AddNamesS(Sex.male, Article.yes, N_S_Rio)
        .AddSynNamesG(N_G_Wasser)
        .AddSynNamesE(N_E_Water)
        .AddSynNamesS(N_S_Agua)
        .AddDescription(() => Examine_I33_River)
        .AddProperties(Property.cleantool, Property.fillitem, Property.drinkfromable)
        .SetBackground(true)
        .AddContainer(1);
        I33_River.IsInvisibleIn = true;

        I34_Stoneplate = new IFObject(LocRef.In, L34_Valley_Stoneplate, Handle_I34_Stoneplate )
        .AddNamesG(Sex.female, Article.yes, N_G_Steinplatte)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Stone, N_E_Plate)
        .AddNamesS(Sex.female, Article.yes, N_S_Losa, P_S_De, N_S_Piedra )
        .AddSynNamesG(N_G_Stein, N_G_Platte, N_G_Fels)
        .AddSynNamesE(N_E_Rock, N_E_Slab)
        .AddSynNamesS(N_S_Roca)
        .AddDescription(() => Examine_I34_Stoneplate)
        .SetBackground(true)
        .AddProperties(Property.pushable, Property.pullable);

        I34_Treasure = new IFObject(LocRef.Under, I34_Stoneplate, Handle_I34_Treasure)
        .AddNamesG(Sex.male, Article.yes, N_G_Schatz)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Treasure)
        .AddNamesS(Sex.male, Article.yes, N_S_Tesoro)
        .AddSynNamesG(N_G_Juwelen)
        .AddSynNamesE(N_E_Jewels, N_E_Jewelry )
        .AddSynNamesS(N_S_Joyas, N_S_Joyeria )
        .AddDescription(() => Examine_I34_Treasure)
        .AddProperties( Property.fillitem, Property.takeable)
        .AddDescriptionLoc(() => LocDesc_I34_Treasure);
        I34_Treasure.Probability = 10.0f;

        I34_Skeletons = new IFObject(LocRef.In, L34_Valley_Stoneplate, Handle_I34_Skeletons)
        .AddNamesG(Sex.neuter_pl, Article.yes, N_G_Skelette)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Skeletons)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Esqueletos)
        .AddSynNamesG( N_G_Skeletten, N_G_Skelett)
        .AddSynNamesE( N_E_Skeleton)
        .SetBackground(true)
        .AddDescription(() => Examine_I34_Skeletons)
        .AddProperties(Property.danceable, Property.talkable)
        .SetDialogPartnerId((TypeID)105)
        .SetController(DoSkeletons);

        I34_Small_Skeleton = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.neuter, Article.yes, A_G_klein, N_G_Skelett)
        .AddNamesE(Sex.neuter, Article.yes, A_E_small, N_E_Skeleton)
        .AddNamesS(Sex.male, Article.yes, N_S_Esqueleto, A_S_pequena )
        .AddDescription(() => Examine_I34_Small_Skeleton)
        .SetDialogPartnerId((TypeID)106)
        .SetBackground(true);

        I34_Medium_Skeleton = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.neuter, Article.yes, A_G_mittel, N_G_Skelett)
        .AddNamesE(Sex.neuter, Article.yes, A_E_medium, N_E_Skeleton)
        .AddNamesS(Sex.male, Article.yes, N_S_Esqueleto, A_S_mediana )
        .AddDescription(() => Examine_I34_Medium_Skeleton)
        .SetDialogPartnerId((TypeID)107)
        .SetBackground(true);

        I34_Large_Skeleton = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.neuter, Article.yes, A_G_gross, N_G_Skelett)
        .AddNamesE(Sex.neuter, Article.yes, A_E_large, N_E_Skeleton)
        .AddNamesS(Sex.male, Article.yes, N_S_Esqueleto, A_S_grande)
        .AddDescription(() => Examine_I34_Large_Skeleton)
        .SetDialogPartnerId((TypeID)108)
        .SetBackground(true);

        I34_Valley_Basin = new IFObject(LocRef.In, L34_Valley_Stoneplate)
        .AddNamesG(Sex.male, Article.yes, N_G_Talkessel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Valley, N_E_Basin)
        .AddNamesS(Sex.female, Article.yes, N_S_Cuenca, P_S_De, Art_S_El, N_S_Valle)
        .AddSynNamesS(N_S_Crater, A_S_volcanica)
        .AddSynNamesG(N_G_Tal, N_G_Kessel, N_G_Vulkan, N_G_Krater, N_G_Vulkankrater)
        .AddSynNamesE(N_E_Vulcan, N_E_Vulcanic, N_E_Crater)
        .AddDescription(() => Examine_I34_Valley_Basin)
        .SetBackground(true);

        I34_Hole = new IFObject(LocRef.In, L34_Valley_Stoneplate )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero)
        .AddDescription(() => Examine_I34_Hole)
        .SetBackground(true);

        I34_River = new IFObject(LocRef.In, L34_Valley_Stoneplate, Handle_I34_River)
        .AddNamesG(Sex.male, Article.yes, N_G_Fluss)
        .AddNamesE(Sex.neuter, Article.yes, N_E_River)
        .AddNamesS(Sex.male, Article.yes, N_S_Rio)
        .AddProperties( Property.drinkfromable )
        .AddSynNamesG(N_G_Wasser)
        .AddSynNamesE(N_E_Water)
        .AddDescription(() => Examine_I34_River)
        .SetBackground(true);

        I34_Table_Mountain = new IFObject(LocRef.In, L34_Valley_Stoneplate, Handle_I34_Table_Mountain)
        .AddNamesG(Sex.male, Article.yes, N_G_Tafelberg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Table, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana, P_S_De, N_S_Cima, A_S_plana )
        .AddSynNamesG(N_G_Tafel, N_G_Berg)
        .AddProperties( Property.climbdownable)
        .AddSynNamesE(N_E_Hill)
        .AddDescription(() => Examine_I34_Table_Mountain)
        .SetBackground(true);

        I34_Stepped_Path = new IFObject(LocRef.In, L34_Valley_Stoneplate, Handle_I34_Stepped_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Stufenpfad)
        .AddNamesE(Sex.neuter, Article.yes, A_E_stepped, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Camino, A_S_escalonada)
        .AddSynNamesG(N_G_Stufe, N_G_Stufen, N_G_Pfad)
        .AddDescription(() => Examine_I34_Stepped_Path)
        .AddProperties(Property.followable)
        .SetBackground(true);

        I35_Valley_Basin = new IFObject(LocRef.In, L35_Valley_Geyser)
        .AddNamesG(Sex.male, Article.yes, N_G_Talkessel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Valley, N_E_Basin)
           .AddNamesS(Sex.female, Article.yes, N_S_Cuenca, P_S_De, Art_S_El, N_S_Valle)
        .AddSynNamesS(N_S_Crater, A_S_volcanica)
     .AddSynNamesG(N_G_Tal, N_G_Kessel, N_G_Vulkan, N_G_Krater, N_G_Vulkankrater)
        .AddSynNamesE(N_E_Vulcan, N_E_Vulcanic, N_E_Crater)
        .AddDescription(() => Examine_I35_Valley_Basin)
        .SetBackground(true);

        I35_Gravel= new IFObject(LocRef.In, L35_Valley_Geyser, Handle_I35_Gravel )
         .AddNamesG(Sex.male, Article.yes, N_G_Schotter)
         .AddNamesE(Sex.male, Article.yes, N_E_Gravel)
        .AddNamesS(Sex.female, Article.yes, N_S_Grava)
         .AddDescription(() => Examine_I35_Gravel)
        .AddProperties(Property.digable, Property.searchable)
        .SetMCInvis()
         .SetBackground(true);

        I35_Hole = new IFObject(LocRef.In, L35_Valley_Geyser, Handle_I35_Hole )
        .AddNamesG(Sex.neuter, Article.yes, N_G_Loch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hole)
        .AddNamesS(Sex.male, Article.yes, N_S_Agujero)
        .AddDescription(() => Examine_I35_Hole)
        .AddProperties(Property.digable, Property.searchable, Property.climbinable)
        .SetBackground(true);

        I35_Geyser = new IFObject(LocRef.In, L35_Valley_Geyser, Handle_I35_Geyser )
        .AddNamesG(Sex.male, Article.yes, N_G_Geysir)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Geyser)
        .AddNamesS(Sex.male, Article.yes, N_S_Geiser)
        .AddDescription(() => Examine_I35_Geyser)
        .AddProperties(Property.touchable)
        .SetController( DoGeyser)
        .SetBackground(true);

        I36_Line_Winch = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Line_Winch)
        .AddNamesG(Sex.female, Article.yes, A_G_stabil, N_G_Leinenwinde)
        .AddNamesE(Sex.neuter, Article.yes, A_E_stable, N_E_Line, N_E_Winch)
        .AddNamesS(Sex.male, Article.yes, A_S_estable, N_S_Cabrestante, P_S_De, N_S_Cuerda )
        .AddSynNamesS(N_S_Cabestrante)
        .SetBackground(true)
        .AddDescription(() => Examine_I36_Line_Winch)
        .AddProperties(Property.pullable, Property.breakable )
        .AddSynNamesG(N_G_Leine, N_G_Winde);

        I36_Sand = new IFObject(LocRef.In, L36_Small_Hill)
        .AddNamesG(Sex.male, Article.onlydef, A_G_fein, N_G_Sand)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_fine, N_E_Sand)
        .AddNamesS(Sex.female, Article.onlydef, N_S_Arena, A_S_fina)
        .SetBackground(true)
        .AddDescription(() => Examine_I36_Sand)
        .AddProperties(Property.digable, Property.shinetarget, Property.searchableP3)
        .AddDescription(() => Examine_I01_Sand)
        .SetMCInvis()
        .SetBackground(true)
        .SetMCInvis();

        I36_Crank = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Crank)
        .AddNamesG(Sex.female, Article.yes, N_G_Kurbel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Crank)
        .AddNamesS(Sex.female, Article.yes, N_S_Manivela)
        .SetBackground(true)
        .AddDescription(() => Examine_I36_Crank)
        .AddProperties(Property.turnable, Property.pullableP3, Property.pushableP2);

        I36_Winch_Line_End = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Winch_Line_End)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Windenleinenende)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Winch, N_E_Line, N_E_End)
        .AddNamesS(Sex.male, Article.yes, N_S_Extremo, P_S_De, Art_S_La, N_S_Cuerda, P_S_De, Art_S_El, N_S_Cabrestante)
        .AddSynNamesG(N_G_Leine, N_G_Ende, N_G_Leinenende, N_G_Windenleine, N_G_Windenende)
        .AddSynNamesE(N_E_Rope)
        .AddSynNamesS(N_S_Cable, N_S_Cabo, N_S_Cabestrante)
        .AddDescription(() => Examine_I36_Winch_Line_End)
        .AddDescriptionLoc(() => LocDesc_I36_Winch_Line_End)
        .AddProperties(Property.takeable, Property.pullable, Property.tietarget, Property.tietarget);

        I36_Hill = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Hill )
        .AddNamesG(Sex.female, Article.yes, N_G_Anhoehe)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hill)
        .AddNamesS(Sex.female, Article.yes, N_S_Colina)
        .AddSynNamesS(N_S_Colinas, N_S_Cerro, N_S_Loma, N_S_Altura, N_S_Terreno)
        .AddSynNames( N_G_Hoehe)
        .SetBackground(true)
        .SetMCInvis()
        .AddProperties(Property.throwtargetP3, Property.climbableP3, Property.climbupable, Property.climbdownable)
        .AddDescription(() => Examine_I36_Hill)
        .AddSynNamesG(N_G_Huegel);

        I36_Shipwreck = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Shipwreck)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Schiffswrack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Shipwreck)
        .AddNamesS(Sex.male, Article.yes, N_S_Pecio)
        .AddSynNamesG(N_G_Schiff, N_G_Brigg, N_G_Wrack)
        .AddSynNamesE(N_E_Wreck, N_E_Brig, N_E_Wreck, N_E_Sailing, N_E_Ship)
        .AddSynNamesS(N_S_Pecio, N_S_Bergantin, N_S_Velero, N_S_Barco, N_S_Barco, N_S_Buque, N_S_Naufragio)
        .AddProperties(Property.throwtarget)
        .SetBackground(true)
        .AddDescription(() => Examine_I36_Shipwreck);

        I36_Path = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Path)
        .AddNamesG(Sex.male, Article.onlydef, A_G_schmal, N_G_Pfad)
        .AddNamesE(Sex.neuter, Article.onlydef, A_E_narrow, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Sendero, A_S_estrecha )
        .SetBackground(true)
        .AddDescription(() => Examine_I36_Path)
        .SetMCInvis()
        .AddProperties(Property.followable);

        I36_Beach = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Beach)
        .AddNamesG(Sex.male, Article.onlydef, N_G_Strand)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_Beach)
        .AddNamesS(Sex.female, Article.yes, N_S_Playa, P_S_De, N_S_Arena)
        .AddSynNamesG(N_G_Sandstrand)
        .SetBackground(true)
        .SetMCInvis()
         .AddProperties(Property.gotoable)
       .AddDescription(() => Examine_I36_Beach);

        I36_Sea = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Sea)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Meer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sea)
        .AddNamesS(Sex.male, Article.yes, N_S_Mar)
        .AddSynNamesG(N_G_See)
        .AddDescription(() => Examine_I36_Sea)
        .AddProperties(Property.cleantoolP3, Property.fillitemP3, Property.drinkfromableP3, Property.swimable)
        .SetMCInvis()
        .SetBackground(true);

        I36_Railing = new IFObject(LocRef.In, L36_Small_Hill, Handle_I36_Railing)
        .AddNamesG(Sex.female, Article.yes, N_G_Reling)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Railing)
        .AddNamesS(Sex.female, Article.yes, N_S_Barandilla)
        .AddDescription(() => Examine_I36_Railing)
        .AddProperties(Property.climbuptoable)
        .SetMCInvis()
        .SetBackground(true);


        I37_End = new IFObject(LocRef.In, L37_Game_Over )
        .AddNamesG(Sex.neuter, Article.onlydef, N_G_Ende)
        .AddNamesE(Sex.neuter, Article.onlydef, N_E_End)
        .AddNamesS(Sex.male, Article.yes, N_S_Final)
        .SetBackground(true)
        .SetMCInvis()
        .AddDescription(() => Examine_I37_End);

        I38_Valley_Basin = new IFObject(LocRef.In, L38_Valley_Center)
        .AddNamesG(Sex.male, Article.yes, N_G_Talkessel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Valley, N_E_Basin)
        .AddNamesS(Sex.female, Article.yes, N_S_Cuenca, P_S_De, N_S_Valle)
        .AddSynNamesS(N_S_Crater, A_S_volcanica)
        .AddSynNamesG(N_G_Tal, N_G_Kessel, N_G_Vulkan, N_G_Krater, N_G_Vulkankrater)
        .AddSynNamesE(N_E_Vulcan, N_E_Vulcanic, N_E_Crater)
        .AddDescription(() => Examine_I38_Valley_Basin)
        .SetBackground(true);

        I38_Table_Mountain = new IFObject(LocRef.In, L38_Valley_Center, Handle_I38_Table_Mountain)
        .AddNamesG(Sex.male, Article.yes, N_G_Tafelberg)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Table, N_E_Mountain)
        .AddNamesS(Sex.female, Article.yes, N_S_Montana, P_S_De, N_S_Cima, A_S_plana)
        .AddSynNamesG(N_G_Tafel, N_G_Berg)
        .AddSynNamesE(N_E_Hill)
        .AddProperties(Property.climbupable, Property.climbableP3)
        .AddDescription(() => Examine_I38_Table_Mountain)
        .SetBackground(true);

        I38_Stepped_Path = new IFObject(LocRef.In, L38_Valley_Center, Handle_I38_Stepped_Path)
        .AddNamesG(Sex.male, Article.yes, N_G_Stufenpfad)
        .AddNamesE(Sex.neuter, Article.yes, A_E_stepped, N_E_Path)
        .AddNamesS(Sex.male, Article.yes, N_S_Camino, A_S_escalonada)
        .AddSynNamesG(N_G_Stufe, N_G_Stufen, N_G_Pfad)
        .AddDescription(() => Examine_I38_Stepped_Path)
        .AddProperties(Property.followable)
        .SetBackground(true);

        I38_Underbrush = new IFObject(LocRef.In, L38_Valley_Center)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Gestruepp)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Underbrush)
        .AddNamesS(Sex.male, Article.yes, N_S_Maleza)
        .AddSynNamesE(P_E_Under, VN_E_Brush, N_E_Undergrowth)
        .AddDescription(() => Examine_I38_Underbrush )
        .SetBackground(true);

        I00_Dead_Fish = new IFObject(LocRef.Under, I03_Seaweed, Handle_I00_Dead_Fish)
        .AddNamesG(Sex.male, Article.yes, A_G_tot, N_G_Fisch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_dead, N_E_Fish)
        .AddNamesS(Sex.male, Article.yes, N_S_Pez, A_S_muerta )
        .AddSynNamesG(N_G_Kadaver)
        .AddSynNamesE(N_E_Cadaver)
        .AddSynNamesS(N_S_Cadaver)
        .AddProperties(Property.takeable, Property.eatable, Property.touchableP2, Property.strokeableP3, Property.kissableP3, Property.fillitem, Property.placeable, Property.pushunderableP3, Property.giveableP2)
        .AddDescription(() => Examine_I00_Dead_Fish);

        I00_Rope_End = new IFObject(LocRef.In, L07_Beach_Ship, Handle_I00_Rope_End)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Tauende)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rope, N_E_End)
        .AddNamesS(Sex.male, Article.yes, N_S_Extremo, P_S_De, Art_S_La, N_S_Cuerda)
        .AddSynNamesG(N_G_Seil, N_G_Ende, N_G_Tau, N_G_Zipfel, N_G_Seilende, N_G_Zipfel )
        .AddSynNamesE(N_E_Piece)
        .AddSynNamesS(N_S_Trozo, N_S_Trozos, N_S_Cabo)
        .AddProperties(Property.takeable, Property.pullable, Property.climbable, Property.shoottarget, Property.tieable, Property.connectableP3)
        .AddDescription(() => Examine_I00_Rope_End)
        .AddDescriptionLoc(() => LocDesc_I00_Rope_End);
        I00_Rope_End.Probability = 2.0d;

        I36_Connected_Winch_Line = new IFObject(LocRef.In, I00_Zerotank, Handle_I36_Connected_Winch_Line)
        .AddNamesG(Sex.female, Article.yes, A_G_verbunden, N_G_Windenleine)
        .AddNamesE(Sex.neuter, Article.yes, A_E_connected, N_E_Winch, N_E_Line)
        .AddNamesS(Sex.male, Article.yes, N_S_Cable, P_S_De, Art_S_El, N_S_Cabrestante, A_S_conectada)
        .AddSynNamesG(N_G_Leine, N_G_Winde)
        .AddSynNamesS(N_S_Cabestrante, N_S_Linea)
        .AddDescriptionLoc(() => LocDesc_I36_Connected_Winch_Line)
        .AddDescription(() => Examine_I36_Connected_Winch_Line);

        // Actions add
        I00_Bamboo_Stick = new IFObject(LocRef.In, L02_Dunes, Handle_I00_Bamboo_Stick)
        .AddNamesG(Sex.male, Article.yes, N_G_Bambusstab)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bamboo, N_E_Stick)
        .AddNamesS(Sex.male, Article.yes, N_S_Palo, P_S_De, N_S_Bambu)
        .AddSynNamesG(N_G_Stab, N_G_Stock, N_G_Bambus, N_G_Bambusstock)
        .AddSynNamesE( VN_E_Pole, N_E_Staff)
        .AddSynNamesS( N_S_Vara )
        .AddProperties(Property.takeable, Property.pulloutable, Property.pulltool, Property.movetool, Property.pushtool, Property.beatTool, Property.breakableP2, Property.lightable, Property.biteableP3, Property.jumpwithableP3, Property.giveableP2, Property.weapon)
        .AddDescriptionLoc(() => Desc_Loc_Bamboo_Stick)
        .AddDescription(() => Examine_I00_Bamboo_Stick);

        I00_Zombie_Arm = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Zombie_Arm)
        .AddNamesG(Sex.male, Article.yes, N_G_Zombiearm)
        .AddSynNamesG(N_G_Arm)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Zombie, N_E_Arm)
        // .AddSynNamesG(N_G_Stab, N_G_Stock)
        .AddNamesS(Sex.male, Article.yes, N_S_Brazo, P_S_De, Art_S_El, N_S_Zombi )
        .AddProperties(Property.takeable, Property.eatableP2, Property.throwableP3, Property.touchtool, Property.touchable, Property.giveableP2)
        .AddContentAt(5)
        .AddDescriptionLoc(() => Desc_Loc_Zombie_Arm)
        .AddDescription(() => Examine_I00_Zombie_Arm);

        I00_Leaf_Blower = new IFObject(LocRef.In, I30_Cupboard, Handle_I00_Leaf_Blower)
        .AddNamesG(Sex.male, Article.yes, N_G_Laubblaeser)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Leaf, N_E_Blower)
        .AddNamesS(Sex.male, Article.yes, N_S_Soplador, P_S_De, N_S_Hojas )
        .AddSynNamesG(N_G_Blaeser)
        .AddProperties(Property.takeable, Property.activateable, Property.usetarget, Property.giveableP2, Property.loadable, Property.switchonable, Property.switchoffable )
        .AddDescription(() => Examine_I00_Leaf_Blower);

        I00_Suitcase = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Suitcase)
        .AddNamesG(Sex.male, Article.yes, N_G_Koffer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Suitcase)
        .AddNamesS(Sex.female, Article.yes, N_S_Maleta)
        .AddSynNamesG( N_G_Plastikkoffer )
        .AddProperties(Property.takeable, Property.closeableP1, Property.closed, Property.cleanable, Property.breakable)
        .AddContainer( 20)
        .AddDescriptionLoc(() => LocDesc_I00_Suitcase)
        .AddDescription(() => Examine_I00_Suitcase);

        I00_Extended_Winch_Line_End = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Extended_Winch_Line_End)
        .AddNamesG(Sex.neuter, Article.yes, A_G_verlaengert, N_G_Windenleinenende)
        .AddNamesE(Sex.neuter, Article.yes, A_E_extended, N_E_Winch, N_E_Line, N_E_End)
        .AddNamesS(Sex.male, Article.yes, N_S_Extremo, A_S_extendida, P_S_De, Art_S_La, N_S_Cuerda, P_S_Del, N_S_Cabrestante )
        .AddSynNamesG(N_G_Winde, N_G_Leine, N_G_Ende, N_G_Leinenende, N_G_Windenleine, N_G_Seil, N_G_Windenende)
        .AddSynNamesE(N_E_Rope)
        .AddSynNamesS(N_S_Cable, N_S_Cabo, N_S_Cabestrante)
        .AddDescription(() => Examine_I00_Extended_Winch_Line_End)
        .AddProperties(Property.takeable, Property.pullable, Property.tietarget, Property.tietarget, Property.tieable, Property.connectableP3);

        I00_Treasure_Map = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Treasure_Map )
        .AddNamesG(Sex.female, Article.yes, N_G_Schatzkarte)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Treasure, VN_E_Map)
        .AddNamesS(Sex.male, Article.yes, VN_S_Mapa, P_S_De, N_S_Tesoro )
        .AddProperties(Property.takeable, Property.readable, Property.soakable, Property.giveable, Property.lightable)
        .AddSynNamesG(VN_G_Karte, N_G_Schatz)
        .AddDescription(() => Examine_I00_Treasure_Map);

        I00_Drift_Bottle = new IFObject(LocRef.In, I09_Tub, Handle_I00_Drift_Bottle)
        .AddNamesG(Sex.female, Article.yes, N_G_Flaschenpost)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Drift, N_E_Bottle)
        .AddNamesS(Sex.female, Article.yes, N_S_Botella, P_S_Con, Art_S_Un, N_S_Mensaje)
        .AddSynNamesG(N_G_Flasche, N_G_Post)
        .AddSynNamesS(N_S_Deriva, P_S_En )
        .AddDescription(() => Examine_I00_Drift_Bottle)
        .AddProperties(Property.takeable, Property.readable, Property.closeableP1, Property.closed, Property.breakable, Property.throwableP3, Property.giveableP2, Property.drinkfromableP2);

        I00_Algae = new IFObject(LocRef.In, I33_River, Handle_I00_Algae)
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Algen)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Algae)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Algas)
        .AddSynNamesG( N_G_Matsch, N_G_Schlick)
        .AddSynNamesE(N_E_Mud)
        .AddSynNamesS(N_S_Barro)
        .AddProperties(Property.takeable, Property.greaseable, Property.eatable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Algae)
        .AddDescriptionLoc(() => LocDesc_I00_Algae);

        I00_Line = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Line)
        .AddNamesG(Sex.female, Article.yes, A_G_lang, N_G_Leine)
        .AddNamesE(Sex.neuter, Article.yes, A_E_long, N_E_Line)
        .AddNamesS(Sex.female, Article.yes, N_S_Linea, A_S_larga )
        .AddSynNamesG(N_G_Windenleine)
        .AddSynNamesE(N_E_Winch)
        .AddDescription(() => Examine_I00_Line)
        .AddProperties(Property.pullable, Property.tieable, Property.tietarget);

        I00_Flashlight = new IFObject(LocRef.Under, I07_Seat, Handle_I00_Flashlight, HandleObj_I00_Flashlight)
        .AddNamesG(Sex.female, Article.yes, N_G_Taschenlampe)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Flashlight)
        .AddNamesS(Sex.female, Article.yes, N_S_Linterna)
        .AddSynNamesG(N_G_Taschen, N_G_Lampe)
        .AddSynNamesE(N_E_Flash, NV_E_Light, N_E_Lamp)
        .AddDescription(() => Examine_I00_Flashlight)
        .AddProperties(Property.shineable, Property.takeable, Property.throwable, Property.giveable);

        I00_Extended_Winch_Line = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Extended_Winch_Line)
        .AddNamesG(Sex.female, Article.yes, A_G_verlaengert, N_G_Leine)
        .AddNamesE(Sex.neuter, Article.yes, A_E_extended, N_E_Line)
        .AddNamesS(Sex.female, Article.yes, N_S_Linea, A_S_extendida, P_S_De, Art_S_El, N_S_Cabrestante)
        .AddSynNamesG( N_G_Windenleine)
        .AddSynNamesS(N_S_Cabestrante)
        .AddDescription(() => Examine_I00_Extended_Winch_Line)
        .AddProperties(Property.pullable);

        I00_Rag = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Rag, Handle_I00_Rag)
        .AddNamesG(Sex.male, Article.yes, N_G_Lappen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Rag)
        .AddNamesS(Sex.male, Article.yes, N_S_Trapo)
        .AddSynNamesG(N_G_Lumpen)
        .AddProperties(Property.takeable, Property.plugitem, Property.soakable, Property.giveableP2, Property.stuffable)
        .AddDescription(() => Examine_I00_Rag)
        .AddDescriptionLoc(() => LocDesc_I00_Rag);

        I00_Neopren_Suit = new IFObject(LocRef.Behind, I33_Rock, Handle_I00_Neopren_Suit)
        .AddNamesG(Sex.male, Article.yes, N_G_Neoprenanzug)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Neopren, N_E_Suit)
        .AddNamesS(Sex.male, Article.yes, N_S_Traje, P_S_De, N_S_Neopreno )
        .AddSynNamesG(N_G_Neopren, N_G_Anzug)
        .AddProperties(Property.takeable, Property.dressableP1, Property.greasetarget, Property.giveableP2)
        .AddDescriptionLoc(() => LocDesc_I00_Neopren_Suit)
        .AddDescription(() => Examine_I00_Neopren_Suit );

        I00_Neopren_Suit_Protected = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Neopren_Suit_Protected )
        .AddNamesG(Sex.male, Article.yes, A_G_eingeschmiert, N_G_Neoprenanzug)
        .AddNamesE(Sex.neuter, Article.yes, A_E_greased, N_E_Neopren, N_E_Suit)
        .AddNamesS(Sex.male, Article.yes, N_S_Traje, P_S_De, N_S_Neopreno, A_S_engrasada )
        .AddSynNamesG(N_G_Neopren, N_G_Anzug)
        .AddProperties(Property.takeable, Property.dressableP1, Property.greasetarget, Property.giveableP2)
        .AddDescription(() => Examine_I00_Neopren_Suit_Protected);

        I00_Mussel = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Mussel)
        .AddNamesG(Sex.female, Article.yes, A_G_scharfkantig, N_G_Miesmuschel)
        .AddNamesE(Sex.neuter, Article.yes, A_E_sharp_edged, N_E_Seashell)
        .AddNamesS(Sex.female, Article.yes, N_S_Concha)
        .AddSynNamesG(N_G_Muschel)
        .AddSynNamesE(N_E_Shell, N_E_Mussel, A_E_edgy)
        .AddSynNamesS(N_S_Mejillon)
        .AddDescription(() => Examine_I00_Mussel)
        .AddProperties(Property.takeable, Property.cuttool, Property.giveableP2);

        I00_Tennis_Rackets = new IFObject(LocRef.In, I05_Red_Box, Handle_I00_Tennis_Rackets )
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Tennisschlaeger)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Tennis, N_E_Rackets)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Raquetas, P_S_De, N_S_Tenis )
        .AddSynNamesG(N_G_Tennis, N_G_Schlaeger)
        .AddSynNamesE(N_E_Racket)
        .AddSynNamesS(N_S_Raqueta)
        .AddDescription(() => Examine_I00_Tennis_Rackets)
        .AddProperties(Property.takeable, Property.wraptarget, Property.giveableP2, Property.wraptarget);

        I00_Metal_Bucket = new IFObject(LocRef.In, I00_Zerotank)
        .AddNamesG(Sex.male, Article.yes, N_G_Blecheimer)
        .AddNamesE(Sex.neuter, Article.yes, AN_E_Metal, N_E_Bucket)
        .AddNamesS(Sex.male, Article.yes, N_S_Cubo, P_S_De, N_S_Metal )
        .AddSynNamesG(N_G_Blech, N_G_Eimer)
        .AddSynNamesS(N_S_Chapa )
        .AddDescription(() => Examine_I00_Metal_Bucket)
        .AddProperties(Property.takeable, Property.knockable, Property.giveableP2, Property.pourable, Property.tipableP3);

        I00_Metal_Bucket_Slime = new IFObject(LocRef.In, L20_Lookout, Handle_I00_Metal_Bucket_Slime )
        .AddNamesG(Sex.male, Article.yes, N_G_Blecheimer)
        .AddNamesE(Sex.neuter, Article.yes, AN_E_Metal, N_E_Bucket)
        .AddNamesS(Sex.male, Article.yes, N_S_Cubo, P_S_De, N_S_Metal)
        .AddSynNamesG(N_G_Blech, N_G_Eimer, N_G_Glibber, N_G_Schleim, N_G_Koerperteile, N_G_Knochenglibber)
        .AddSynNamesE(N_E_Slime, N_E_Body, N_E_Parts, N_E_Goo )
        .AddSynNamesS(N_S_Baba, N_S_Partes, N_S_Cuerpo, N_S_Pringue, N_S_Huesos )
        .AddDescription(() => Examine_I00_Metal_Bucket_Slime)
        .AddProperties(Property.takeable, Property.fillitem, Property.knockable, Property.giveableP2, Property.pourable, Property.tipableP3);

        I00_Plastic_Bucket = new IFObject(LocRef.In, I26_Cleaning_Cabinet, Handle_I00_Plastic_Bucket, HandleObj_I00_Plastic_Bucket)
        .AddNamesG(Sex.male, Article.yes, N_G_Plastikeimer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Plastic, N_E_Bucket)
        .AddNamesS(Sex.male, Article.yes, N_S_Cubo, P_S_De, N_S_Plastico )
        .AddSynNamesG(N_G_Plastik, N_G_Eimer, N_G_Putzeimer )
        .AddDescription(() => Examine_I00_Plastic_Bucket)
        .AddProperties(Property.takeable, Property.fillable, Property.giveableP2, Property.tipableP3);

        I00_Plastic_Skull = new IFObject(LocRef.In, I05_Green_Box, Handle_I00_Plastic_Skull, HandleObj_I00_Plastic_Skull)
        .AddNamesG(Sex.male, Article.yes, N_G_Plastikschaedel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Plastic, N_E_Skull)
        .AddNamesS(Sex.female, Article.yes, N_S_Calavera, P_S_De, N_S_Plastico )
        .AddSynNamesG(N_G_Plastik, N_G_Schaedel)
        .AddDescription(() => Examine_I00_Plastic_Skull)
        .AddProperties(Property.takeable, Property.connectable, Property.loadable, Property.giveable, Property.activateable, Property.knockable, Property.throwable);

        I00_Plastic_Bucket_Water = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Plastic_Bucket_Water)
        .AddNamesG(Sex.male, Article.yes, N_G_Plastikeimer)
        .AddNamesE(Sex.neuter, Article.yes, A_E_filled, N_E_Plastic, N_E_Bucket)
        .AddNamesS(Sex.male, Article.yes, N_S_Cubo, P_S_De, N_S_Plastico, VA_S_Llena )
        .AddSynNamesG(N_G_Plastik, N_G_Eimer, A_G_gefuellt, N_G_Wasser, N_G_Putzeimer)
        .AddSynNamesE(N_E_Water)
        .AddDescription(() => Examine_I00_Plastic_Bucket_Water)
        .AddProperties(Property.takeable, Property.tipableP3, Property.pourable, Property.extinguisher, Property.giveableP2);

        I00_Beige_Fabric_Strips = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Beige_Fabric_Strips)
        .AddNamesG(Sex.male_pl, Article.yes, A_G_beige, N_G_Stoffstreifen)
        .AddNamesE(Sex.neuter_pl, Article.yes, A_E_beige, N_E_Fabric, N_E_Strips)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Tiras, P_S_De, N_S_Tela, A_S_beige )
        .AddSynNamesG(N_G_Streifen, N_G_Stoff, N_G_Segelstreifen)
        .AddSynNamesE(N_E_Strip)
        .AddDescription(() => Examine_I00_Beige_Fabric_Strips)
        .AddProperties(Property.takeable, Property.tieable, Property.tietarget, Property.lightable, Property.giveableP2, Property.twistable);

        I00_Gray_Fabric_Strips = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Gray_Fabric_Strips)
        .AddNamesG(Sex.male_pl, Article.yes, A_G_grau, N_G_Stoffstreifen)
        .AddNamesE(Sex.neuter_pl, Article.yes, A_E_gray, N_E_Fabric, N_E_Strips)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Tiras, P_S_De, N_S_Tela, A_S_gris)
        .AddSexesS(Sex.female_pl, Sex.none, Sex.female, Sex.female_pl )
        .AddSynNamesG(N_G_Streifen, N_G_Stoff, N_G_Segelstreifen)
        .AddSynNamesE( A_E_grey)
        .AddSynNamesE(N_E_Strip)
        .AddDescription(() => Examine_I00_Gray_Fabric_Strips)
        .AddProperties(Property.takeable, Property.tieable, Property.tietarget, Property.lightable, Property.giveableP2, Property.twistable);

        I00_Long_Fabric_Strips = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Long_Fabric_Strips )
        .AddNamesG(Sex.male_pl, Article.yes, A_G_lang, N_G_Stoffstreifen)
        .AddNamesE(Sex.neuter_pl, Article.yes, A_E_long, N_E_Fabric, N_E_Strips)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Tiras, A_S_larga, P_S_De, N_S_Tela )
        .AddSynNamesG(N_G_Streifen, N_G_Stoff, N_G_Segelstreifen)
        .AddSynNamesE(N_E_Strip)
        .AddDescription(() => Examine_I00_Long_Fabric_Strips)
        .AddProperties(Property.takeable, Property.tieable, Property.tietarget, Property.lightable, Property.giveableP2, Property.twistable);

        I00_Long_Rope = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Long_Rope )
        .AddNamesG(Sex.neuter, Article.yes, A_G_lang, N_G_Seil)
        .AddNamesE(Sex.neuter, Article.yes, A_E_long, N_E_Rope)
        .AddNamesS(Sex.female, Article.yes, N_S_Cuerda, A_S_larga)
        .AddSynNamesG(N_G_Stoffstreifen)
        .AddSynNamesE( N_E_Fabric, N_E_Strips)
        .AddSynNamesS( N_S_Tiras, P_S_De, N_S_Tela, A_S_retorcida, N_S_Cable, P_S_De, N_S_Cabrestante, N_S_Cabo, N_S_Cabestrante)
        .AddSynNamesG(N_G_Streifen, N_G_Stoff, A_G_verdreht)
        .AddSynNamesE(N_E_Strip, A_E_twisted )
        .AddDescription(() => Examine_I00_Long_Rope)
        .AddProperties(Property.takeable, Property.tieable, Property.tietarget, Property.lightable);

        I00_Pulser = new IFObject(LocRef.In, L20_Lookout, Handle_I00_Pulser )
        .AddNamesG(Sex.male, Article.yes, N_G_Impulsgeber)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pulser)
        .AddNamesS( Sex.male, Article.yes, N_S_Generador, P_S_De, N_S_Impulsos )
        .AddSynNamesS(N_S_Mando, P_S_A, N_S_Distancia )
        .AddSynNamesG(N_G_Impuls, N_G_Geber, N_G_Pulser, N_G_Knopf)
        .AddSynNamesG(N_E_Button)
        .AddDescription(() => Examine_I00_Pulser)
        .AddProperties(Property.takeable, Property.activateable, Property.usableP3,Property.throwableP3, Property.giveable);

        I00_Doubloon = new IFObject(LocRef.In, I28_Drawer, Handle_I00_Doubloon)
        .AddNamesG(Sex.female, Article.yes, N_G_Dublone)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Doubloon)
        .AddNamesS(Sex.male, Article.yes, N_S_Doblon)
        .AddSynNamesG(N_G_Muenze)
        .AddSynNamesE(N_E_Coin)
        .AddProperties(Property.takeable, Property.throwableP3, Property.giveable )
        .AddDescription(() => Examine_I00_Doubloon);

        I00_Crowbar = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Crowbar)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Brecheisen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Crowbar)
        .AddNamesS(Sex.female, Article.yes, N_S_Palanca)
        .AddSynNamesG(N_G_Stemmeisen, N_G_Hebeleisen, N_G_Eisen, N_G_Brech, N_G_Brechstange, N_G_Stange )
        .AddSynNamesE(N_E_Bar)
        .AddSynNamesS(N_S_Barra, P_S_De)
        .AddDescription(() => Examine_I00_Crowbar)
        .AddProperties(Property.takeable, Property.pulltool, Property.lifttool, Property.breaktool, Property.levertool, Property.throwable, Property.giveableP2, Property.prytoolP3, Property.weapon);

        I00_Hand = new IFObject(LocRef.In, GG.CurrentChar, Handle_I00_Hand)
        .AddNamesG(Sex.female, Article.yes, N_G_Hand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hand)
        .AddNamesS(Sex.male, Article.yes, N_S_Mano)
        .AddDescription(() => Examine_I00_Hand)
        .SetBackground(true);
        I00_Hand.IsMentionable = false;

        I00_Hands = new IFObject(LocRef.In, GG.CurrentChar )
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Haende)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hands)
        .AddNamesS(Sex.female_pl, Article.yes, N_S_Manos)
        .AddDescription(() => Examine_I00_Hands)
        .AddProperties( Property.touchable)
        .SetBackground(true);
        I00_Hands.IsMentionable = false;

        I00_Face = new IFObject(LocRef.In, GG.CurrentChar, Handle_I00_Face)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Gesicht)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Face)
        .AddNamesS(Sex.female, Article.yes, N_S_Cara)
        .AddDescription(() => Examine_I00_Face)
        .SetBackground(true);
        I00_Face.IsMentionable = false;

        I00_Mind = new IFObject(LocRef.In, GG.CurrentChar, Handle_I00_Mind)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Verstand)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Mind)
        .AddNamesS(Sex.female, Article.yes, N_S_Mente)
        .AddDescription(() => Examine_I00_Mind)
        .SetBackground(true);
            I00_Mind.IsMentionable = false;

        I00_Head = new IFObject(LocRef.In, GG.CurrentChar, Handle_I00_Head)
        .AddNamesG(Sex.male, Article.yes, N_G_Kopf)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Head)
        .AddNamesS(Sex.female, Article.yes, N_S_Cabeza)
        .AddDescription(() => Examine_I00_Head)
        .SetBackground(true);
        I00_Head.IsMentionable = false;

        I00_Skin = new IFObject(LocRef.In, GG.CurrentChar, Handle_I00_Skin)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Haut)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Skin)
        .AddNamesS(Sex.female, Article.yes, N_S_Piel)
        .AddDescription(() => Examine_I00_Skin)
        .AddProperties( Property.touchable, Property.strokeable)
        .SetBackground(true);
        I00_Skin.IsMentionable = false;


        I00_Wrapped_Fruit_Mush = new IFObject(LocRef.In, I09_Barrel, Handle_I00_Wrapped_Fruit_Mush)
        .AddNamesG(Sex.male, Article.yes, A_G_eingewickelt, N_G_Fruchtmatsch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_wrapped, N_E_Fruit, N_E_Mush)
        .AddNamesS(Sex.female, Article.yes, N_S_Pulpa, P_S_De, N_S_Fruta, A_S_envuelta )
        .AddSynNamesG(N_G_Frucht, N_G_Matsch)
        .AddSynNamesE(N_E_Mud)
        .AddSynNamesS(N_S_Barro)
        .AddDescription(() => Examine_I00_Wrapped_Fruit_Mush)
        .AddContentOn(1)
        .AddProperties(Property.takeable, Property.cleanable, Property.giveableP2);
        I00_Wrapped_Fruit_Mush.IsInvisibleOn = true;

        I00_Fruit_Mush = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Fruit_Mush)
        .AddNamesG(Sex.male, Article.yes, N_G_Fruchtmatsch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Fruit, N_E_Mush)
        .AddNamesS(Sex.female, Article.yes, N_S_Pulpa, P_S_De, N_S_Fruta )
        .AddSynNamesG(N_G_Frucht, N_G_Matsch)
        .AddSynNamesE(N_E_Mud)
        .AddSynNamesS(N_S_Barro)
        .AddDescription(() => Examine_I00_Fruit_Mush)
        .AddProperties(Property.takeable, Property.eatable, Property.giveableP2);

        I00_Cling_Film = new IFObject(LocRef.On, I00_Wrapped_Fruit_Mush, Handle_I00_Cling_Film, HandleObj_I00_Cling_Film )
        .AddNamesG(Sex.female, Article.yes, A_G_dreckig, N_G_Frischhaltefolie)
        .AddNamesE(Sex.neuter, Article.yes, A_E_dirty, N_E_Plastic, VN_E_Wrap)
        .AddNamesS(Sex.male, Article.yes, N_S_Film, P_S_De, N_S_Plastico, A_S_sucia )
        .AddSynNamesG( N_G_Frischhalte, N_G_Folie )
        .AddSynNamesE(N_E_Cling, N_E_Film)
        .AddSynNamesS(N_S_Film, A_S_transparente, N_S_Envoltorio )
        .AddDescription(() => Examine_I00_Cling_Film)
        .AddProperties(Property.takeable, Property.pulloffable, Property.removeableP3, Property.cleanable, Property.giveableP2, Property.wrapable, Property.wipeoffable);

        I00_Clean_Cling_Film = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Clean_Cling_Film )
        .AddNamesG(Sex.female, Article.yes, A_G_sauber, N_G_Frischhaltefolie)
        .AddNamesE(Sex.neuter, Article.yes, VA_E_clean, N_E_Plastic, VN_E_Wrap)
        .AddNamesS(Sex.male, Article.yes, N_S_Film, P_S_De, N_S_Plastico, VA_S_limpia )
        .AddSynNamesG(N_G_Frischhalte, N_G_Folie)
        .AddSynNamesE(N_E_Cling, N_E_Film)
        .AddSynNamesS(N_S_Film, A_S_transparente, N_S_Envoltorio)
        .AddDescription(() => Examine_I00_Clean_Cling_Film)
        .AddProperties(Property.takeable, Property.pulloffableP3, Property.removeableP3, Property.giveableP2, Property.wrapable);

        I00_Makeshift_Paddle = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Makeshift_Paddle)
        .AddNamesG(Sex.neuter, Article.yes, A_G_provisorisch, NV_G_Paddel)
        .AddNamesE(Sex.neuter, Article.yes, A_E_makeshift, NV_E_Paddle)
        .AddNamesS(Sex.male, Article.yes, N_S_Remo, A_S_improvisada )
        .AddSynNamesG(NV_G_Ruder)
        .AddSynNamesE(NV_E_Row, N_E_Rows, N_E_Paddles)
        .AddSynNamesS(N_S_Pala)
        .AddDescription(() => Examine_I00_Makeshift_Paddle)
        .AddProperties(Property.takeable, Property.paddleable, Property.giveableP2, Property.usable);

        I00_Hat = new IFObject(LocRef.At, I18_Gravecross_Shabby, Handle_I00_Hat)
        .AddNamesG(Sex.male, Article.yes, N_G_Piratenhut)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Hat)
        .AddNamesS(Sex.male, Article.yes, N_S_Sombrero, P_S_De, NA_S_pirata )
        .AddSynNamesG(N_G_Hut)
        .AddDescription(() => Examine_I00_Hat)
        .AddDescriptionLoc(() => LocDesc_I00_Hat)
        .AddProperties(Property.takeable, Property.dressableP1, Property.giveable);

        I00_Microspikes = new IFObject(LocRef.In, I18_Chest, Handle_I00_Microspikes )
        .AddNamesG(Sex.female_pl, Article.yes, N_G_Groedel)
        .AddNamesE(Sex.neuter_pl, Article.yes, N_E_Microspikes)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Microcrampones )
        .AddSynNamesG(N_G_Spikes, N_G_Steigeisen, N_G_Geschirr, N_G_Microspikes, N_G_Mikro, N_G_Micro, N_G_Mini )
        .AddSynNamesE(N_E_Micro, N_E_Spikes, N_E_Crampons)
        .AddSynNamesS(N_S_Micro, N_S_Crampones, A_S_ligera, N_S_Arnes )
        .AddDescription(() => Examine_I00_Microspikes)
        .AddProperties(Property.takeable, Property.dressableP1, Property.giveable );

        I00_Arrow = new IFObject(LocRef.At, I16_Mast, Handle_I00_Arrow, HandleObj_I00_Arrow)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha)
        .AddProperties(Property.takeable, Property.pulloutable, Property.tietarget, Property.tieableP3, Property.spearable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Arrow)
        .AddDescriptionLoc(() => LocDesc_I00_Arrow);
        I00_Arrow.Probability = 2.0f;

        I00_Arrow_Cord = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Arrow_Cord, HandleObj_I00_Arrow_Cord)
        .AddNamesG(Sex.male, Article.yes, N_G_Pfeil)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Arrow)
        .AddNamesS(Sex.female, Article.yes, N_S_Flecha)
        .AddProperties(Property.takeable, Property.throwable, Property.tietarget, Property.shootable, Property.spearable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Arrow_Cord)
        .AddAppendix(() => Appendix_I00_Arrow_Cord)
        .AddSynNamesG(N_G_Schnur)
        .AddSynNamesE(N_E_String, N_E_Cord)
        .AddSynNamesS(N_S_Cordel, N_S_Cuerda, N_S_Hilo);
        I00_Arrow_Cord.Probability = 2.0f;

        I00_Note = new IFObject(LocRef.At, I16_Mast, Handle_I00_Note)
        .AddNamesG(Sex.female, Article.yes, VN_G_Notiz)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Note)
        .AddNamesS(Sex.female, Article.yes, N_S_Nota)
        .AddSynNamesG( N_G_Zettel)
        .AddProperties(Property.takeable, Property.pullableP3, Property.readable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Note)
        .AddDescriptionLoc(() => LocDesc_I00_Note);

        I00_Bow = new IFObject(LocRef.In, L23_Shed, Handle_I00_Bow)
        .AddNamesG(Sex.male, Article.yes, N_G_Bogen)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Composite, VN_E_Bow )
        .AddNamesS(Sex.male, Article.yes, N_S_Arco, A_S_compuesta )
        .AddSynNamesG( N_G_Komposit, N_G_Kompositbogen)
        .AddSynNamesS( A_S_composite )
        .AddProperties(Property.takeable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Bow)
        .AddDescriptionLoc(() => LocDesc_I00_Bow);

        I00_Protein_Bar = new IFObject(LocRef.On, I10_Ledge, Handle_I00_Protein_Bar)
        .AddNamesG(Sex.male, Article.yes, N_G_Proteinriegel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Protein, N_E_Bar )
        .AddNamesS(Sex.female, Article.yes, N_S_Barrita, P_S_De, N_S_Proteinas )
        .AddSynNamesG( N_G_Protein, N_G_Riegel )
        .AddSynNamesG( N_S_Proteina )
        .AddProperties(Property.giveable, Property.eatable, Property.takeable)
        .AddDescription(() => Examine_I00_Protein_Bar)
        .AddDescriptionLoc(() => LocDesc_I00_Protein_Bar);

        I00_Blaster_Box = new IFObject(LocRef.On, I19_Pole, Handle_I00_Blaster_Box, HandleObj_I00_Blaster_Box)
        .AddNamesG(Sex.male, Article.yes, N_G_Bruellwuerfel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Boom, N_E_Box)
        .AddNamesS(Sex.male, Article.yes, N_S_Equipo, P_S_De, N_S_Musica, A_S_portatil )
        .AddSynNamesG( N_G_Bruell, N_G_Wuerfel, N_G_Box, N_G_Musik )
        .AddSynNamesE(N_E_Blaster, N_E_Boombox, N_E_Music)
        .AddSynNamesS( N_S_Boombox, N_S_Radiocasete, N_S_Parlante, N_S_Altavoz )
        .AddProperties(Property.giveable, Property.activateableP3, Property.switchonable, Property.throwtarget, Property.takeable, Property.switchoffable, Property.pushwithable)
        .AddDescription(() => Examine_I00_Blaster_Box)
        .SetController( Do_I00_Blaster_Box )
        .AddDescriptionLoc(() => LocDesc_I00_Blaster_Box);

        I00_Tin_Bowl = new IFObject(LocRef.In, L23_Shed, Handle_I00_Tin_Bowl)
        .AddNamesG(Sex.male, Article.yes, N_G_Blechnapf)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Tin, N_E_Bowl)
        .AddNamesS(Sex.male, Article.yes, N_S_Cuenco, P_S_De, N_S_Hojalata)
        .AddProperties(Property.takeable, Property.throwable, Property.fillable, Property.place2able, Property.pushunderableP3, Property.pushunderitem, Property.knockable, Property.giveableP2)
        .AddSynNamesG(N_G_Blech, N_G_Napf, N_G_Schale, N_G_Schuessel, N_G_Dose, N_G_Buechse)
        .AddSynNamesE(N_E_Can)
        .AddDescription(() => Examine_I00_Tin_Bowl_a)
        .AddDescriptionLoc(() => LocDesc_I00_Tin_Bowl)
        .AddContainer(5);

        I00_Parotti = new IFObject(LocRef.On, I24_Perch, Handle_I00_Parotti)
        .AddNamesG(Sex.male, Article.yes, N_G_Papagei)
        .AddNamesE(Sex.male, Article.yes, N_E_Parrot)
        .AddNamesS(Sex.male, Article.yes, N_S_Loro)
        .AddSynNamesG(N_G_Parotti, N_G_Papageien)
        .AddSynNamesE(N_E_Parotti)
        .AddSynNamesS(N_S_Parotti)
        .AddProperties(Property.takeable, Property.talkable, Property.catchable, Property.soundemitter, Property.beatableP2, Property.giveable)
        .SetController(Do_I00_Parotti)
                .SetDialogPartnerId((TypeID)109)

        .AddDescriptionLoc(() => LocDesc_I00_Parotti)
        .AddDescription(() => Examine_I00_Parotti);

        I00_Book = new IFObject(LocRef.In, I05_Book_Box, Handle_I00_Book)
        .AddNamesG(Sex.neuter, Article.yes, A_G_gelb, N_G_Buch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_yellow, N_E_Book)
        .AddNamesS(Sex.male, Article.yes, N_S_Libro, A_S_amarilla )
        .AddSynNamesG( N_G_Rezept, N_G_Rezepte )
        .AddSynNamesE(N_E_Recipe, N_E_Recipes)
        .AddSynNamesS(N_S_Receta, N_S_Recetas)
        .AddProperties(Property.takeable, Property.readable, Property.giveable, Property.knockatable, Property.throwable)
        .AddDescription(() => Examine_I00_Book);

        I00_Thick_Book = new IFObject(LocRef.In, I09_Right_Box, Handle_I00_Thick_Book )
        .AddNamesG(Sex.neuter, Article.yes, A_G_dick, N_G_Buch)
        .AddNamesE(Sex.neuter, Article.yes, A_E_thick, N_E_Book)
        .AddNamesS(Sex.male, Article.yes, N_S_Libro, A_S_gruesa)
        .AddSynNamesE( N_E_Compartment )
        .AddSynNamesG( N_G_Fach)
        .AddSynNamesS( N_S_Compartimento)
        .AddProperties(Property.takeable, Property.readable, Property.closeableP1, Property.closed, Property.knockable, Property.giveableP2, Property.throwable)
        .AddDescription(() => Examine_I00_Thick_Book);
        I00_Thick_Book.Probability = 0.9f;

        I00_Ghostpirates = new IFObject(LocRef.In, L26_Lair, Handle_I00_Ghostpirates)
        .AddNamesG(Sex.male_pl, Article.yes, N_G_Geisterpiraten)
        .AddNamesE(Sex.male_pl, Article.yes, N_E_Ghost, N_E_Pirates)
        .AddNamesS(Sex.male_pl, Article.yes, N_S_Piratas, N_S_Fantasma )
        .AddSynNamesG(N_G_Geist, N_G_Geister, N_G_Pirat, N_G_Piraten, N_G_Geistern)
        .AddSynNamesE(N_E_Ghosts)
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddDescription(() => Examine_I00_Ghostpirates)
        .SetController(Do_I00_Ghostpirates)
        .SetDialogPartnerId((TypeID)110)
        .SetBackground(true);
        // .AddDescriptionLoc(() => LocDesc_I00_Ghostpirates);

        I00_Old_Ghostpirate = new IFObject(LocRef.In, L26_Lair, Handle_I00_Old_Ghostpirate)
        .AddNamesG(Sex.male, Article.yes, A_G_alt, N_G_Geisterpirat)
        .AddNamesE(Sex.male, Article.yes, A_E_old, N_E_Ghost, N_E_Pirate)
        .AddNamesS(Sex.male, Article.yes, NA_S_pirata, N_S_Fantasma, A_S_vieja)
        .AddSynNamesG(N_G_Geist, N_G_Pirat, N_G_Piraten, N_G_Geisterpiraten)
        .AddSynNamesE(N_E_Ghosts)
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddDescription(() => Examine_I00_Old_Ghostpirate)
        .SetDialogPartnerId((TypeID)111)
        .SetBackground( true );

        I00_Beardy_Ghostpirate = new IFObject(LocRef.In, L26_Lair, Handle_I00_Beardy_Ghostpirate)
        .AddNamesG(Sex.male, Article.yes, A_G_baertig, N_G_Geisterpirat)
        .AddNamesE(Sex.male, Article.yes, A_E_bearded, N_E_Ghost, N_E_Pirate)
        .AddNamesS(Sex.male, Article.yes, NA_S_pirata, N_S_Fantasma, A_S_barbuda )
        .AddSynNamesG(N_G_Geist, N_G_Pirat, N_G_Piraten, N_G_Geisterpiraten)
        .AddSynNamesE(N_E_Ghosts, A_E_beardy )
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddDescription(() => Examine_I00_Beardy_Ghostpirate)
        .SetDialogPartnerId((TypeID)112)
        .SetBackground( true );

        I00_Dynamic_Ghostpirate = new IFObject(LocRef.In, L26_Lair, Handle_I00_Dynamic_Ghostpirate)
        .AddNamesG(Sex.male, Article.yes, A_G_dynamisch, N_G_Geisterpirat)
        .AddNamesE(Sex.male, Article.yes, A_E_dynamic, N_E_Ghost, N_E_Pirate)
        .AddNamesS(Sex.male, Article.yes, NA_S_pirata, N_S_Fantasma, A_S_dinamica )
        .AddSynNamesG(N_G_Geist, N_G_Pirat, N_G_Piraten, N_G_Geisterpiraten)
        .AddSynNamesE(N_E_Ghosts)
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddDescription(() => Examine_I00_Dynamic_Ghostpirate)
        .SetController(Do_I00_Dynamic_Ghostpirate)
        .SetDialogPartnerId((TypeID)113)
        .SetBackground( true );
        I00_Dynamic_Ghostpirate.Probability = 2.0d;

        I00_String = new IFObject(LocRef.In, L06_Cave, Handle_I00_String)
        .AddNamesG(Sex.female, Article.yes, N_G_Schnur)
        .AddNamesE(Sex.neuter, Article.yes, N_E_String)
        .AddNamesS(Sex.male, Article.yes, N_S_Cordel)
        .AddSynNamesS( N_S_Hilo, N_S_Cuerda )
        .AddProperties(Property.takeable, Property.untieable, Property.tieable, Property.tietarget, Property.lightable, Property.giveableP2, Property.stretchableP3)
        .AddDescription(() => Examine_I00_String)
        .AddDescriptionLoc(() => LocDesc_I00_String);

        I00_Diary = new IFObject(LocRef.In, I10_Hole, Handle_I00_Diary)
        .AddNamesG(Sex.neuter, Article.yes, A_G_gebunden, N_G_Buch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hardcover, N_E_Book )
        .AddNamesS(Sex.male, Article.yes, N_S_Libro, A_S_encuadernada )
        .AddSynNamesG( N_G_Tagebuch)
        .AddSynNamesE(N_E_Diary)
        .AddDescription(() => Examine_I00_Diary)
        .AddSynNamesG(N_G_Buch)
        .AddProperties(Property.takeable, Property.readable, Property.lightable, Property.giveableP2, Property.throwable);

        I00_Golden_Trumpet = new IFObject(LocRef.At, I15_Tree, Handle_I00_Golden_Trumpet)
        .AddNamesG(Sex.female, Article.yes, A_G_golden, N_G_Trompete)
        .AddNamesE(Sex.neuter, Article.yes, A_E_golden, N_E_Trumpet)
        .AddNamesS(Sex.female, Article.yes, N_S_Trompeta, A_S_dorada )
        .AddProperties(Property.takeable, Property.showable, Property.pullableP2, Property.pluckable, Property.eatableP2, Property.blowableP3, Property.playableP3, Property.lightable, Property.giveableP2)
        .AddDescriptionLoc(() => LocDesc_I00_Golden_Trumpet)
        .AddSynNamesG(NV_G_Pflanze, N_G_Blume, N_G_Ranke)
        .AddSynNamesE(NV_E_Plant, N_E_Plants, N_E_Flower, N_E_Vine, N_E_Flowers)
        .AddSynNamesS(N_S_Enredadera, N_S_Flor, N_S_Flores)
        .AddDescription(() => Examine_I00_Golden_Trumpet);
        I00_Golden_Trumpet.IsTakeMCAbleP1 = false;
        I00_Golden_Trumpet.IsTakeMCAbleP2 = false;

        I00_Coconut = new IFObject(LocRef.Under, I12_Bushes, Handle_I00_Coconut )
        .AddNamesG(Sex.female, Article.yes, N_G_Kokosnuss)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Coconut)
        .AddNamesS(Sex.male, Article.yes, N_S_Coco)
        .AddProperties(Property.takeable, Property.showable, Property.eatable, Property.knockable, Property.giveableP2, Property.throwable, Property.weapon)
        .AddDescription(() => Examine_I00_Coconut)
        .AddSynNamesG(N_G_Nuss)
        .AddSynNamesE(N_E_Nut);
        I00_Coconut.IsMentionable = false;

        I00_Lighter = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Lighter, ObjHandle_I00_Lighter)
        .AddNamesG(Sex.neuter, Article.yes, N_G_Feuerzeug)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Lighter)
        .AddNamesS(Sex.male, Article.yes, N_S_Encendedor)
        .AddProperties(Property.takeable, Property.lighter, Property.turnonable, Property.giveableP2, Property.throwable)
        .AddDescription(() => Examine_I00_Lighter)
        .AddSynNamesG(VN_G_Feuer, N_G_Zeug);

        I00_Sack = new IFObject(LocRef.In, I08_Locker, Handle_I00_Sack )
        .AddNamesG(Sex.male, Article.yes, N_G_Sack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sack)
        .AddNamesS(Sex.male, Article.yes, N_S_Saco)
        .AddProperties(Property.takeable, Property.fillable, Property.lightable, Property.giveableP2)
        .AddDescription( () => Examine_I00_Sack );


        I00_Sack_With_Foliage = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Sack_With_Foliage )
        .AddNamesG(Sex.male, Article.yes, N_G_Sack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sack)
        .AddNamesS(Sex.male, Article.yes, N_S_Saco )
        .AddProperties(Property.takeable, Property.spreadaroundable)
        .AddSynNamesG(N_G_Laub, N_G_Blaetter)
        .AddSynNamesE(N_E_Foliage, N_E_Leaves)
        .AddSynNamesS(P_S_Con, N_S_Follaje)
        .AddAppendix( () => Appendix_I00_Sack_With_Foliage)
        .AddDescription(() => Examine_I00_Sack_With_Foliage)
        .AddProperties(Property.takeable, Property.lightable, Property.tiptarget, Property.eatableP3, Property.giveable);

        I00_Sack_With_Treasure = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Sack_With_Treasure)
        .AddNamesG(Sex.male, Article.yes, N_G_Sack)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Sack)
        .AddNamesS(Sex.male, Article.yes, N_S_Saco, P_S_Con, Art_S_El, N_S_Tesoro)
        .AddSynNamesG(N_G_Schatz, N_G_Gold, N_G_Geschmeide )
        .AddSynNamesE(N_E_Treasure, N_E_Gold, N_E_Jewelry, N_E_Jewels )
        .AddSynNamesS( N_S_Oro, N_S_Alhajas, N_S_Joyeria, N_S_Prendas )
        .AddDescription(() => Examine_I00_Sack_With_Treasure)
        .AddProperties(Property.takeable, Property.giveable);

        I00_Canister = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Canister)
        .AddNamesG(Sex.male, Article.yes, N_G_Kanister)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Canister)
        .AddNamesS(Sex.male, Article.yes, N_S_Bidon)
        .AddSynNamesG(N_G_Ektoplasma, N_G_Ekto, N_G_Plasma)
        .AddSynNamesE(N_E_Ectoplasm, N_E_Ecto, N_E_Plasm )
        .AddSynNamesS(N_S_Ectoplasma)
        .AddDescription(() => Examine_I00_Canister)
        .AddProperties(Property.knockable, Property.takeable, Property.giveableP2, Property.fillitem);

        I00_Angry_Zombie = new IFObject(LocRef.In, L16_Hill, Handle_I00_Angry_Zombie)
        .AddNamesG(Sex.male, Article.yes, A_G_wuetend, N_G_Zombie)
        .AddNamesE(Sex.neuter, Article.yes, A_E_angry, N_E_Zombie)
        .AddNamesS(Sex.male, Article.yes, N_S_Zombi, A_S_enfadata)
        .AddSynNamesG( N_G_Pirat, N_G_Norbert, N_G_Zombiepirat)
        .AddSynNamesE(N_E_Pirate, N_E_Norbert)
        .AddSynNamesS(NA_S_pirata, N_S_Norbert)
        .AddDescription(() => Examine_I00_Angry_Zombie)
        .SetBackground(true)
        .SetController(Do_I00_Angry_Zombie)
        .SetDialogPartnerId((TypeID)114)
        .AddProperties(Property.talkable, Property.soundemitter);

        I00_Zombie_Horde = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I00_Zombie_Horde)
        .AddNamesG(Sex.female, Article.yes, N_G_Zombiehorde)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Zombie, N_E_Horde)
        .AddNamesS(Sex.female, Article.yes, N_S_Horda, P_S_De, N_S_Zombis )
        .AddSynNamesG(N_G_Zombies, N_G_Horde, N_G_Zombie, N_G_Piraten, N_G_Zombiepiraten)
        .AddSynNamesE(N_E_Zombie, N_E_Horde, N_E_Zombies, N_E_Pirates)
        .AddSynNamesS(NA_S_pirata, N_S_Piratas, N_S_Zombi)
        .AddProperties(Property.talkable, Property.soundemitter)
        .SetController(Do_I00_Zombie_Horde)
        .SetBackground(true)
        .SetDialogPartnerId((TypeID)115)
        .AddDescription(() => Examine_I00_Zombie_Horde);

        I00_Small_Zombie = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I00_Small_Zombie )
        .AddNamesG(Sex.male, Article.yes, A_G_klein, N_G_Zombie)
        .AddNamesE(Sex.neuter, Article.yes, A_E_small, N_E_Zombie)
        .AddNamesS(Sex.male, Article.yes, N_S_Zombi, A_S_pequena )
        .AddSynNamesE(A_E_little, N_E_Pirate)
        .AddSynNamesG(N_G_Pirat, N_G_Zombiepirat)
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddContentAt(1)
        .AddDescription(() => Examine_I00_Small_Zombie)
        .SetController(Do_I00_Small_Zombie)
        .SetDialogPartnerId((TypeID)116)
        .AddDescriptionLoc(() => LocDesc_I00_Small_Zombie);

        I00_Jacket = new IFObject(LocRef.At, I00_Small_Zombie, Handle_I00_Jacket)
        .AddNamesG(Sex.female, Article.yes, N_G_Piratenjacke)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pirate, N_E_Jacket)
        .AddNamesS(Sex.female, Article.yes, N_S_Chaqueta, P_S_De, NA_S_pirata )
        .AddProperties(Property.takeable, Property.dressableP1, Property.giveableP2)
        .AddDescription(() => Examine_I00_Jacket)
        // .AddDescriptionLoc(LocDesc_I00_Jacket)
        .SetBackground(true)
        .AddSynNamesG(N_G_Jacke);


        I00_Big_Zombie = new IFObject(LocRef.In, L19_Inside_Pirates_Lair, Handle_I00_Big_Zombie, HandleObj_I00_Big_Zombie )
        .AddNamesG(Sex.male, Article.yes, A_G_gross, N_G_Zombie)
        .AddNamesE(Sex.neuter, Article.yes, A_E_big, N_E_Zombie)
        .AddNamesS(Sex.male, Article.yes, N_S_Zombi, A_S_grande)
        .AddSynNamesE(A_E_large, N_E_Pirate)
        .AddSynNamesG(N_G_Pirat, N_G_Zombiepirat )
        .AddSynNamesS(A_S_enorme)
        .AddProperties(Property.talkable, Property.soundemitter)
        .AddContentAt(10)
        .AddDescription(() => Examine_I00_Big_Zombie)
        .SetController( Do_I00_Big_Zombie)
                .SetDialogPartnerId((TypeID)117)
        .AddDescriptionLoc(() => LocDesc_I00_Big_Zombie);   

        I00_Pennant = new IFObject(LocRef.At, I08_Mast, Handle_I00_Pennant)
        .AddNamesG(Sex.male, Article.yes, N_G_Wimpel)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Pennant)
        .AddNamesS(Sex.male, Article.yes, N_S_Gallardete )
        .AddSynNamesS(N_S_Banderin)
        .AddProperties(Property.takeable, Property.lightable, Property.giveableP2)
        .AddDescription(() => Examine_I00_Pennant)
       .AddDescriptionLoc(() => LocDesc_I00_Pennant);

        I00_Monkey = new IFObject(LocRef.In, L24_Treehouse, Handle_I00_Monkey, HandleObj_I00_Monkey)
        .AddNamesG(Sex.male, Article.yes, N_G_Affe)
        .AddNamesE(Sex.male, Article.yes, N_E_Monkey)
        .AddNamesS(Sex.male, Article.yes, N_S_Mono )
        .AddProperties(Property.talkable, Property.catchableP2, Property.tiptarget, Property.beatableP2, Property.soundemitter)
        .AddDescriptionLoc(() => LocDesc_I00_Monkey)
        .AddDescription(() => Examine_I00_Monkey)
        .AddSynNamesG( N_G_Affen)
        .AddContentAt(1)
                .SetDialogPartnerId((TypeID)118)

        .SetController(Do_I00_Monkey);

        I00_Smartwatch = new IFObject(LocRef.At, I00_Monkey, Handle_I00_Smartwatch)
        .AddNamesG(Sex.female, Article.yes, N_G_Smartwatch)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Smartwatch)
        .AddNamesS(Sex.male, Article.yes, N_S_Reloj, A_S_inteligente )
        .AddProperties(Property.takeable, Property.dressableP1, Property.giveable, Property.soundemitter, Property.touchable)
        .AddSynNamesG(N_G_Smart, N_G_Watch, N_G_Uhr)
        .AddSynNamesE(N_E_Smart, N_E_Watch)
        .AddDescription(() => Examine_I00_Smartwatch)
        .AddDescriptionLoc(() => LocDesc_I00_Smartwatch);

        I00_Rake = new IFObject(LocRef.In, I19_Garden_Shed, Handle_I00_Rake)
        .AddNamesG(Sex.male, Article.yes, N_G_Rechen)
        .AddNamesE(Sex.neuter, Article.yes, VN_E_Rake)
        .AddNamesS(Sex.male, Article.yes, N_S_Rastrillo)
        .AddDescription(() => Examine_I00_Rake)
        .AddProperties(Property.takeable, Property.raketool, Property.giveableP2);

        I00_Hip_Flask = new IFObject(LocRef.In, I18_Big_Hole, Handle_I00_Hip_Flask)
        .AddNamesG(Sex.male, Article.yes, A_G_metallen, N_G_Gegenstand)
        .AddNamesE(Sex.neuter, Article.yes, AN_E_Metal, N_E_Item)
        .AddNamesS(Sex.male, Article.yes, N_S_Objeto, P_S_De, N_S_Metal )
        .AddSynNamesG( N_G_Metall, N_G_Rum, N_G_Rumflasche, N_G_Objekt )
        .AddSynNamesE(N_E_Rum, A_E_metallic, N_E_Bottle, N_E_Object)
        .AddSynNamesS(A_S_metalica, P_S_Algo, N_S_Petaca)

        .AddDescription(() => Examine_I00_Metal_Item)
        .AddProperties(Property.takeable, Property.closeableP1, Property.closed, Property.pourableP3, Property.tipable , Property.giveable, Property.showable, Property.drinkfromable, Property.soaktool, Property.giveable);

        //         .AddNamesG(Sex.male, Article.yes, N_G_Flachmann)
        // .AddNamesE(Sex.female, Article.yes, N_E_Hip, N_E_Flask)
        // .AddSynNamesG(N_G_Flasche, N_G_Rum, N_G_Metall, A_G_metallen, N_G_Alkohol)
        // .AddSynNamesE(AN_E_Metal, N_E_Alcohol)
        // .AddDescription(() => Examine_I00_Hip_Flask)


        I00_Rum_Bottle = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Rum_Bottle)
        .AddNamesG(Sex.female, Article.yes, N_G_Flasche)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Bottle)
        .AddNamesS(Sex.female, Article.yes, N_S_Botella, P_S_De, N_S_Ron )
        .AddDescription(() => Examine_I00_Rum_Bottle)
        .AddProperties(Property.takeable, Property.drinkfromable, Property.breakable, Property.giveableP2);


        I00_Rum_Bottle = new IFObject(LocRef.In, I00_Zerotank, Handle_I00_Rum_Bottle)
.AddNamesG(Sex.female, Article.yes, N_G_Flasche)
.AddNamesE(Sex.neuter, Article.yes, N_E_Bottle)
        .AddNamesS(Sex.female, Article.yes, N_S_Botella, P_S_De, N_S_Ron)
.AddDescription(() => Examine_I00_Rum_Bottle)
.AddProperties(Property.takeable, Property.drinkfromable, Property.breakable, Property.giveableP2);


        LUI01_Forest
            .TargetNorth(LUI02_In_Front_Hut)
            .TargetSouth(LUI03_Tree_Stump);

        LUI02_In_Front_Hut
            .TargetSouth(LUI01_Forest);

        LUI03_Tree_Stump
            .TargetNorth(LUI01_Forest);

        L01_Beach
        .TargetNorth(L02_Dunes)
        .TargetWest(L03_Bay)
        .TargetEast(L07_Beach_Ship);

        L02_Dunes.TargetNorthwest(L11_Jungle)
        .TargetNorth(L12_Jungle)
        .TargetNortheast(L13_Jungle)
        .TargetSouth(L01_Beach);

        L03_Bay.TargetEast(L01_Beach)
        .TargetNorthwest(L04_Stone_Path);

        L04_Stone_Path.TargetNortheast(L05_Stone_Path_Cave)
        .TargetSoutheast(L03_Bay);

        L05_Stone_Path_Cave.TargetEast(L06_Cave);
        L05_Stone_Path_Cave.TargetSouthwest(L04_Stone_Path);

        L06_Cave.TargetWest(L05_Stone_Path_Cave);
        L06_Cave.TargetEast(L26_Lair, I06_Oak_Door);

        L07_Beach_Ship.TargetWest(L01_Beach)
        .TargetNorthwest(L36_Small_Hill);

        L08_Ship_Deck.TargetWest(L07_Beach_Ship);
        L08_Ship_Deck.TargetDown(L09_Ship_Below_Deck, I08_Hatch);
        L08_Ship_Deck.TargetEast(L10_Captains_Cabin, I08_Door);

        L09_Ship_Below_Deck.TargetUp(L08_Ship_Deck );

        L10_Captains_Cabin.TargetWest(L08_Ship_Deck, I10_Door);

        L11_Jungle.TargetEast(L12_Jungle)
        .TargetNorthwest(L18_Outside_Pirates_Lair)
        .TargetSoutheast(L02_Dunes);
        // L11_Jungle.TargetNorth(L32_Crevice);

        L12_Jungle.TargetEast(L13_Jungle)
        .TargetWest(L11_Jungle)
        .TargetSouth(L02_Dunes);

        L13_Jungle.TargetNortheast(L14_Jungle_Clearing)
        .TargetWest(L12_Jungle)
        .TargetSouthwest(L02_Dunes);

        L14_Jungle_Clearing.TargetNorthwest(L15_Slope)
        .TargetEast(L23_Shed, I14_Door)
        .TargetSouthwest(L13_Jungle);

        L15_Slope.TargetSoutheast(L14_Jungle_Clearing)
        .TargetUp(L16_Hill);

        L16_Hill.TargetDown(L15_Slope)
        .TargetWest(L17_River)
        .TargetDown(L15_Slope)
        .TargetUp(L20_Lookout);

        L17_River.TargetEast(L16_Hill);

        L18_Outside_Pirates_Lair.TargetSoutheast(L11_Jungle)
        .TargetNorth(L19_Inside_Pirates_Lair);

        L19_Inside_Pirates_Lair.TargetSouth(L18_Outside_Pirates_Lair);

        L20_Lookout.TargetDown(L16_Hill);

        L21_Boat_Shore.TargetNortheast(L03_Bay);

        //L21_Boat_Shore.TargetSouth(L22_Boat_Sea);

        /*
        L21_Boat_Shore.TargetSouth(L22_Boat_Sea);

        L22_Boat_Sea.TargetNorth(L21_Boat_Shore);
        */
        L22_Boat_Sea.TargetNorth(L21_Boat_Shore);
        L22_Boat_Sea.TargetDown(L31_Under_Water);

        L23_Shed.TargetWest(L14_Jungle_Clearing, I23_Door);

        L24_Treehouse.TargetDown(L12_Jungle);

        L26_Lair.TargetWest(L06_Cave, I26_Oak_Door);
        L26_Lair.TargetUp(L27_Shaft);
        L26_Lair.TargetSouth(L14_Jungle_Clearing, I26_Stone_Door);

        L27_Shaft.TargetDown(L26_Lair)
        .TargetUp(L28_Alien_HQ, I27_Door);

        L28_Alien_HQ.TargetDown(L27_Shaft, I28_Door);
        L28_Alien_HQ.TargetNortheast(L30_Chamber);

        L29_UFO.TargetNorth(L07_Beach_Ship);

        L30_Chamber.TargetSouthwest(L28_Alien_HQ);

        L31_Under_Water.TargetUp(L22_Boat_Sea);

        // L32_Crevice.TargetDown(L33_Valley_River);
        L32_Crevice.TargetSouth(L11_Jungle);

        L33_Valley_River.TargetNorth(L38_Valley_Center);

        L34_Valley_Stoneplate.TargetDown(L38_Valley_Center);

        L35_Valley_Geyser.TargetSouth(L38_Valley_Center);
        // L35_Valley_Geyser.TargetUp(L06_Cave);

        L36_Small_Hill.TargetSoutheast(L07_Beach_Ship);

        L38_Valley_Center.TargetNorth(L35_Valley_Geyser);
        L38_Valley_Center.TargetSouth(L33_Valley_River);
        L38_Valley_Center.TargetUp(L34_Valley_Stoneplate);


        // Wir zählen die Nouns ohne Sex
        List<IFWord> sexWords = new();

        foreach( IFWord ifw in GlobalSpecs.CurrentGame!.IFWordsGerman.Values)
        {
            bool unused = true;

            // Kein Noun? Dann kann das weg
            if( ( ( (WordType) ifw.Type ) & WordType.noun) == 0 )
            {
                unused = false;
            }
            else if( ifw.Sex != Sex.none)
            {
                unused = false;
            }
            else
            {
                foreach( IFObject ifo in GlobalSpecs.CurrentGame!.IFObjectList.Values )
                {
                    foreach( IFWord ifw2 in ifo.IFWordsG )
                    {
                        if( ifw2.Id == ifw.Id )
                        {
                            unused = false;
                        }
                    }
                }
            }

            if( unused)
            {
                sexWords.Add(ifw);
            }
        }
        
    }

    // Nutzung im Code:

    /// <summary>Registers Caribbean Nightmare as the game of the framework (BaseIFGame.IFStart creates it).</summary>
    /// <summary>Typed access to the current game (GG.Game is BaseIFGame in the framework).</summary>
    public static IFGame CG => (IFGame)GlobalSpecs.CurrentGame!.Game;

    /// <summary>Savegames / autosave of this game on or off (GameConstants.Game_Has_Savegames).</summary>
    public override bool HasSavegames => GlobalConstants.GameConstants.Game_Has_Savegames;

    public static void Register()
    {
        BaseIFGame.GameFactory = initializer => new IFGame(initializer!);
        BaseIFGame.GameType = typeof(IFGame);
    }

    public void StoryIntro()
    {
        StoryOutput(Intro_01);
        StoryOutput(Intro_02);
        StoryOutput(Chapter_01_Intro);
        DoLocation(null);
        TestDialog(P_Me, Test_Dialog);

    }

    public override void IFIntro()
    {
#if UITEST
        StoryOutput(UI_Intro_01);
        TransferObject(Hero, LUI01_Forest);
        DoLocation(null);
#elif BETATEST
        DoLocation(null);
#else

                StoryOutput(Intro_01);
                StoryOutput(Intro_02);
                StoryOutput(Chapter_01_Intro);
                DoLocation(null);
                TestDialog( P_Me, Test_Dialog);
#endif
        /*
        GlobalSpecs.CurrentGlobalSpecs!.Language = GameCore.Defs.Language.english;
        StoryOutput( I_Knife!.FullName() );
        StoryOutput( I_Knife!.FullName( Gcase.nom_indef));

        GlobalSpecs.CurrentGlobalSpecs!.Language = GameCore.Defs.Language.german;
        StoryOutput(I_Knife!.FullName(Gcase.nom));
        StoryOutput(I_Knife!.FullName(Gcase.akk));
        StoryOutput(I_Knife!.FullName(Gcase.dat));
        StoryOutput(I_Knife!.FullName(Gcase.nom_indef));
        StoryOutput(I_Knife!.FullName(Gcase.akk_indef));
        StoryOutput(I_Knife!.FullName(Gcase.dat_indef));
        GlobalSpecs.CurrentGlobalSpecs!.Language = GameCore.Defs.Language.english;
        */
    }
}
