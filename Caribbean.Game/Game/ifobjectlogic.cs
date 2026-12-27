using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameCore.Defs;
using GameCore;
using GlobalDefines;

using GameCore.Core;

namespace GameCore;

public partial class IFGame : BaseIFGame
{
    public bool Action_Tie_Arrow_String()
    {
        if (I00_String.Location.Id == Hero.Id && I00_Arrow.Location.Id == Hero.Id)
        {

            StoryOutput(Tie_Arrow_String_Success);
            CG.TransferObject(I00_Arrow, I00_Zerotank);
            CG.TransferObject(I00_String, I00_Zerotank);
            CG.TransferObject(I00_Arrow_Cord, Hero);
            GG.SetScoreToken(SC_Arrow_String);
        }
        else
        {
            StoryOutput(Tie_Arrow_String_Fail);

        }
        return true;
    }
    public bool Action_RemoveWaterfall()
    {
        // Introtext beim Betreten von L04

        CG.TransferObject(I04_Cave_Entrance, L04_Stone_Path);

        I04_Stonepath.AddDescription(() => Examine_I04_Stonepath2);
        I04_Waterfall.AddDescription(() => Examine_I04_Waterfall2);
        L04_Stone_Path.AddLocation(() => L04_Stone_Path_Short, () => L04_Stone_Path_Long2);
        L17_River.AddLocation(() => L17_River_Short, () => L17_River_Long2);
        I04_Bay.AddDescription(() => Examine_I04_Bay2);
        I17_Sluice_Gate.AddDescription(() => Examine_I17_Sluice_Gate2);
        I17_Side_Arm.AddDescription(() => Examine_I17_Side_Arm2);
        I17_Hole.AddDescription(() => Examine_I17_Hole2);
        I17_Bay.AddDescription(() => Examine_I17_Bay2);
        I17_River.AddDescription(() => Examine_I17_River2);
        I17_Waterfall.AddDescription(() => Examine_I17_Waterfall2);
        I17_Waterfall.IsFillItemP1 = false;
        I17_Waterfall.IsFillItemP2 = false;
        I17_Waterfall.IsFillItem = false;
        ST_Waterfall_Removed.Val = 1;
        I04_Waterfall.SetMCInvis();
        GG.SetScoreToken( SC_Waterfall_Redirected );

        I17_Side_Arm.IFWordsE = new();
        I17_Side_Arm.IFWordsG = new();
        I17_Side_Arm.IFWordsS = new();

        I17_Side_Arm.AddNamesG(Sex.male, Article.yes, A_G_wasserfuehrend, N_G_Seitenarm)
        .AddNamesE(Sex.male, Article.yes, A_E_water_bearing, N_E_Side, N_E_Arm)
        .AddNamesS(Sex.male, Article.yes, N_S_Brazo, P_S_De, N_S_Rio, P_S_Con, N_S_Agua);

        L05_Stone_Path_Cave.GetLocation().Accessible = true;
        L06_Cave.GetLocation().Accessible = true;

        return true;

    }

    public bool Handle_I_Knife(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take!.Id)
        {
            StoryOutput(Take_Knife_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I_CL_Shelf(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take!.Id)
        {
            StoryOutput(Take_Shelf_Failed);
            handled = true;
        }

        return (handled);
    }

    /*
    bool Handle_Candle(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id )
        {
            StoryOutput("Vorsichtig löst du die Kerze aus dem Kandelaber.");
            SetScoreToken( Candle_Taken);
        }
        return handled;
    }
    */
    public enum ManualDial
    {
        start = 0,
        main = 100,
        main_if = 200,
        main_this_game = 300,
        main_mc = 400,
        main_input = 500,
        main_orders = 600,
        main_close = 700,
        orders = 800,
        orders_advanced_items = 900,
        orders_items = 1000,
        orders_movement = 1100,
        orders_persons = 1200,
        orders_specials = 1300,

           
    }

    public bool Talk_Manual(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)ManualDial.start;

        ifd.CurrentId = (ID)(int)(ManualDial.start);
        ifd.Add(DrBrownDial.start, Manual_Start, ManualDial.main );

        ifd.StartChoice(ManualDial.main, Manual_Headline);
        ifd.AddChoice(Manual_Topic_IF, ManualDial.main_if, State.fix);
        ifd.AddChoice(Manual_Topic_This_Game, ManualDial.main_this_game, State.fix);
        ifd.AddChoice(Manual_Topic_MC, ManualDial.main_mc, State.fix);
        ifd.AddChoice(Manual_Topic_Input, ManualDial.main_input, State.fix);
        ifd.AddChoice(Manual_Topic_Orders, ManualDial.orders, State.fix);
        ifd.AddChoice(Manual_Topic_Close, ManualDial.main_close, State.fix);
        ifd.EndChoice();

        ifd.Add(ManualDial.main_if, Manual_Topic_IF2, ManualDial.main);

        ifd.Add(ManualDial.main_this_game, Manual_Topic_This_Game2, ManualDial.main);

        ifd.Add(ManualDial.main_mc, Manual_Topic_MC2, ManualDial.main);

        ifd.Add(ManualDial.main_input, Manual_Topic_Input2, ManualDial.main);

        ifd.Add(ManualDial.main_orders, Manual_Topic_Orders_Headline, ManualDial.orders);

        ifd.StartChoice(ManualDial.orders, Manual_Topic_Orders_Headline);
        ifd.AddChoice(Manual_Topic_Orders_Items, ManualDial.orders_items, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Persons, ManualDial.orders_persons, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Advanced_Items, ManualDial.orders_advanced_items, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Movement, ManualDial.orders_movement, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Specials, ManualDial.orders_specials, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Back, ManualDial.main, State.fix);
        ifd.EndChoice();

        ifd.Add(ManualDial.orders_items, Manual_Topic_Orders_Items2 );
        ifd.Add(Manual_Topic_Orders_Items3);
        ifd.Add(Manual_Topic_Orders_Items4);
        ifd.Add(Manual_Topic_Orders_Items5);
        ifd.Add(Manual_Topic_Orders_Items6);
        ifd.Add(Manual_Topic_Orders_Items7);
        ifd.Add(Manual_Topic_Orders_Items8);
        ifd.Add(Manual_Topic_Orders_Items9);
        ifd.Add(Manual_Topic_Orders_Items10);
        ifd.Add(Manual_Topic_Orders_Items11);
        ifd.Add(Manual_Topic_Orders_Items12);
        ifd.Add(Manual_Topic_Orders_Items13, ManualDial.orders);

        ifd.Add(ManualDial.orders_persons, Manual_Topic_Orders_Persons2);
        ifd.Add(Manual_Topic_Orders_Persons3);
        ifd.Add(Manual_Topic_Orders_Persons4);
        ifd.Add(Manual_Topic_Orders_Persons5);
        ifd.Add(Manual_Topic_Orders_Persons6, ManualDial.orders);

        ifd.Add(ManualDial.orders_advanced_items, Manual_Topic_Orders_Advanced_Items2);
        ifd.Add(Manual_Topic_Orders_Advanced_Items3);
        ifd.Add(Manual_Topic_Orders_Advanced_Items4, ManualDial.orders);

        ifd.Add(ManualDial.orders_movement, Manual_Topic_Orders_Movement2);
        ifd.Add(Manual_Topic_Orders_Movement3);
        ifd.Add(Manual_Topic_Orders_Movement4);
        ifd.Add(Manual_Topic_Orders_Movement5, ManualDial.orders);

        ifd.Add(ManualDial.orders_specials, Manual_Topic_Orders_Specials2 );
        ifd.Add(Manual_Topic_Orders_Specials3);
        ifd.Add(Manual_Topic_Orders_Specials4);
        ifd.Add(Manual_Topic_Orders_Specials5);
        ifd.Add(Manual_Topic_Orders_Specials6);
        ifd.Add(Manual_Topic_Orders_Specials7);
        ifd.Add(Manual_Topic_Orders_Specials8);
        ifd.Add(Manual_Topic_Orders_Specials9, ManualDial.orders);

        ifd.Add(ManualDial.main_close, Manual_Topic_Close2);
        ifd.End();


        return true;
    }

    public enum DrBrownDial
    {
        start = 0,
        main = 100,
        main_brown = 200,
        main_island = 300,
        main_insects = 400,
        main_bow = 500,
        main_tin_bowl = 600,
        main_end = 700,
        main_pulser = 800,
        main_smoke = 900,
        main_doing = 1000,
        main_insects_start = 1100,
        main_tin_bowl_start = 1200,
        main_bow_start = 1300,
        main_smoke_start = 1400,
        main_pulser_start = 1500,
        main_book = 1600,
        main_book_start = 1700,
        main_lighter_start = 1800,
        main_lighter = 1900,
        main_boa = 2000,
        main_boa_start = 2100,


    }

    public bool Setup_Dr_Brown(ID id)
    {
        if (ST_Examine_Insects.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_insects_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_insects_start))?.SetActive(Active.On);
        }
        if (ST_Try_Take_Bow.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_bow_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_bow_start))?.SetActive(Active.On);
        }
        if (ST_Tin_Bowl_Taken.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_tin_bowl_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_tin_bowl_start))?.SetActive(Active.On);
        }
        if (I00_Book.Location.Id == Hero.Id)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_book_start))?.SetActive(Active.On);
        }

        if (I12_Anaconda.Location.Id == L12_Jungle.Id)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_boa_start))?.SetActive(Active.On);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_boa_start))?.SetActive(Active.Off);
        }

        if(IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_pulser_start)).GetActive() == Active.Outdated && I00_Pulser.Location.Id == L20_Lookout.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_pulser_start)).SetActive(Active.On);
        }
        if (IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_bow_start)).GetActive() == Active.Outdated && I00_Book.Location.Id != I00_Zerotank2.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_bow_start)).SetActive(Active.On);
        }

        // Wenn der Pulser gefunden wurde, kann der fixe Pulser-Choice endlich abgeschaltet werden
        if( I00_Pulser.Location.Id != I20_Lookout.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_pulser_start)).SetActive(Active.Off);
            
        }

        return true;
    }
    public bool Setup_Dr_Brown_Smoke(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_smoke_start))?.SetActive(Active.On);
        return true;
    }

    public bool Setup_Dr_Brown_Pulser(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_pulser_start))?.SetActive(Active.On);
        IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_lighter_start))?.SetActive(Active.On);
        return true;
    }
    public bool Setup_Dr_Brown_Pulser_Know(ID id)
    {
        if (ST_Pulser_Know.Val == 0)
            ST_Pulser_Know.Val = 1;
        else if (ST_Pulser_Know.Val == 12)
        {
            ST_Pulser_Know.Val = 13;

        }
        return true;
    }
    public bool Setup_Pulser(ID id)
    {
        if (ST_Pulser_Know.Val == 13)
        {
            StoryOutput(Hint_Brown_Pulser);
            ST_Pulser_Know.Val = 14;
        }
        else if (ST_Pulser_Know.Val == 1)
        {
            StoryOutput(Hint_Brown_Pulser_Door);
            ST_Pulser_Know.Val = 2;

        }
        if( ST_Brown_Know.Val == 0 )
        {
            ST_Brown_Know.Val = 1;

            I23_Dr_Brown.IFWordsE = new();
            I23_Dr_Brown.IFWordsG = new();
            I23_Dr_Brown.IFWordsS = new();

            I23_Dr_Brown.AddNamesG(Sex.male, Article.none, N_G_Dr2, N_G_Brown)
            .AddNamesE(Sex.male, Article.none, N_E_Dr2, N_E_Brown)
            .AddNamesS(Sex.male, Article.yes, N_S_Dr, N_S_Brown)
            .AddSynNamesG(N_G_Doktor, N_G_Mann, A_G_verwirrt, N_G_Doc, N_G_Dr )
            .AddSynNamesE(N_E_Doctor, N_E_Man, A_E_confused, N_E_Doc, VN_E_Dr )
            .AddSynNamesS(N_S_Doctor, N_S_Hombre, A_S_confundida, N_S_Doc, N_S_Dr2)
            .AddDescriptionLoc(() => LocDesc_I23_Dr_Brown)
            .AddDescription(() => Examine_I23_Dr_Brown);

            I00_Tin_Bowl.AddDescription( () => Examine_I00_Tin_Bowl);
        }
        return true;
    }
    public bool Setup_Dr_Brown_Lighter(ID id)
    {
        CG.TransferObject(I00_Lighter, Hero);
        GG.SetScoreToken( SC_Ligher_Received);
        return true;
    }
    public bool Setup_Dr_Brown_Book(ID id)
    {
        CG.TransferObject(I00_Book, I00_Zerotank2);
        ST_Vegetarian_Book.Val = 1;
        GG.SetScoreToken(SC_Veggie_Book_Given);
        IFDCurrent.FindIdEntry((ID)(int)(DrBrownDial.main_bow_start))?.SetActive(Active.Outdated);

        return true;
    }

    public bool Setup_Dr_Brown_Bow(ID id)
    {
        ST_Brown_Bow_Know.Val = 1;
        return true;
    }
    public bool Talk_Dr_Brown(IFDialog ifd, bool flag)
    {
        try
        {
            ifd.entryIx = (int)DrBrownDial.start;

            ifd.CurrentId = (ID)(int)(DrBrownDial.start);
            ifd.Add(DrBrownDial.start, Dial_Dr_Brown_Start, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown);

            ifd.StartChoice(DrBrownDial.main, Dial_Dr_Brown_Start);
            ifd.AddChoice(Dial_Dr_Brown_Brown_01, DrBrownDial.main_brown, P_Me!.Id, "say");
            ifd.AddChoice(Dial_Dr_Brown_Doing_01, DrBrownDial.main_doing, P_Me!.Id, "say");
            ifd.AddChoice(Dial_Dr_Brown_Island_01, DrBrownDial.main_island, P_Me!.Id, "say");
            ifd.AddChoice(DrBrownDial.main_insects_start, Dial_Dr_Brown_Insects_01, DrBrownDial.main_insects, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_bow_start, Dial_Dr_Brown_Bow_01, DrBrownDial.main_bow, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_tin_bowl_start, Dial_Dr_Brown_Tin_Bowl_01, DrBrownDial.main_tin_bowl, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_smoke_start, Dial_Dr_Brown_Smoke_01, DrBrownDial.main_smoke, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_pulser_start, Dial_Dr_Brown_Pulser_01, DrBrownDial.main_pulser, P_Me!.Id, "say", State.fix, Active.Off);
            ifd.AddChoice(DrBrownDial.main_book_start, Dial_Dr_Brown_Book_01, DrBrownDial.main_book, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_lighter_start, Dial_Dr_Brown_Lighter_01, DrBrownDial.main_lighter, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(DrBrownDial.main_boa_start, Dial_Dr_Brown_Boa_01, DrBrownDial.main_boa, P_Me!.Id, "say", Active.Off);
            ifd.AddChoice(Dial_Dr_Brown_End_01, DrBrownDial.main_end, P_Me!.Id, "say", State.fix);
            ifd.EndChoice();

            ifd.Add(DrBrownDial.main_brown, Dial_Dr_Brown_Brown_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Brown_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Brown_04, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Brown_05, DrBrownDial.main, P_Me!.Id, "say");

            ifd.Add(DrBrownDial.main_insects, Dial_Dr_Brown_Insects_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Insects_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Insects_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");

            ifd.Add(DrBrownDial.main_smoke, Dial_Dr_Brown_Smoke_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Smoke_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Smoke_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");

            ifd.Add(DrBrownDial.main_book, Dial_Dr_Brown_Book_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Book_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Book_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Book);

            ifd.Add(DrBrownDial.main_doing, Dial_Dr_Brown_Doing_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Doing_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Doing_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Smoke);

            ifd.Add(DrBrownDial.main_island, Dial_Dr_Brown_Island_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Island_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Island_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Pulser);

            ifd.Add(DrBrownDial.main_pulser, Dial_Dr_Brown_Pulser_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Pulser_03, P_Me.Id, "say");
            ifd.Add(Dial_Dr_Brown_Pulser_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Pulser_Know);

            ifd.Add(DrBrownDial.main_bow, Dial_Dr_Brown_Bow_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Bow_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Bow_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Bow);

            ifd.Add(DrBrownDial.main_boa, Dial_Dr_Brown_Boa_02, I23_Dr_Brown.Id, "say");
            ifd.Add(Dial_Dr_Brown_Boa_03, P_Me!.Id, "say");
            ifd.Add(Dial_Dr_Brown_Boa_04, DrBrownDial.main, I23_Dr_Brown.Id, "say");

            ifd.Add(DrBrownDial.main_lighter, Dial_Dr_Brown_Lighter_02, DrBrownDial.main, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Dr_Brown_Lighter);

            ifd.Add(DrBrownDial.main_tin_bowl, Dial_Dr_Brown_Tin_Bowl_02, DrBrownDial.main, I23_Dr_Brown.Id, "say");

            ifd.Add(DrBrownDial.main_end, Dial_Dr_Brown_End_02, I23_Dr_Brown.Id, "say");
            ifd.SetCallback(Setup_Pulser);
            ifd.End();

            /*
            ifd.AddChoice("Niemals!", TDial.path_no, P_Me!.Id, "say", State.fix);
            ifd.AddChoice("Ich benötige mehr Informationen über die Vergänglichkeit allen Seins, um eine solche weitreichende Entscheidung treffen zu können", TDial.path_more, P_Me!.Id, "say", State.once);
            ifd.AddChoice(TDial.path_extra_info, "Extrainfo", TDial.path_more_plus, P_Me!.Id, "say", Active.Off);
            ifd.Add(TDial.path_yes, "Ok, dann höre doch einfach auf, du Sau", P_Paul!.Id, "say");
            ifd.SetCallback(Quit_Game);
            ifd.End();
            ifd.Add(TDial.path_no, "Ok, nochmal Glück gehabt!", P_Paul!.Id, "say");
            ifd.End();
            */
        }
        catch // ( Exception ex)
        {

        }
        return true;
    }

    public bool Setup_Parotti(ID id)
    {
        if (ST_Door_Password_Try.Val == 1 )
            ST_Door_Password_Try.Val = 2;

        ST_Door_Password_Request.Val = 1;

        if (I00_Coconut.Location.Id == Hero.Id && ST_Door_Password_Try.Val > 0 && ST_Door_Password.Val < 1 && ST_Parrot_Talk.Val >= 2 )
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_coconut_start))?.SetActive(Active.On);
        else
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_coconut_start))?.SetActive(Active.Off);

        if (I00_Golden_Trumpet.Location.Id == Hero.Id && ST_Door_Password_Try.Val > 0 && ST_Door_Password.Val < 1 && ST_Parrot_Talk.Val >= 2)
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_trumpet_start))?.SetActive(Active.On);
        else
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_trumpet_start))?.SetActive(Active.Off);


        if (I00_Parotti.Location.Id == Hero.Id)
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_ok_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_jacket_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_hat_start))?.SetActive(Active.Off);

        }
        else if (I00_Jacket.Location.Id != Hero.Id || I00_Jacket.IsDressed == false)
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_ok_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_jacket_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_hat_start))?.SetActive(Active.Off);

        }
        else if (I00_Hat.Location.Id != Hero.Id || I00_Hat.IsDressed == false)
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_ok_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_jacket_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_hat_start))?.SetActive(Active.On);

        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_ok_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_jacket_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_join_no_hat_start))?.SetActive(Active.Off);

        }

        if (Hero.Location.Id == L08_Ship_Deck.Id && I00_Pennant.Location.Id == I08_Mast.Id && I00_Parotti.Location.Id == Hero.Id && ST_Pennant_Know.Val > 0 )
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_pennant_start))?.SetActive(Active.On);

        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_pennant_start))?.SetActive(Active.Off);

        }


        if( ST_Poetry_Puzzle.Val == 1 )
        {
            if( ST_Poetry_Sentence4.Val == 0 )
            {
                if( ST_Poetry_Sentence1.Val > 0 && ST_Poetry_Sentence2.Val > 0 && ST_Poetry_Sentence3.Val > 0 )
                {
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v2_start))?.SetActive(Active.On);
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v1_start))?.SetActive(Active.Off);

                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_01_start))?.SetActive(Active.On);
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_02_start))?.SetActive(Active.On);
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_03_start))?.SetActive(Active.On);
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_04_start))?.SetActive(Active.On);


                }
                else
                {
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v2_start))?.SetActive(Active.Off);
                    IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v1_start))?.SetActive(Active.On);

                }
            }
            // Dieser Fall sollte eigentlich nicht auftreten, denn wenn man alle 4 Sätze hat, schaltet ST_Poetry_Puzzle.Val auf 2
            else
            {

            }
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v2_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_poetry_v1_start))?.SetActive(Active.Off);

        }

        return true;
    }

    public bool ParottiDial_CaptainArias(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_arien_start))?.SetActive(Active.On);
        IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.main_captain_start))?.SetActive(Active.On);
        ST_Parrot_Talk.Val = 1;
        return true;
    }
    public bool ParottiDial_CaptainArias2(ID id)
    {
        ST_Curtz_Know_Parrot.Val = 1;
        ST_Curtz_Info.Val = 1;
        return true;
    }
    public bool ParottiDial_Word1(ID id)
    {
        if (ST_Word1.Val == 0)
            ST_Word1.Val = 1;
        return true;
    }
    public bool ParottiDial_Word2(ID id)
    {
        if (ST_Word2.Val == 0)
            ST_Word2.Val = 1;
        return true;
    }
    public bool ParottiDial_Word_All(ID id)
    {
        if( ST_Parrot_Talk.Val < 2 )
        {
            StoryOutput(Parrot_Unknown);

        }

        if( ST_Curtz_Info.Val == 1 )
        {
            if (ST_Curtz_Know.Val == 0)
            {
                StoryOutput(Curtz_Info_Not_Know);
            }
            else
            {
                StoryOutput(Curtz_Info_Know);

            }
            ST_Curtz_Info.Val = 2;
        }

        if (ST_Word1.Val == 1 && ST_Word2.Val == 1 && ST_Door_Password.Val == 0 && ST_Door_Password_Request.Val > 0 )
        {
            ST_Door_Password.Val = 1;
            StoryOutput(Parrot_Password);
            GG.SetScoreToken(SC_Password_Found);
        }
        GG.SetScoreToken(SC_Parrot_Info);
        return true;
    }
    public bool ParottiDial_Join(ID id)
    {
        StoryOutput(Parrot_Join);
        CG.TransferObject(I00_Parotti, Hero);
        I00_Parotti.SetBackground(false);
        I24_Perch.AddDescription( () => Examine_I24_Perch2);
        I24_Perch.AddDescriptionLoc( () => LocDesc_I24_Perch2);
        I00_Parotti.ResetDescriptionLoc();
        GG.SetScoreToken(SC_Parotti_Friends);
        return true;
    }
    public bool ParottiDial_Pennant(ID id)
    {
        StoryOutput(Parrot_Pennant);
        CG.TransferObject(I00_Pennant, Hero);
        I00_Pennant.ResetDescriptionLoc();
        I00_Pennant.AddProperties(Property.readable);
        I00_Pennant.AddDescription(() =>  Examine_I00_Pennant2);
        GG.SetScoreToken(SC_Pennant_Received);


        return true;
    }
    public bool ParottiDial_Try_Take(ID id)
    {
        ST_Parotti_Try_Take.Val = 1;

        return true;
    }

    public bool Treasure_Confirmed(ID id)
    {
        ST_Poetry_Sentence4.Val = 1;
        GG.SetScoreToken(SC_Found_Sentence4);

        return true;
    }
    public bool Check_Final_Answer(ID id)
    {
        int ctSelectedAnswers = 0;
        if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_01_start))?.GetActive() == Active.Outdated)
            ctSelectedAnswers++;
        if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_02_start))?.GetActive() == Active.Outdated)
            ctSelectedAnswers++;
        if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_03_start))?.GetActive() == Active.Outdated)
            ctSelectedAnswers++;
        if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_04_start))?.GetActive() == Active.Outdated)
            ctSelectedAnswers++;

        // Wenn nur noch eine Antwort vorhanden ist, wird diese gegen die Final-Antwort ausgetauscht

        if(ctSelectedAnswers == 3)
        {
            if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_01_start))?.GetActive() == Active.On)
            {
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_01_start))?.SetActive(Active.Outdated);
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_01_start_final))?.SetActive(Active.On);

            }

            if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_02_start))?.GetActive() == Active.On)
            {
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_02_start))?.SetActive(Active.Outdated);
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_02_start_final))?.SetActive(Active.On);

            }
            if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_03_start))?.GetActive() == Active.On)
            {
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_03_start))?.SetActive(Active.Outdated);
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_03_start_final))?.SetActive(Active.On);

            }
            if (IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_04_start))?.GetActive() == Active.On)
            {
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_04_start))?.SetActive(Active.Outdated);
                IFDCurrent.FindIdEntry((ID)(int)(ParottiDial.guess_04_start_final))?.SetActive(Active.On);

            }

        }

        return true;
    }

    public enum ParottiDial
    {
        start = 0,
        main = 100,
        main_parotti = 200,
        main_captain = 300,
        main_island = 400,
        main_end = 500,
        main_arien = 600,
        main_arien_start = 700,
        main_captain_start = 800,
        main_coconut_start = 900,
        main_coconut = 1000,
        main_trumpet_start = 1100,
        main_trumpet = 1200,
        main_join_no_jacket = 1300,
        main_join_no_jacket_start = 1400,
        main_join_no_hat = 1500,
        main_join_no_hat_start = 1600,
        main_join_ok = 1700,
        main_join_ok_start = 1800,
        main_pennant_start = 1900,
        main_pennant = 2000,
        main_poetry_v1_start = 2100,
        main_poetry_v1 = 2200,
        main_poetry_v2_start = 2300,
        main_poetry_v2 = 2400,
        guess = 2500,
        guess_01_start = 2600,
        guess_02_start = 2700,
        guess_03_start = 2800,
        guess_04_start = 2900,
        guess_01_start_final = 3000,
        guess_02_start_final = 3100,
        guess_03_start_final = 3200,
        guess_04_start_final = 3300,
        guess_01 = 3400,
        guess_02 = 3500,
        guess_03 = 3600,
        guess_04 = 3700,
        guess_01_final = 3800,
        guess_02_final = 3900,
        guess_03_final = 4000,
        guess_04_final = 4100,

    }

    public bool Talk_Parotti(IFDialog ifd, bool flag)
    {

        ifd.entryIx = (int)ParottiDial.start;

        ifd.CurrentId = (ID)(int)(ParottiDial.start);
        ifd.Add(ParottiDial.start, Dial_Parotti_Start, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Setup_Parotti);

        ifd.StartChoice(ParottiDial.main, Dial_Parotti_Start);
        ifd.AddChoice(Dial_Parotti_Parotti_01, ParottiDial.main_parotti, P_Me!.Id, "say");
        ifd.AddChoice(ParottiDial.main_captain_start, Dial_Parotti_Captain_01, ParottiDial.main_captain, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Parotti_Island_01, ParottiDial.main_island, P_Me!.Id, "say");
        ifd.AddChoice(ParottiDial.main_arien_start, Dial_Parotti_Arias_01, ParottiDial.main_arien, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_coconut_start, Dial_Parotti_Coconut_01, ParottiDial.main_coconut, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_trumpet_start, Dial_Parotti_Trumpet_01, ParottiDial.main_trumpet, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_join_no_jacket_start, Dial_Parotti_No_Jacket_01, ParottiDial.main_join_no_jacket, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_join_no_hat_start, Dial_Parotti_No_Hat_01, ParottiDial.main_join_no_hat, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_join_ok_start, Dial_Parotti_Ok_01, ParottiDial.main_join_ok, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_pennant_start, Dial_Parotti_Pennant_01, ParottiDial.main_pennant, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.main_poetry_v1_start, Dial_Parotti_Poetry_01, ParottiDial.main_poetry_v1, P_Me!.Id, "say", Active.Off);
        // Diese Zeile bleibt solange drin, bis das Dialogrätsel komplett aufgebaut ist
        ifd.AddChoice(ParottiDial.main_poetry_v2_start, Dial_Parotti_Poetry_v2_01, ParottiDial.main_poetry_v2, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Parotti_End_01, ParottiDial.main_end, P_Me!.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(ParottiDial.main_parotti, Dial_Parotti_Parotti_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Parotti_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Parotti_04, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_CaptainArias);

        ifd.Add(ParottiDial.main_captain, Dial_Parotti_Captain_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Captain_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Captain_04, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_CaptainArias2);

        ifd.Add(ParottiDial.main_island, Dial_Parotti_Island_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Island_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Island_04, ParottiDial.main, I00_Parotti.Id, "squawk");

        ifd.Add(ParottiDial.main_arien, Dial_Parotti_Arias_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Arias_03, ParottiDial.main, P_Me!.Id, "say");

        ifd.Add(ParottiDial.main_coconut, Dial_Parotti_Coconut_02, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_Word1);

        ifd.Add(ParottiDial.main_trumpet, Dial_Parotti_Trumpet_02, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_Word2);

        ifd.Add(ParottiDial.main_join_no_hat, Dial_Parotti_No_Hat_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_No_Hat_03, ParottiDial.main, P_Me!.Id, "say");
        ifd.SetCallback(ParottiDial_Try_Take);

        ifd.Add(ParottiDial.main_join_no_jacket, Dial_Parotti_No_Jacket_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_No_Jacket_03, ParottiDial.main, P_Me!.Id, "say");
        ifd.SetCallback(ParottiDial_Try_Take );

        ifd.Add(ParottiDial.main_join_ok, Dial_Parotti_Ok_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Ok_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Ok_04, ParottiDial.main, I00_Parotti.Id, "say");
        ifd.SetCallback(ParottiDial_Join);

        ifd.Add(ParottiDial.main_poetry_v1, Dial_Parotti_Poetry_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Poetry_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Poetry_04, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Poetry_05, ParottiDial.main, P_Me.Id, "say");

        ifd.Add(ParottiDial.main_poetry_v2, Dial_Parotti_Poetry_v2_02, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Poetry_v2_03, P_Me!.Id, "say");
        ifd.Add(Dial_Parotti_Poetry_v2_04, I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Poetry_Guess_Start, ParottiDial.guess, P_Me.Id, "say");

        ifd.Add(ParottiDial.main_pennant, Dial_Parotti_Pennant_02, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_Pennant);

        ifd.StartChoice(ParottiDial.guess, Dial_Parotti_Poetry_Guess_Start);
        ifd.AddChoice(ParottiDial.guess_01_start, Dial_Parotti_Poetry_Guess01_01, ParottiDial.guess_01, P_Me!.Id, "say");
        ifd.AddChoice(ParottiDial.guess_02_start, Dial_Parotti_Poetry_Guess02_01, ParottiDial.guess_02, P_Me!.Id, "say");
        ifd.AddChoice(ParottiDial.guess_03_start, Dial_Parotti_Poetry_Guess03_01, ParottiDial.guess_03, P_Me!.Id, "say");
        ifd.AddChoice(ParottiDial.guess_04_start, Dial_Parotti_Poetry_Guess04_01, ParottiDial.guess_04, P_Me!.Id, "say");

        ifd.AddChoice(ParottiDial.guess_01_start_final, Dial_Parotti_Poetry_Guess01_01, ParottiDial.guess_01_final, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.guess_02_start_final, Dial_Parotti_Poetry_Guess02_01, ParottiDial.guess_01_final, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.guess_03_start_final, Dial_Parotti_Poetry_Guess03_01, ParottiDial.guess_01_final, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(ParottiDial.guess_04_start_final, Dial_Parotti_Poetry_Guess04_01, ParottiDial.guess_01_final, P_Me!.Id, "say", Active.Off);
        ifd.EndChoice();

        ifd.Add(ParottiDial.guess_01, Dial_Parotti_Poetry_Guess01_02, ParottiDial.guess, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Check_Final_Answer);

        ifd.Add(ParottiDial.guess_02, Dial_Parotti_Poetry_Guess02_02, ParottiDial.guess, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Check_Final_Answer);

        ifd.Add(ParottiDial.guess_03, Dial_Parotti_Poetry_Guess03_02, ParottiDial.guess, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Check_Final_Answer);

        ifd.Add(ParottiDial.guess_04, Dial_Parotti_Poetry_Guess04_02, ParottiDial.guess, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Check_Final_Answer);

        ifd.Add(ParottiDial.guess_01_final, Dial_Parotti_Poetry_Finale_01,  I00_Parotti.Id, "squawk");
        ifd.Add(Dial_Parotti_Poetry_Finale_02, P_Me.Id, "say");
        ifd.Add(Dial_Parotti_Poetry_Finale_03, ParottiDial.main, I00_Parotti.Id, "squawk");
        ifd.SetCallback(Treasure_Confirmed);

        ifd.Add(ParottiDial.main_end, Dial_Parotti_End_02, I00_Parotti.Id, "squawk");
        ifd.SetCallback(ParottiDial_Word_All);
        ifd.End();


        return true;
    }

    public enum DPirate06Dial
    {
        start = 0,
        main = 100,
        main_pirate = 200,
        main_know = 300,
        main_know_start = 400,
        main_not_know = 500,
        main_not_know_start = 600,
        main_end = 700,
    }

    public bool Setup_DPirate06(ID id)
    {
        ST_Door_Password_Try.Val = 1;
        if (ST_Door_Password.Val == 1)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DPirate06Dial.main_know_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(DPirate06Dial.main_not_know_start))?.SetActive(Active.Off);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(DPirate06Dial.main_know_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(DPirate06Dial.main_not_know_start))?.SetActive(Active.On);
        }
        return true;
    }

    public bool Return_DPirate06(ID id)
    {
        StoryOutput(Knock_I06_Oak_Door_Pirate_Disappears);
        CG.TransferObject(I00_Dynamic_Ghostpirate, L26_Lair);
        I00_Dynamic_Ghostpirate.SetBackground(true);
        I00_Dynamic_Ghostpirate.ResetDescriptionLoc();
        return true;
    }
    public bool Return_DPirate06_Ok(ID id)
    {
        StoryOutput(Knock_I06_Oak_Door_Pirate_Disappears);
        CG.TransferObject(I00_Dynamic_Ghostpirate, L26_Lair);
        I00_Dynamic_Ghostpirate.SetBackground(true);
        I00_Dynamic_Ghostpirate.ResetDescriptionLoc();
        ST_Door_Password.Val = 2;
        GG.SetScoreToken(SC_Password_Used);
        L26_Lair.GetLocation().Accessible = true;
        L27_Shaft.GetLocation().Accessible = true;

        return true;
    }

    public bool Talk_Dynamic_Ghostpirate(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)DPirate06Dial.start;

        ifd.CurrentId = (ID)(int)(DPirate06Dial.start);
        ifd.Add(DPirate06Dial.start, Dial_DPirate06_Start, DPirate06Dial.main, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.SetCallback(Setup_DPirate06);

        ifd.StartChoice(DPirate06Dial.main, Dial_DPirate06_Start);
        ifd.AddChoice(Dial_DPirate06_Pirate_01, DPirate06Dial.main_pirate, P_Me!.Id, "say", State.fix);
        ifd.AddChoice(DPirate06Dial.main_know_start, Dial_DPirate06_Know_01, DPirate06Dial.main_know, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(DPirate06Dial.main_not_know_start, Dial_DPirate06_Not_Know_01, DPirate06Dial.main_not_know, P_Me!.Id, "say", Active.Off);
        ifd.AddChoice(Dial_DPirate06_End_01, DPirate06Dial.main_end, P_Me!.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(DPirate06Dial.main_pirate, Dial_DPirate06_Pirate_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_DPirate06_Pirate_03, P_Me!.Id, "say");
        ifd.Add(Dial_DPirate06_Pirate_04, DPirate06Dial.main, I00_Dynamic_Ghostpirate.Id, "say");

        ifd.Add(DPirate06Dial.main_know, Dial_DPirate06_Know_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.SetCallback(Return_DPirate06_Ok);
        ifd.End();

        ifd.Add(DPirate06Dial.main_not_know, Dial_DPirate06_Not_Know_02, DPirate06Dial.main, I00_Dynamic_Ghostpirate.Id, "say");

        ifd.Add(DPirate06Dial.main_end, Dial_DPirate06_End_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.SetCallback(Return_DPirate06);
        ifd.End();


        return true;
    }

    public bool Setup_Diary(ID id)
    {
        if (ST_Parrot_Talk.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_parrot_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_parrot_start))?.SetActive(Active.On);
        }

        if (L19_Inside_Pirates_Lair.LocationProp.Visited && IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_zombie_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_zombie_start))?.SetActive(Active.On);
        }

        if (L23_Shed.LocationProp.Visited && IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_brown_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_brown_start))?.SetActive(Active.On);
        }
        if ( ( ST_Try_Stoneplate.Val > 0 || ST_Poetry_Puzzle.Val > 0 ) && IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_treasure_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_treasure_start))?.SetActive(Active.On);
        }
        if ((ST_Read_Book.Val > 0 ) && IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_pater_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_pater_start))?.SetActive(Active.On);
        }



        return true;
    }
    public bool Diary_Parrot(ID id)
    {
        ST_Parrot_Talk.Val = 2;

        return true;
    }
    public bool Diary_Captain_Know(ID id)
    {
        StoryOutput(Curtz_Remember);
        ST_Curtz_Know.Val = 1;
        return true;
    }
    public bool Diary_Captain(ID id)
    {
        /*
        if( IFDCurrent.FindIdEntry((ID)(int)(DiaryDial.main_captain_start))?.GetActive() == Active.Outdated && ST_Curtz_Know.Val == 0 )
        {
            StoryOutput(Curtz_Remember);
            ST_Curtz_Know.Val = 1;
        }
        */

        if (ST_Parrot_Talk.Val >= 2 && SC_Diary_Parrot.Active == false)
        {
            GG.SetScoreToken(SC_Diary_Parrot);
        }

        return true;
    }
    public enum DiaryDial
    {
        start = 0,
        instant_end = 0,
        main = 100,
        main_captain = 200,
        main_ship = 300,
        main_parrot = 400,
        main_parrot_start = 500,
        main_captain_start = 600,
        main_end = 700,
        main_zombie_start = 800,
        main_zombie = 900,
        main_brown_start = 1000,
        main_brown = 1100,
        main_treasure = 1200,
        main_treasure_start = 1300,
        main_other = 1400,
        main_other_start = 1500,
        main_pater_start = 1600,
        main_pater = 1700
    }
    public bool Talk_Diary(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)DiaryDial.start;

        ifd.CurrentId = (ID)(int)(DiaryDial.start);
        ifd.Add(DiaryDial.start, Dial_Diary_Start, DiaryDial.main, P_Me.Id, "mumble");
        ifd.SetCallback(Setup_Diary);

        ifd.StartChoice(DiaryDial.main, Dial_Diary_Start);
        ifd.AddChoice(DiaryDial.main_captain_start, Dial_Diary_Captain_01, DiaryDial.main_captain, P_Me.Id, "mumble", State.fix);
        ifd.AddChoice(Dial_Diary_Ship_01, DiaryDial.main_ship, P_Me.Id, "mumble", State.fix);
        ifd.AddChoice(DiaryDial.main_parrot_start, Dial_Diary_Parrot_01, DiaryDial.main_parrot, P_Me.Id, "mumble", State.fix, Active.Off);
        ifd.AddChoice(DiaryDial.main_zombie_start, Dial_Diary_Zombie_01, DiaryDial.main_zombie, P_Me.Id, "mumble", State.fix, Active.Off);
        ifd.AddChoice(DiaryDial.main_brown_start, Dial_Diary_Brown_01, DiaryDial.main_brown, P_Me.Id, "mumble", State.fix, Active.Off);

        ifd.AddChoice(DiaryDial.main_pater_start, Dial_Diary_Pater_01, DiaryDial.main_pater, P_Me.Id, "mumble", State.fix, Active.Off);

        ifd.AddChoice(DiaryDial.main_treasure_start, Dial_Diary_Treasure_01, DiaryDial.main_treasure, P_Me.Id, "mumble", State.fix, Active.Off);

        ifd.AddChoice(DiaryDial.main_other_start, Dial_Diary_Other_01, DiaryDial.main_other, P_Me.Id, "mumble", State.fix, Active.On);


        ifd.AddChoice(Dial_Diary_End_01, DiaryDial.main_end, State.fix);
        ifd.EndChoice();

        ifd.Add(DiaryDial.main_captain, Dial_Diary_Captain_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Captain_03, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Captain_04, DiaryDial.main, P_Me.Id, "mumble");
        ifd.SetCallback(Diary_Captain_Know);

        ifd.Add(DiaryDial.main_ship, Dial_Diary_Ship_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Ship_03, DiaryDial.main, I00_Captain.Id, "write");

        ifd.Add(DiaryDial.main_parrot, Dial_Diary_Parrot_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Parrot_03, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Parrot_04, DiaryDial.main, P_Me.Id, "mumble");
        ifd.SetCallback(Diary_Parrot);

        ifd.Add(DiaryDial.main_zombie, Dial_Diary_Zombie_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Zombie_03, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Zombie_04, DiaryDial.main, P_Me.Id, "mumble");

        ifd.Add(DiaryDial.main_brown, Dial_Diary_Brown_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Brown_03, DiaryDial.main, P_Me.Id, "mumble");

        ifd.Add(DiaryDial.main_pater, Dial_Diary_Pater_02, I00_Captain.Id, "write");
        ifd.Add(Dial_Diary_Pater_03, DiaryDial.main, P_Me.Id, "mumble");

        ifd.Add(DiaryDial.main_other, Dial_Diary_Other_02, DiaryDial.main, P_Me.Id, "mumble");

        ifd.Add(DiaryDial.main_treasure, Dial_Diary_Treasure_02, DiaryDial.main, P_Me.Id, "mumble");

        ifd.Add(DiaryDial.main_end, Dial_Diary_End_02, P_Me.Id, "mumble");
        ifd.SetCallback(Diary_Captain);
        ifd.End();

        return true;
    }
    public enum GhostpiratesDial
    {
        start = 0,
        intro = 100,
        intro_answer_01 = 200,
        intro_answer_02 = 300,
        intro_answer_03 = 400,
        main = 500,
        main_pirates = 600,
        main_morgan = 700,
        main_morgan_start = 800,
        main_alien = 900,
        main_cave = 1000,
        main_ufo = 1100,
        main_end = 1200,
        main_restart = 1300,
        main_bucket_start = 1400,
        main_bucket = 1500,
        main_fuel_start = 1600,
        main_fuel = 1700,
        main_treasure_start = 1800,
        main_treasure = 1900,
        main_treasure_deliver_start = 2000,
        main_treasure_deliver = 2100,
    }
    public bool Setup_Ghostpirates2(ID id)
    {
        ST_Alien_Know.Val = 1;

        return true;
    }
    public bool Setup_Ghostpirates3(ID id)
    {
        ST_UFO_Know.Val = 1;

        return true;
    }
    public bool Setup_Ghostpirates(ID id)
    {
        if (ST_Take_Plastic_Bucket.Val == 1)
        {
            IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_bucket_start))?.SetActive(Active.On);
            ST_Take_Plastic_Bucket.Val = 2;
        }

        if (ST_Fuel_Empty.Val == 1)
        {
            IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_fuel_start))?.SetActive(Active.On);
            ST_Fuel_Empty.Val = 2;

        }

        if( I00_Sack_With_Treasure.Location.Id == Hero.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_deliver_start))?.SetActive(Active.On);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_deliver_start))?.SetActive(Active.Off);
        }

        if( IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_start))?.GetActive() == Active.On && SC_Valley_Entered.Active == true )
        {
            IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_start))?.SetActive(Active.Off);
        }

        return true;
    }

    public bool Ghostpirates_Morgan(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_morgan_start))?.SetActive(Active.On);

        return true;
    }

    public bool Ghostpirates_Chapter(ID id)
    {

        if (GG.CurrentChapter == CH_01.Id)
        {
            StoryOutput(Reflect_Ghostpirates);

            StoryOutput(Chapter_02_Intro);
            GG.CurrentChapter = CH_02.Id;

            StoryOutput(Chapter_02_Cleanup);

            if (I00_Golden_Trumpet.Location.Id == Hero.Id)
                CG.TransferObject(I00_Golden_Trumpet, I08_Locker);

            if (I00_Coconut.Location.Id == Hero.Id)
                CG.TransferObject(I00_Coconut, I08_Locker);

            if (I00_Bamboo_Stick.Location.Id == Hero.Id)
                CG.TransferObject(I00_Bamboo_Stick, I08_Locker);

            if (I00_Bow.Location.Id == Hero.Id)
                CG.TransferObject(I00_Bow, I08_Locker);

            if (I00_Crowbar.Location.Id == Hero.Id)
                CG.TransferObject(I00_Crowbar, I08_Locker);

            if (I00_Leaf_Blower.Id == Hero.Id)
                CG.TransferObject(I00_Leaf_Blower, I08_Locker);

            GG.SetScoreToken(SC_Chapter_1_Finished);
        }

        if (ST_Fuel_Empty.Val == 3)
        {
            StoryOutput(Chapter_04_Intro);
            GG.CurrentChapter = CH_04.Id;
            ST_Fuel_Empty.Val = 4;
            GG.SetScoreToken(SC_Chapter_3_Finished);

            StoryOutput(Chapter_02_Cleanup);

            if (I00_Metal_Bucket.Location.Id == Hero.Id)
                CG.TransferObject(I00_Metal_Bucket, I08_Locker);
            if (I00_Leaf_Blower.Id == Hero.Id)
                CG.TransferObject(I00_Leaf_Blower, I08_Locker);
        }

        return true;
    }
    public bool Ghostpirates_Bucket(ID id)
    {
        ST_Take_Plastic_Bucket.Val = 3;

        return true;
    }
    public bool Ghostpirates_Fuel(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_start))?.SetActive(Active.On);

        return true;
    }
    public bool Ghostpirates_Treasure(ID id)
    {
        if(ST_Fuel_Empty.Val < 3 )
            ST_Fuel_Empty.Val = 3;

        return true;
    }
    public bool Ghostpirates_Treasure_Deliver(ID id)
    {
        StoryOutput(Ghostpirate_Treasure_Delivered);
        CG.TransferObject(I00_Sack_With_Treasure, I00_Zerotank2 );
        CG.TransferObject(I00_Canister, Hero );
        GG.SetScoreToken(SC_Canister_Taken);

        IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_treasure_start))?.SetActive(Active.Outdated);
        IFDCurrent.FindIdEntry((ID)(int)(GhostpiratesDial.main_fuel_start))?.SetActive(Active.Outdated);


        return true;
    }

    public bool Talk_Ghostpirates(IFDialog ifd, bool flag)
    {
        if (ST_Ghostpirates_Talk.Val == 0)
        {
            ifd.entryIx = (int)GhostpiratesDial.start;
            ifd.CurrentId = (ID)(int)(GhostpiratesDial.start);
            ST_Ghostpirates_Talk.Val = 1;
        }
        else
        {
            ifd.entryIx = (int)GhostpiratesDial.main_restart;
            ifd.CurrentId = (ID)(int)(GhostpiratesDial.main_restart);

        }
        ifd.Add(GhostpiratesDial.start, Dial_Ghostpirates_Start_01, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Start_02, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Start_03, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Start_04, GhostpiratesDial.intro, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.SetCallback(Setup_Ghostpirates);

        ifd.StartChoice(GhostpiratesDial.intro, Dial_Ghostpirates_Intro);
        ifd.AddChoice(Dial_Ghostpirates_Intro_01, GhostpiratesDial.intro_answer_01, P_Me.Id, "mumble");
        ifd.AddChoice(Dial_Ghostpirates_Intro_02, GhostpiratesDial.intro_answer_02, P_Me.Id, "mumble");
        ifd.AddChoice(Dial_Ghostpirates_Intro_03, GhostpiratesDial.intro_answer_03, P_Me.Id, "mumble");
        ifd.EndChoice();

        ifd.Add(GhostpiratesDial.intro_answer_01, Dial_Ghostpirates_Intro_01_01, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_01_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_01_03, GhostpiratesDial.intro, P_Me.Id, "say");

        ifd.Add(GhostpiratesDial.intro_answer_02, Dial_Ghostpirates_Intro_02_01, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_02_02, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_02_03, GhostpiratesDial.intro, P_Me.Id, "say");

        ifd.Add(GhostpiratesDial.intro_answer_03, Dial_Ghostpirates_Intro_03_01, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_03_02, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_03_03, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_03_04, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_03_05, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Intro_03_06, GhostpiratesDial.main, I00_Old_Ghostpirate.Id, "say");
        ifd.SetCallback(Setup_Ghostpirates2);

        ifd.Add(GhostpiratesDial.main_restart, Dial_Ghostpirates_Main, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");
        ifd.SetCallback(Setup_Ghostpirates);

        ifd.StartChoice(GhostpiratesDial.main, Dial_Ghostpirates_Main);
        ifd.AddChoice(Dial_Ghostpirates_Pirates_01, GhostpiratesDial.main_pirates, P_Me.Id, "say");
        ifd.AddChoice(GhostpiratesDial.main_morgan_start, Dial_Ghostpirates_Morgan_01, GhostpiratesDial.main_morgan, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(GhostpiratesDial.main_fuel_start, Dial_Ghostpirates_Fuel_01, GhostpiratesDial.main_fuel, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Ghostpirates_Alien_01, GhostpiratesDial.main_alien, P_Me.Id, "say");
        ifd.AddChoice(Dial_Ghostpirates_Cave_01, GhostpiratesDial.main_cave, P_Me.Id, "say");
        ifd.AddChoice(Dial_Ghostpirates_UFO_01, GhostpiratesDial.main_ufo, P_Me.Id, "say");
        ifd.AddChoice(GhostpiratesDial.main_bucket_start, Dial_Ghostpirates_Bucket_01, GhostpiratesDial.main_bucket, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(GhostpiratesDial.main_treasure_start, Dial_Ghostpirates_Treasure_01, GhostpiratesDial.main_treasure, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(GhostpiratesDial.main_treasure_deliver_start, Dial_Ghostpirates_Treasure_Deliver_01, GhostpiratesDial.main_treasure_deliver, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Ghostpirates_End_01, GhostpiratesDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(GhostpiratesDial.main_pirates, Dial_Ghostpirates_Pirates_02, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Pirates_03, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Pirates_04, GhostpiratesDial.main, I00_Old_Ghostpirate.Id, "say");
        ifd.SetCallback(Ghostpirates_Morgan);

        ifd.Add(GhostpiratesDial.main_morgan, Dial_Ghostpirates_Morgan_02, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Morgan_03, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Morgan_04, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");

        ifd.Add(GhostpiratesDial.main_alien, Dial_Ghostpirates_Alien_02, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Alien_03, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Alien_04, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");

        ifd.Add(GhostpiratesDial.main_cave, Dial_Ghostpirates_Cave_02, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Cave_03, GhostpiratesDial.main, I00_Dynamic_Ghostpirate.Id, "say");

        ifd.Add(GhostpiratesDial.main_ufo, Dial_Ghostpirates_UFO_02, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_UFO_03, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_UFO_04, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");
        ifd.SetCallback(Setup_Ghostpirates3);

        ifd.Add(GhostpiratesDial.main_bucket, Dial_Ghostpirates_Bucket_02, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Bucket_03, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Bucket_04, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Bucket_05, GhostpiratesDial.main, P_Me.Id, "say");
        ifd.SetCallback(Ghostpirates_Bucket);

        ifd.Add(GhostpiratesDial.main_fuel, Dial_Ghostpirates_Fuel_02, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Fuel_03, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Fuel_04, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Fuel_05, GhostpiratesDial.main, P_Me.Id, "say");
        ifd.SetCallback(Ghostpirates_Fuel);

        ifd.Add(GhostpiratesDial.main_treasure, Dial_Ghostpirates_Treasure_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_03, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_04, I00_Beardy_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_05, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_06, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_07, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");
        ifd.SetCallback(Ghostpirates_Treasure);

        ifd.Add(GhostpiratesDial.main_treasure_deliver, Dial_Ghostpirates_Treasure_Deliver_02, I00_Dynamic_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_Deliver_03, I00_Old_Ghostpirate.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_Deliver_04, P_Me.Id, "say");
        ifd.Add(Dial_Ghostpirates_Treasure_Deliver_05, GhostpiratesDial.main, I00_Beardy_Ghostpirate.Id, "say");
        ifd.SetCallback(Ghostpirates_Treasure_Deliver);

        ifd.Add(GhostpiratesDial.main_end, Dial_Ghostpirates_End_02, I00_Old_Ghostpirate.Id, "say");
        ifd.SetCallback(Ghostpirates_Chapter);
        ifd.End();
        return true;
    }

    public enum DoorDial
    {
        regular_start = 0,
        scan_intro = 100,
        main = 200,
        main_door = 300,
        main_alternative = 400,
        main_metal_egg = 500,
        main_end = 600,
        main_metal_egg_start = 700,
        pulser_intro = 800,
        main_knowme = 900,
        main_problem1 = 1000,
        main_problem1_start = 1100,
        main_problem2 = 1200,
        main_problem2_start = 1300,

        regular_start2 = 1400,
        main_alternative_start = 1500,
        pulser_again_intro = 1600,
    }
    public bool Setup_Door(ID id)
    {
        if( SC_Door_Open.Active == true )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_problem1_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_problem2_start))?.SetActive(Active.On);

        }
        if (IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_metal_egg_start))?.GetActive() == Active.Outdated && I00_Pulser.Location.Id == L20_Lookout.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_metal_egg_start))?.SetActive(Active.On);
        }

        if(SC_Door_Open.Active == true )
        {
            IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_alternative_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_metal_egg_start))?.SetActive(Active.Off);

        }
        return true;
    }
    public bool Setup_Metal_Egg(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_metal_egg_start))?.SetActive(Active.On);

        return true;
    }
     public bool Setup_Metal_Egg2(ID id)
    {
        if (ST_Pulser_Know.Val == 0)
        {
            ST_Pulser_Know.Val = 11;
        }
        else if (ST_Pulser_Know.Val == 2)
        {
            ST_Pulser_Know.Val = 3;
        }

        return true;
    }
    public bool Setup_Pulser_Check(ID id)
    {
        if (ST_Pulser_Know.Val == 3)
        {
            StoryOutput(Hint_Door_Pulser);
            ST_Pulser_Know.Val = 4;
        }
        else if (ST_Pulser_Know.Val == 11)
        {
            StoryOutput(Hint_Door_Pulser_Brown);
            ST_Pulser_Know.Val = 12;
        }


        return true;
    }
    public bool Open_Door(ID id)
    {
        I27_Door.IsClosed = false;
        StoryOutput(Open_I27_Door);
        GG.SetScoreToken(SC_Door_Open);
        L28_Alien_HQ.GetLocation().Accessible = true;
        L30_Chamber.GetLocation().Accessible = true;
        IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_metal_egg_start))?.SetActive(Active.Outdated);
        IFDCurrent.FindIdEntry((ID)(int)(DoorDial.main_alternative_start))?.SetActive(Active.Outdated);

        return true;
    }

    public bool Talk_Door(IFDialog ifd, bool flag)
    {
        if (I00_Pulser.Location.Id == Hero.Id && I27_Door.IsClosed == true /* && ST_Round_Door_Dialog.Val > 0 */ )
        {
            ifd.entryIx = (int)(DoorDial.pulser_intro);
            ifd.CurrentId = (ID)(int)(DoorDial.pulser_intro);

        }
        else if (I00_Pulser.Location.Id == Hero.Id && I27_Door.IsClosed == false  /* && ST_Round_Door_Dialog.Val > 0 */ )
        {
            ifd.entryIx = (int)(DoorDial.pulser_again_intro);
            ifd.CurrentId = (ID)(int)(DoorDial.pulser_again_intro);

        }
        else if (ST_Round_Door_Dialog.Val == 0 && I27_Door.IsClosed == true)
        {
            ifd.entryIx = (int)(DoorDial.scan_intro);
            ifd.CurrentId = (ID)(int)(DoorDial.scan_intro);
            ST_Round_Door_Dialog.Val = 1;
        }
        else if ( I27_Door.IsClosed == false )
        {
            ifd.entryIx = (int)DoorDial.regular_start2;
            ifd.CurrentId = (ID)(int)(DoorDial.regular_start2);
        }
        else
        {
            ifd.entryIx = (int)DoorDial.regular_start;
            ifd.CurrentId = (ID)(int)(DoorDial.regular_start);

        }
        ifd.Add(DoorDial.pulser_intro, Dial_Door_Pulser_Intro_01, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Pulser_Intro_02, P_Me.Id, "say");
        ifd.Add(Dial_Door_Pulser_Intro_03, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Pulser_Intro_04, DoorDial.main, P_Me.Id, "say");
        ifd.SetCallback(Open_Door);

        ifd.Add(DoorDial.pulser_again_intro, Dial_Door_Pulser_Again_Intro_01, DoorDial.main, I27_Door.Id, "say");

        ifd.Add(DoorDial.scan_intro, Dial_Door_Scan_Intro_01, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Scan_Intro_02, P_Me.Id, "say");
        ifd.Add(Dial_Door_Scan_Intro_03, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Scan_Intro_04, P_Me.Id, "say");
        ifd.Add(Dial_Door_Scan_Intro_05, DoorDial.main, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Door);

        ifd.Add(DoorDial.regular_start, Dial_Door_Start_01, DoorDial.main, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Door);

        ifd.Add(DoorDial.regular_start2, Dial_Door_Main, DoorDial.main, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Door);

        ifd.StartChoice(DoorDial.main, Dial_Door_Main);
        ifd.AddChoice(Dial_Door_Door_01, DoorDial.main_door, P_Me.Id, "say");
        ifd.AddChoice(DoorDial.main_alternative_start, Dial_Door_Alternative_01, DoorDial.main_alternative, P_Me.Id, "say");
        ifd.AddChoice(DoorDial.main_metal_egg_start, Dial_Door_Metal_Egg_01, DoorDial.main_metal_egg, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Door_Knowme_01, DoorDial.main_knowme, P_Me.Id, "say");
        ifd.AddChoice(DoorDial.main_problem1_start, Dial_Door_Problem1_01, DoorDial.main_problem1, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(DoorDial.main_problem2_start, Dial_Door_Problem2_01, DoorDial.main_problem2, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Door_End_01, DoorDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(DoorDial.main_door, Dial_Door_Door_02, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Door_03, P_Me.Id, "say");
        ifd.Add(Dial_Door_Door_04, DoorDial.main, I27_Door.Id, "say");

        ifd.Add(DoorDial.main_knowme, Dial_Door_Knowme_02, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Knowme_03, P_Me.Id, "say");
        ifd.Add(Dial_Door_Knowme_04, DoorDial.main, I27_Door.Id, "say");

        ifd.Add(DoorDial.main_alternative, Dial_Door_Alternative_02, DoorDial.main, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Metal_Egg);

        ifd.Add(DoorDial.main_metal_egg, Dial_Door_Metal_Egg_02, DoorDial.main, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Metal_Egg2);

        ifd.Add(DoorDial.main_problem1, Dial_Door_Problem1_02, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Problem1_03, P_Me.Id, "say");
        ifd.Add(Dial_Door_Problem1_04, DoorDial.main, I27_Door.Id, "say");

        ifd.Add(DoorDial.main_problem2, Dial_Door_Problem2_02, I27_Door.Id, "say");
        ifd.Add(Dial_Door_Problem2_03, P_Me.Id, "say");
        ifd.Add(Dial_Door_Problem2_04, DoorDial.main, I27_Door.Id, "say");

        ifd.Add(DoorDial.main_end, Dial_Door_End_02, I27_Door.Id, "say");
        ifd.SetCallback(Setup_Pulser_Check);
        ifd.End();

        return true;
    }

    public enum BigZombieDial
    {
        start = 0,
        main = 100,
        main_shed = 200,
        main_fitness = 300,
        main_zombie = 500,
        main_pirates = 600,
        main_end = 700,
        main_shed_start = 800,
        main_fitness_start = 900,
        main_watch_start = 1000,
        main_watch = 1100

    }

    public bool Setup_Big_Zombie(ID id)
    {
        if (ST_Shed_Blocked.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_shed_start))?.GetActive() == Active.Off)
            IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_shed_start))?.SetActive(Active.On);

        if( I00_Smartwatch.Location.Id == Hero.Id && ST_Big_Zombie.Val < 100)
        {
            IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_watch_start))?.SetActive(Active.On);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_watch_start))?.SetActive(Active.Off);

        }

        if( SC_Watch_Zombie.Active == true )
        {
            
            IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_shed_start))?.SetActive(Active.Off);

        }

        return true;
    }
    public bool Activate_Fitness(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_fitness_start))?.SetActive(Active.On);

        return true;
    }
    public bool Calc_Fitness(ID id)
    {
        ST_Big_Zombie_Watch.Val = 1;


        return true;
    }
    public bool Activate_Jogging_Pre(ID id)
    {
        CG.TransferObject(I00_Smartwatch, I00_Zerotank3);
        return true;
    }
    public bool Activate_Jogging(ID id)
    {
        ST_Big_Zombie.Val = 100;
        GG.SetScoreToken(SC_Watch_Zombie);
        IFDCurrent.FindIdEntry((ID)(int)(BigZombieDial.main_shed_start))?.SetActive(Active.Off);
        return true;
    }

    public bool Talk_Big_Zombie(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)(BigZombieDial.start);
        ifd.CurrentId = (ID)(int)(BigZombieDial.start);

        ifd.Add(BigZombieDial.start, Dial_Big_Zombie_Start_01, BigZombieDial.main, I00_Big_Zombie.Id, "say");
        ifd.SetCallback(Setup_Big_Zombie);

        ifd.StartChoice(BigZombieDial.main, Dial_Big_Zombie_Start_01);
        ifd.AddChoice(BigZombieDial.main_shed_start, Dial_Big_Zombie_Shed_01, BigZombieDial.main_shed, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(BigZombieDial.main_fitness_start, Dial_Big_Zombie_Fitness_01, BigZombieDial.main_fitness, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(BigZombieDial.main_watch_start, Dial_Big_Zombie_Watch_01, BigZombieDial.main_watch, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Big_Zombie_Zombie_01, BigZombieDial.main_zombie, P_Me.Id, "say");
        ifd.AddChoice(Dial_Big_Zombie_Pirates_01, BigZombieDial.main_pirates, P_Me.Id, "say");
        ifd.AddChoice(Dial_Big_Zombie_End_01, BigZombieDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(BigZombieDial.main_shed, Dial_Big_Zombie_Shed_02, I00_Big_Zombie.Id, "say");
        ifd.Add(Dial_Big_Zombie_Shed_03, P_Me.Id, "say");
        ifd.Add(Dial_Big_Zombie_Shed_04, BigZombieDial.main, I00_Big_Zombie.Id, "say");

        ifd.Add(BigZombieDial.main_fitness, Dial_Big_Zombie_Fitness_02, I00_Big_Zombie.Id, "say");
        ifd.Add(Dial_Big_Zombie_Fitness_03, P_Me.Id, "say");
        ifd.Add(Dial_Big_Zombie_Fitness_04, BigZombieDial.main, I00_Big_Zombie.Id, "say");
        ifd.SetCallback(Calc_Fitness);

        ifd.Add(BigZombieDial.main_zombie, Dial_Big_Zombie_Zombie_02, I00_Big_Zombie.Id, "say");
        ifd.Add(Dial_Big_Zombie_Zombie_03, P_Me.Id, "say");
        ifd.Add(Dial_Big_Zombie_Zombie_04, BigZombieDial.main, I00_Big_Zombie.Id, "say");
        ifd.SetCallback(Activate_Fitness);

        ifd.Add(BigZombieDial.main_watch, Dial_Big_Zombie_Watch_02, I00_Big_Zombie.Id, "say");
        ifd.SetCallback(Activate_Jogging_Pre);
        ifd.Add(Dial_Big_Zombie_Watch_03, I00_Big_Zombie.Id, "say");
        ifd.Add(Dial_Big_Zombie_Watch_04, P_Me.Id, "say");
        ifd.Add(Dial_Big_Zombie_Watch_05, I00_Big_Zombie.Id, "say");
        ifd.Add(Dial_Big_Zombie_Watch_06, BigZombieDial.main, P_Me.Id, "say");
        ifd.SetCallback(Activate_Jogging);

        ifd.Add(BigZombieDial.main_pirates, Dial_Big_Zombie_Pirates_02, BigZombieDial.main, I00_Big_Zombie.Id, "say");

        ifd.Add(BigZombieDial.main_end, Dial_Big_Zombie_End_02, I00_Big_Zombie.Id, "say");
        ifd.End();

        return true;
    }

    public enum SmallZombieDial
    {
        start = 0,
        main = 100,
        main_jacket = 200,
        main_zombie = 300,
        main_pirates = 400,
        main_end = 500,
        main_gadgets_start = 600,
        main_gadgets = 700,
        main_skull_start = 800,
        main_skull = 900,
        main_skull_fail_start = 1000,
        main_skull_fail = 1100,
        main_jacket_start = 1200,
    }

    public bool Setup_Small_Zombie(ID id)
    {
        if (I00_Plastic_Skull.Location.Id == Hero.Id)
        {
            if (ST_Skull_Loaded.Val == 0)
            {
                IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_fail_start))?.SetActive(Active.On);
                IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_start))?.SetActive(Active.Off);

            }
            else
            {
                IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_start))?.SetActive(Active.On);
                IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_fail_start))?.SetActive(Active.Off);

            }
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_skull_fail_start))?.SetActive(Active.Off);

        }


        if(I00_Jacket.Location.Id != I00_Small_Zombie.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_gadgets_start))?.SetActive(Active.Off);
            
        }

        return true;
    }
    public bool Small_Zombie_Activate_Gadgets(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_gadgets_start))?.SetActive(Active.On);
        ST_Jacket_Try.Val = 1;
        return true;
    }
    public bool Small_Zombie_Merch_Mania(ID id)
    {
        ST_Merch_Mania.Val = 1;
        return true;
    }
    public bool Small_Zombie_Activate_Skull(ID id)
    {
        StoryOutput(Take_Jacket_Ok);
        CG.TransferObject(I00_Plastic_Skull, I00_Zerotank2);
        CG.TransferObject(I00_Jacket, Hero);
        I00_Jacket.ResetDescriptionLoc();
        I00_Jacket.SetBackground(false);
        I00_Small_Zombie.AddDescription(() => Examine_I00_Small_Zombie2);
        I00_Small_Zombie.AddDescriptionLoc(() =>  LocDesc_I00_Small_Zombie2);
        I00_Jacket.AddDescription(() => Examine_I00_Jacket2);
        GG.SetScoreToken(SC_Jacket_Received);

        IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_jacket_start))?.SetActive(Active.Outdated);
        IFDCurrent.FindIdEntry((ID)(int)(SmallZombieDial.main_gadgets_start))?.SetActive(Active.Outdated);
        return true;
    }
    public bool Talk_Small_Zombie(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)(SmallZombieDial.start);
        ifd.CurrentId = (ID)(int)(SmallZombieDial.start);

        ifd.Add(SmallZombieDial.start, Dial_Small_Zombie_Start_01, SmallZombieDial.main, I00_Small_Zombie.Id, "say");
        ifd.SetCallback(Setup_Small_Zombie);

        ifd.StartChoice(SmallZombieDial.main, Dial_Small_Zombie_Start_01);
        ifd.AddChoice(SmallZombieDial.main_jacket_start, Dial_Small_Zombie_Jacket_01, SmallZombieDial.main_jacket, P_Me.Id, "say");
        ifd.AddChoice(Dial_Small_Zombie_Zombie_01, SmallZombieDial.main_zombie, P_Me.Id, "say");
        ifd.AddChoice(Dial_Small_Zombie_Pirates_01, SmallZombieDial.main_pirates, P_Me.Id, "say");
        ifd.AddChoice(SmallZombieDial.main_gadgets_start, Dial_Small_Zombie_Gadgets_01, SmallZombieDial.main_gadgets, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(SmallZombieDial.main_skull_start, Dial_Small_Zombie_Skull_01, SmallZombieDial.main_skull, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(SmallZombieDial.main_skull_fail_start, Dial_Small_Zombie_Skull_Fail_01, SmallZombieDial.main_skull_fail, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Small_Zombie_End_01, SmallZombieDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(SmallZombieDial.main_zombie, Dial_Small_Zombie_Zombie_02, I00_Small_Zombie.Id, "say");
        ifd.Add(Dial_Small_Zombie_Zombie_03, P_Me.Id, "say");
        ifd.Add(Dial_Small_Zombie_Zombie_04, SmallZombieDial.main, I00_Small_Zombie.Id, "say");

        ifd.Add(SmallZombieDial.main_jacket, Dial_Small_Zombie_Jacket_02, I00_Small_Zombie.Id, "say");
        ifd.Add(Dial_Small_Zombie_Jacket_03, P_Me.Id, "say");
        ifd.Add(Dial_Small_Zombie_Jacket_04, SmallZombieDial.main, I00_Small_Zombie.Id, "say");
        ifd.SetCallback(Small_Zombie_Activate_Gadgets);

        ifd.Add(SmallZombieDial.main_pirates, Dial_Small_Zombie_Pirates_02, SmallZombieDial.main, I00_Small_Zombie.Id, "say");

        ifd.Add(SmallZombieDial.main_gadgets, Dial_Small_Zombie_Gadgets_02, I00_Small_Zombie.Id, "say");
        ifd.Add(Dial_Small_Zombie_Gadgets_03, SmallZombieDial.main, P_Me.Id, "say");
        ifd.SetCallback(Small_Zombie_Merch_Mania);

        ifd.Add(SmallZombieDial.main_skull, Dial_Small_Zombie_Skull_02, I00_Small_Zombie.Id, "say");
        ifd.Add(Dial_Small_Zombie_Skull_03, P_Me.Id, "say");
        ifd.Add(Dial_Small_Zombie_Skull_04, SmallZombieDial.main, I00_Small_Zombie.Id, "say");
        ifd.SetCallback(Small_Zombie_Activate_Skull);

        ifd.Add(SmallZombieDial.main_skull_fail, Dial_Small_Zombie_Skull_Fail_02, I00_Small_Zombie.Id, "say");
        ifd.Add(Dial_Small_Zombie_Skull_Fail_03, P_Me.Id, "say");
        ifd.Add(Dial_Small_Zombie_Skull_Fail_04, SmallZombieDial.main, I00_Small_Zombie.Id, "say");

        ifd.Add(SmallZombieDial.main_end, Dial_Small_Zombie_End_02, I00_Small_Zombie.Id, "say");
        ifd.End();

        return true;
    }
    public enum MonkeyDial
    {
        start = 0,
        main = 100,
        main_smartwatch = 200,
        main_fitness = 300,
        main_tour1 = 400,
        main_tour2 = 500,
        main_tour3 = 600,
        main_end = 700,
        main_tour1_start = 800,
        main_tour2_start = 900,
        main_tour3_start = 1000,
        main_fitness_start = 1100,
        main_nofitness_start = 1200,
        main_nofitness = 1300,
        main_protein_start = 1400,
        main_protein = 1500,
        main_tour2a_start = 1600,
        main_tour3a_start = 1700,
        main_tour2a = 1800,
        main_tour3a = 1900,
        main_tour1a_start = 2000,
        main_tour1a = 2100,
        main_fitness_start02 = 2200,
        main_fitness_start03= 2300,
        main_fitness_start04 = 2400,
        main_fitness02 = 2500,
        main_fitness03 = 2600,
        main_fitness04 = 2700,
        main_smartwatch_start = 2800
    }

    public void Calc_Monkey_Intro()
    {
        if ( I00_Smartwatch.Location.Id != I00_Monkey.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start02))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start03))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start04))?.SetActive(Active.Off);
        }
        else if (ST_Tekkno_Shelf_Active.Val > 0 && SC_Protein_Bar_Given.Active == false)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start02))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start03))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start04))?.SetActive(Active.Off);
        }
        else if (SC_Protein_Bar_Given.Active == true && ST_Tekkno_Shelf_Active.Val == 0)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start02))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start03))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start04))?.SetActive(Active.Off);
        }
        else if (SC_Protein_Bar_Given.Active == true && ST_Tekkno_Shelf_Active.Val > 0)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start02))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start03))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start04))?.SetActive(Active.On);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start02))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start03))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start04))?.SetActive(Active.Off);

        }

    }
    public bool Setup_Monkey(ID id)
    {
        // if( IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.GetActive( ) == Active.Off )
        if( I00_Smartwatch.Location.Id == I00_Monkey.Id )
        {
            /*
            if( ST_Big_Zombie_Watch.Val == 1)
            {
                IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.On);
                IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_nofitness_start))?.SetActive(Active.Off);
            }
            else
            {
                IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
                IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_nofitness_start))?.SetActive(Active.On);

            }
            */

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.On);
            // Und das hier kommt eigentlich überhaupt nicht mehr
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_nofitness_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1a_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2a_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3a_start))?.SetActive(Active.Off);
        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_fitness_start))?.SetActive(Active.Off);
            // Und das hier kommt eigentlich überhaupt nicht mehr
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_nofitness_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1a_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2a_start))?.SetActive(Active.Off);

            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3a_start))?.SetActive(Active.Off);

        }


        if ( I00_Protein_Bar.Location.Id == Hero.Id )
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_protein_start))?.SetActive(Active.On);

        }

        if( I00_Smartwatch.Location.Id != I00_Monkey.Id && IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_smartwatch_start)).GetActive() == Active.On)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_smartwatch_start)).SetActive(Active.Off); 
        }

        ST_Monkey_Nonexhausted.Val = 0;

        Monkey_Calc(id);

        Calc_Monkey_Intro();

        return true;
    }
    public bool Monkey_Activate_Tour01(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.SetActive(Active.On);
        ST_Watch_Desire.Val = 1;
        Monkey_Calc(id);
        return true;
    }
    public bool Monkey_Activate_Tour02(ID id)
    {
        StoryOutput(Monkey_Tour_01);
        IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2_start))?.SetActive(Active.On);

        Monkey_Calc(id);
        return true;
    }
    public bool Monkey_Activate_Tour02a(ID id)
    {
        StoryOutput(Monkey_Tour_01a);
        IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2a_start))?.SetActive(Active.On);

        Monkey_Calc(id);

        return true;
    }
    public bool Monkey_Activate_Tour03(ID id)
    {
        StoryOutput(Monkey_Tour_02);
        IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3_start))?.SetActive(Active.On);

        Monkey_Calc(id);
        return true;
    }
    public bool Monkey_Activate_Tour03a(ID id)
    {
        StoryOutput(Monkey_Tour_02a);
        ST_Monkey_Nonexhausted.Val = 1;

        Monkey_Calc(id);
        return true;
    }
    public bool Monkey_Finalize_Tour03(ID id)
    {
        StoryOutput(Monkey_Tour_03);
        CG.TransferObject(I00_Smartwatch, I00_Zerotank3);
        I00_Monkey.AddDescription(() => Examine_I00_Monkey2);
        I00_Smartwatch.ResetDescriptionLoc();
        GG.SetScoreToken(SC_Watch_Thrown);
        ST_Monkey_Exhausted.Val = 10;
        ST_Tekkno_Shelf_Active.Val = 0;
        ST_Watch_Dunes.Val = 1;
        IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_smartwatch_start)).SetActive(Active.Off);
        return true;
    }
    public bool Monkey_Notfinalize_Tour03a(ID id)
    {
        StoryOutput(Monkey_Tour_03a);
        ST_Monkey_Nonexhausted.Val = 1;

        return true;
    }
    public bool Monkey_Protein(ID id)
    {
        StoryOutput(Monkey_Eat_Protein);
        CG.TransferObject(I00_Protein_Bar, I00_Zerotank2);
        GG.SetScoreToken(SC_Protein_Bar_Given);
        Calc_Monkey_Intro();
        return true;
    }
    public bool Monkey_End(ID id)
    {
        if(ST_Monkey_Nonexhausted.Val > 0 )
        {
            StoryOutput(Monkey_Needs_Power);

        }
        return true;
    }
    public bool Monkey_Smartwatch(ID id)
    {
        ST_Watch_Desire.Val = 1;
        return true;
    }

    public bool Monkey_Calc( ID id )
    {
        int state = 0;
        if (SC_Protein_Bar_Given.Active == true)
            state++;
        if (ST_Tekkno_Shelf_Active.Val > 0)
            state++;

        if (IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.GetActive() == Active.On && state < 1)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1a_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour1_start))?.SetActive(Active.Off);
        }

        if (IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2_start))?.GetActive() == Active.On && state < 1)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2a_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour2_start))?.SetActive(Active.Off);
        }
        if (IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3_start))?.GetActive() == Active.On && state < 2)
        {
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3a_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(MonkeyDial.main_tour3_start))?.SetActive(Active.Off);
        }

        return true;
    }

    public bool Talk_Monkey(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)(MonkeyDial.start);
        ifd.CurrentId = (ID)(int)(MonkeyDial.start);

        ifd.Add(MonkeyDial.start, Dial_Monkey_Start_01, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Setup_Monkey);

        ifd.StartChoice(MonkeyDial.main, Dial_Monkey_Start_01);
        ifd.AddChoice(MonkeyDial.main_smartwatch_start, Dial_Monkey_Smartwatch_01, MonkeyDial.main_smartwatch, P_Me.Id, "say");
        ifd.AddChoice(MonkeyDial.main_fitness_start, Dial_Monkey_Fitness_01, MonkeyDial.main_fitness, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_fitness_start02, Dial_Monkey_Fitness02_01, MonkeyDial.main_fitness02, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_fitness_start03, Dial_Monkey_Fitness03_01, MonkeyDial.main_fitness03, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_fitness_start04, Dial_Monkey_Fitness04_01, MonkeyDial.main_fitness04, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_nofitness_start, Dial_Monkey_No_Fitness_01, MonkeyDial.main_nofitness, P_Me.Id, "say");


        ifd.AddChoice(MonkeyDial.main_tour1_start, Dial_Monkey_Tour1_01, MonkeyDial.main_tour1, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_tour2_start, Dial_Monkey_Tour2_01, MonkeyDial.main_tour2, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_tour3_start, Dial_Monkey_Tour3_01, MonkeyDial.main_tour3, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_tour1a_start, Dial_Monkey_Tour1a_01, MonkeyDial.main_tour1a, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_tour2a_start, Dial_Monkey_Tour2a_01, MonkeyDial.main_tour2a, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_tour3a_start, Dial_Monkey_Tour3a_01, MonkeyDial.main_tour3a, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(MonkeyDial.main_protein_start, Dial_Monkey_Protein_01, MonkeyDial.main_protein, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Monkey_End_01, MonkeyDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(MonkeyDial.main_smartwatch, Dial_Monkey_Smartwatch_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Smartwatch_03, P_Me.Id, "say");
        ifd.Add(Dial_Monkey_Smartwatch_04, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Smartwatch);

        ifd.Add(MonkeyDial.main_fitness, Dial_Monkey_Fitness_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Fitness_03, P_Me.Id, "say");
        ifd.Add(Dial_Monkey_Fitness_04, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour01);

        ifd.Add(MonkeyDial.main_fitness02, Dial_Monkey_Fitness02_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Fitness02_03, P_Me.Id, "say");
        ifd.Add(Dial_Monkey_Fitness02_04, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour01);

        ifd.Add(MonkeyDial.main_fitness03, Dial_Monkey_Fitness03_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Fitness03_03, P_Me.Id, "say");
        ifd.Add(Dial_Monkey_Fitness03_04, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour01);

        ifd.Add(MonkeyDial.main_fitness04, Dial_Monkey_Fitness04_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Fitness04_03, P_Me.Id, "say");
        ifd.Add(Dial_Monkey_Fitness04_04, MonkeyDial.main, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour01);

        ifd.Add(MonkeyDial.main_nofitness, Dial_Monkey_No_Fitness_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_No_Fitness_03, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour1, Dial_Monkey_Tour1_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour02);
        ifd.Add(Dial_Monkey_Tour1_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour1_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour2, Dial_Monkey_Tour2_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour03);
        ifd.Add(Dial_Monkey_Tour2_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour2_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour3, Dial_Monkey_Tour3_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Finalize_Tour03);
        ifd.Add(Dial_Monkey_Tour3_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour3_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour1a, Dial_Monkey_Tour1a_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour02a);
        ifd.Add(Dial_Monkey_Tour1a_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour1a_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour2a, Dial_Monkey_Tour2a_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Activate_Tour03a);
        ifd.Add(Dial_Monkey_Tour2a_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour2a_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_tour3a, Dial_Monkey_Tour3a_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_Notfinalize_Tour03a);
        ifd.Add(Dial_Monkey_Tour3a_03, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Tour3a_04, MonkeyDial.main, P_Me.Id, "say");

        ifd.Add(MonkeyDial.main_protein, Dial_Monkey_Protein_02, I00_Monkey.Id, "say");
        ifd.Add(Dial_Monkey_Protein_03,  P_Me.Id, "say");
        ifd.SetCallback(Monkey_Protein);
        ifd.End();

        ifd.Add(MonkeyDial.main_end, Dial_Monkey_End_02, I00_Monkey.Id, "say");
        ifd.SetCallback(Monkey_End);
        ifd.End();

        return true;
    }

    public enum ConsoleDial
    {
        start = 0,
        code = 100,
        code_01 = 200,
        code_02 = 300,
        code_03 = 400,
        code_04 = 500,
        main = 600,
        main_log = 700,
        main_capsule_status = 800,
        main_capsule_locate = 900,
        main_end = 1000,
        main_capsule_locate2 = 1100,
        main_capsule_locate_start = 1200,
        main_capsule_locate2_start = 1300,
        main_capsule_locate3_start = 1400,
        main_capsule_locate3 = 1500
    }

    public bool Setup_Console(ID id)
    {
        if( I07_UFO.Location.Id == L07_Beach_Ship.Id)
        {
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate2_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate3_start))?.SetActive(Active.On);

        }
        else if ( I00_Smartwatch.Location.Id == Hero.Id)
        {
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate2_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate3_start))?.SetActive(Active.Off);

        }
        else
        {
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate2_start))?.SetActive(Active.Off);
            IFDCurrent.FindIdEntry((ID)(int)(ConsoleDial.main_capsule_locate3_start))?.SetActive(Active.Off);

        }


        return true;
    }

    public bool Setup_Ufo_Location_01(ID id)
    {
        if(ST_Ufo_Hint.Val == 0 )
            ST_Ufo_Hint.Val = 1;
        return true;
    }
    public bool Setup_Ufo_Location_02(ID id)
    {
        if (ST_Ufo_Hint.Val == 1)
        {
            StoryOutput(Bridge_To_Chapter_03);
            StoryOutput(Chapter_03_Intro);
            GG.CurrentChapter = CH_03.Id;
            GG.SetScoreToken(SC_Chapter_2_Finished);
            ST_Ufo_Hint.Val = 2;

            StoryOutput(Chapter_02_Cleanup);

            if (I00_Thick_Book.Location.Id == Hero.Id)
                CG.TransferObject(I00_Thick_Book, I08_Locker);
            if (I00_Rake.Location.Id == Hero.Id)
                CG.TransferObject(I00_Rake, I08_Locker);
            if (I00_Pulser.Location.Id == Hero.Id)
                CG.TransferObject(I00_Pulser, I08_Locker);
            if (I00_Doubloon.Location.Id == Hero.Id)
                CG.TransferObject(I00_Doubloon, I08_Locker);
            /*
            if (I00_Diary.Location.Id == Hero.Id)
                CG.TransferObject(I00_Diary, I08_Locker);
            */
            if (I00_Pennant.Location.Id == Hero.Id)
                CG.TransferObject(I00_Pennant, I08_Locker);
            if (I00_Lighter.Location.Id == Hero.Id)
                CG.TransferObject(I00_Lighter, I08_Locker);
            if (I00_Rake.Location.Id == Hero.Id)
                CG.TransferObject(I00_Rake, I08_Locker);
            if (I00_Leaf_Blower.Id == Hero.Id)
                CG.TransferObject(I00_Leaf_Blower, I08_Locker);

#if IFGP
            StoryOutput(Finish_IFGP);
            CG.TransferObject(Hero, L37_Game_Over);
            ShowLocation();
#endif
        }
        return true;
    }
    public bool Console_Right_Code(ID id)
    {
        GG.SetScoreToken(SC_Code_Entered);
        return true;
    }
    public bool Console_Log(ID id)
    {
        ST_Log_Read.Val = 1;
        return true;
    }

    public bool Talk_Console(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)(ConsoleDial.start);
        ifd.CurrentId = (ID)(int)(ConsoleDial.start);

        ifd.Add(ConsoleDial.start, Dial_Console_Start_01, ConsoleDial.code, I28_Console.Id, "say");
        ifd.SetCallback(Setup_Console);

        ifd.StartChoice(ConsoleDial.code, Dial_Console_Start_01);
        ifd.AddChoice(Dial_Console_Code01_01, ConsoleDial.code_01, P_Me.Id, "say", State.fix);
        ifd.AddChoice(Dial_Console_Code02_01, ConsoleDial.code_02, P_Me.Id, "say", State.fix);
        ifd.AddChoice(Dial_Console_Code03_01, ConsoleDial.code_03, P_Me.Id, "say", State.fix);
        ifd.AddChoice(Dial_Console_Code04_01, ConsoleDial.code_04, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(ConsoleDial.code_01, Dial_Console_Code01_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Code01_03, P_Me.Id, "say");
        ifd.End();

        ifd.Add(ConsoleDial.code_02, Dial_Console_Code02_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Code02_03, P_Me.Id, "say");
        ifd.End();

        ifd.Add(ConsoleDial.code_04, Dial_Console_Code04_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Code04_03, P_Me.Id, "say");
        ifd.End();

        ifd.Add(ConsoleDial.code_03, Dial_Console_Code03_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Code03_03, ConsoleDial.main, P_Me.Id, "say");
        ifd.SetCallback(Console_Right_Code);

        ifd.StartChoice(ConsoleDial.main, Dial_Console_Main_01);
        ifd.AddChoice(Dial_Console_Log_01, ConsoleDial.main_log, P_Me.Id, "say", State.fix);
        ifd.AddChoice(Dial_Console_Capsule_Status_01, ConsoleDial.main_capsule_status, P_Me.Id, "say", State.fix);
        ifd.AddChoice(ConsoleDial.main_capsule_locate_start, Dial_Console_Capsule_Locate_01, ConsoleDial.main_capsule_locate, P_Me.Id, "say", State.fix);
        ifd.AddChoice(ConsoleDial.main_capsule_locate2_start, Dial_Console_Capsule_Locate02_01, ConsoleDial.main_capsule_locate2, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(ConsoleDial.main_capsule_locate3_start, Dial_Console_Capsule_Locate03_01, ConsoleDial.main_capsule_locate3, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(Dial_Console_End_01, ConsoleDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(ConsoleDial.main_log, Dial_Console_Log_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Log_03, P_Me.Id, "say");
        ifd.Add(Dial_Console_Log_04, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Log_05, P_Me.Id, "say");
        ifd.Add(Dial_Console_Log_06, ConsoleDial.main, P_Me.Id, "say");
        ifd.SetCallback(Console_Log);

        ifd.Add(ConsoleDial.main_capsule_status, Dial_Console_Capsule_Status_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Capsule_Status_03, ConsoleDial.main, P_Me.Id, "say");

        ifd.Add(ConsoleDial.main_capsule_locate, Dial_Console_Capsule_Locate_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Capsule_Locate_03, ConsoleDial.main, P_Me.Id, "say");
        ifd.SetCallback(Setup_Ufo_Location_01);

        ifd.Add(ConsoleDial.main_capsule_locate2, Dial_Console_Capsule_Locate02_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Capsule_Locate02_03, ConsoleDial.main, P_Me.Id, "say");
        ifd.SetCallback(Setup_Ufo_Location_01);

        ifd.Add(ConsoleDial.main_capsule_locate3, Dial_Console_Capsule_Locate03_02, I28_Console.Id, "say");
        ifd.Add(Dial_Console_Capsule_Locate03_03, ConsoleDial.main, P_Me.Id, "say");
        ifd.SetCallback(Setup_Ufo_Location_01);

        ifd.Add(ConsoleDial.main_end, Dial_Console_End_02, I28_Console.Id, "say");
        ifd.SetCallback(Setup_Ufo_Location_02);
        ifd.End();

        return true;
    }

    public enum SkeletonsDial
    {
        start = 0,
        main = 100,
        main_skeletons = 200,
        main_dancing = 300,
        main_dancing_start = 400,
        main_morgan = 500,
        main_treasure_start = 600,
        main_treasure = 700,
        main_end = 800,
        main_morgan_start = 900,
        main_valley = 1000,
        main_island = 1100,
        main_treasure_finally_start = 1200,
        main_treasure_finally = 1300,
        main_treasure_takeable_start = 1400,
        main_treasure_takeable = 1500
    }

    public bool Setup_Skeletons(ID id)
    {
        if (ST_Try_Stoneplate.Val > 0 && IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_start))?.GetActive() == Active.Off)
            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_start))?.SetActive(Active.On);

        if (SC_Treasure_Taken.Active == true && IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_finally_start))?.GetActive() == Active.Off)
        {
            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_finally_start))?.SetActive(Active.On);
            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_start))?.SetActive(Active.Outdated);

            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_takeable_start))?.SetActive(Active.Outdated);
        }
        else if ( SC_Danced_Well.Active == true )
        {
            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_takeable_start))?.SetActive(Active.On);

        }


        return true;
    }

    public bool After_Skeletons(ID id)
    {
        IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_morgan_start))?.SetActive(Active.On);
        IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_dancing_start))?.SetActive(Active.On);

        if (IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_start))?.GetActive() == Active.Off)
            IFDCurrent.FindIdEntry((ID)(int)(SkeletonsDial.main_treasure_start))?.SetActive(Active.On);

        return true;
    }

    public bool After_Treasure(ID id)
    {
        if(ST_Poetry_Puzzle.Val == 0)
            ST_Poetry_Puzzle.Val = 1;

        return true;
    }
    public bool End_Skeletons(ID id)
    {
        GG.SetScoreToken(SC_Chat_Skeletons);


        return true;
    }
    public bool Talk_Skeletons(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)(SkeletonsDial.start);
        ifd.CurrentId = (ID)(int)(SkeletonsDial.start);

        ifd.Add(SkeletonsDial.start, Dial_Skeletons_Start_01, SkeletonsDial.main, I34_Medium_Skeleton.Id, "say");
        ifd.SetCallback(Setup_Skeletons);

        ifd.StartChoice(SkeletonsDial.main, Dial_Skeletons_Start_01);
        ifd.AddChoice(Dial_Skeletons_Skeletons_01, SkeletonsDial.main_skeletons, P_Me.Id, "say");
        ifd.AddChoice(Dial_Skeletons_Valley_01, SkeletonsDial.main_valley, P_Me.Id, "say");
        ifd.AddChoice(Dial_Skeletons_Island_01, SkeletonsDial.main_island, P_Me.Id, "say");
        ifd.AddChoice(SkeletonsDial.main_dancing_start, Dial_Skeletons_Dancing_01, SkeletonsDial.main_dancing, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(SkeletonsDial.main_morgan_start, Dial_Skeletons_Morgan_01, SkeletonsDial.main_morgan, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(SkeletonsDial.main_treasure_start, Dial_Skeletons_Treasure_01, SkeletonsDial.main_treasure, P_Me.Id, "say", State.fix, Active.Off);
        ifd.AddChoice(SkeletonsDial.main_treasure_finally_start, Dial_Skeletons_Treasure_Finally_01, SkeletonsDial.main_treasure_finally, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(SkeletonsDial.main_treasure_takeable_start, Dial_Skeletons_Treasure_Takeable_01, SkeletonsDial.main_treasure_takeable, P_Me.Id, "say", Active.Off);
        ifd.AddChoice(Dial_Skeletons_End_01, SkeletonsDial.main_end, P_Me.Id, "say", State.fix);
        ifd.EndChoice();

        ifd.Add(SkeletonsDial.main_skeletons, Dial_Skeletons_Skeletons_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Skeletons_03, I34_Medium_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Skeletons_04, SkeletonsDial.main, I34_Large_Skeleton.Id, "say");
        ifd.SetCallback(After_Skeletons);

        ifd.Add(SkeletonsDial.main_valley, Dial_Skeletons_Valley_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Valley_03, I34_Medium_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Valley_04, SkeletonsDial.main, P_Me.Id, "say");

        ifd.Add(SkeletonsDial.main_island, Dial_Skeletons_Island_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Island_03, I34_Medium_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Island_04, SkeletonsDial.main, I34_Large_Skeleton.Id, "say");

        ifd.Add(SkeletonsDial.main_dancing, Dial_Skeletons_Dancing_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Dancing_03, I34_Medium_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Dancing_04, SkeletonsDial.main, I34_Large_Skeleton.Id, "say");

        ifd.Add(SkeletonsDial.main_morgan, Dial_Skeletons_Morgan_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Morgan_03, I34_Medium_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Morgan_04, SkeletonsDial.main, I34_Large_Skeleton.Id, "say");

        ifd.Add(SkeletonsDial.main_treasure, Dial_Skeletons_Treasure_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Treasure_03, P_Me.Id, "say");
        ifd.Add(Dial_Skeletons_Treasure_04, SkeletonsDial.main, I34_Large_Skeleton.Id, "say");
        ifd.SetCallback(After_Treasure);

        ifd.Add(SkeletonsDial.main_treasure_finally, Dial_Skeletons_Treasure_Finally_02, I34_Small_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Treasure_Finally_03, I34_Large_Skeleton.Id, "say");
        ifd.Add(Dial_Skeletons_Treasure_Finally_04, SkeletonsDial.main, P_Me.Id, "say");

        ifd.Add(SkeletonsDial.main_treasure_takeable, Dial_Skeletons_Treasure_Takeable_02, SkeletonsDial.main, I34_Small_Skeleton.Id, "say");

        ifd.Add(SkeletonsDial.main_end, Dial_Skeletons_End_02, I34_Small_Skeleton.Id, "say");
        ifd.SetCallback(End_Skeletons);
        ifd.End();

        return true;
    }

    public bool StartDialog(IFObject? speaker, IFToken? token, DelIFDialog createFunc, ID? startId = null)
    {
        if( speaker != null )
            GG.LastSpeaker = speaker;
        IFDialog ifd = GenericDialog(speaker, token, createFunc);

        if (startId != null)
        {
            ifd.entryIx = (int)startId;
            ifd.CurrentChoiceId = (ID)(int)startId;
            ifd.CurrentId = (ID)(int)startId;

            IFDialogEntry ifde = ifd.FindIdEntry(ifd.CurrentId);
            if (ifde != null)
            {
                if (ifde.GetState() == IFGame.State.once)
                {
                    ifd.SetUsed(ifde.Id);
                }
            }
        }

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }
        return true;
    }
    public bool Handle_P_Paul(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StoryOutput(Paul_Intro);
            GG.LastSpeaker = P_Paul;
            IFDialog ifd = TestDialog(P_Paul, Test_Dialog);

            if (_dialogPlayer != null)
            {
                _dialogPlayer(ifd, true);
            }
            handled = true;
        }

        return (handled);
    }
    public bool Handle_P_Me(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StoryOutput(Me_Talk_Fail);
            handled = true;
        }
        else if (order.Id == O_Examine.Id)
        {
            StoryOutput(Examine_P_Me );
             ListItems(P_Me!.Id, LocRef.In, S_Inventory, true, S_None);
            StoryOutput(Examine_P_Me_Actions);
            handled = true;
        }
        else if (order.Id == O_Sit.Id || order.Id == O_Sit_On.Id )
        {
            StoryOutput( Sit_Down_Fail );
            handled = true;
        }
        else if (order.Id == O_Turn.Id && order.ObjectId2 == Hero.Id)
        {
            DoOrder(O_Turn_Solo, null, null, null);
            handled = true;
        }

        return (handled);
    }
    public bool DoPaul(IFObject o)
    {
        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }
    public bool Do_I12_Bush(IFObject o)
    {
        if (I00_Coconut.Location != null && I00_Coconut.Location.Id == I12_Bushes.Id)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L12_Jungle, I12_Bushes_Coconut_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L12_Jungle, I12_Bushes_Coconut_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L12_Jungle, I12_Bushes_Coconut_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L12_Jungle, I12_Bushes_Coconut_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L12_Jungle, I12_Bushes_Coconut_05);
                }


            }

        }
        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }
    public bool Do_I15_Dry_Leaves(IFObject o)
    {
        if (I15_Leaf_Pile.Location.Id == I00_Zerotank.Id )
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L15_Slope, I15_Dry_Leaves_01 );
                }
                else if (val < 2)
                {
                    StoryOutput(L15_Slope, I15_Dry_Leaves_02 );
                }
                else if (val < 3)
                {
                    StoryOutput(L15_Slope, I15_Dry_Leaves_03 );
                }
                else if (val < 4)
                {
                    StoryOutput(L15_Slope, I15_Dry_Leaves_04 );
                }
                else if (val < 5)
                {
                    StoryOutput(L15_Slope, I15_Dry_Leaves_05 );
                }


            }

        }
        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }

    public bool Do_I00_Blaster_Box(IFObject o)
    {

        if (I00_Blaster_Box.Location.Id == I24_Shelf.Id && ST_Tekkno_Shelf_Active.Val > 0)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, I24_Blaster_Box_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, I24_Blaster_Box_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, I24_Blaster_Box_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, I24_Blaster_Box_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, I24_Blaster_Box_05);
                }

            }
        
        }
        return true;
    }

    public bool Do_I05_Green_Box(IFObject o)
    {

        if ( ( I05_Green_Box.Location.Id == L05_Stone_Path_Cave.Id || ST_New_Boxes_Grotto.Val == 1 ) &&  I05_Green_Box.IsClosed == true &&  I05_Red_Box.IsClosed == true)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L05_Stone_Path_Cave, I05_Boxes_01);
                    StoryOutput(L06_Cave, I06_Boxes_01);
                    if( I26_Oak_Door.IsClosed == false )
                        StoryOutput(L26_Lair, I26_Boxes_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L05_Stone_Path_Cave, I05_Boxes_02);
                    StoryOutput(L06_Cave, I06_Boxes_02);
                    if (I26_Oak_Door.IsClosed == false)
                        StoryOutput(L26_Lair, I26_Boxes_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L05_Stone_Path_Cave, I05_Boxes_03);
                    StoryOutput(L06_Cave, I06_Boxes_03);
                    if (I26_Oak_Door.IsClosed == false)
                        StoryOutput(L26_Lair, I26_Boxes_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L05_Stone_Path_Cave, I05_Boxes_04);
                    StoryOutput(L06_Cave, I06_Boxes_04);
                    if (I26_Oak_Door.IsClosed == false)
                        StoryOutput(L26_Lair, I26_Boxes_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L05_Stone_Path_Cave, I05_Boxes_05);
                    StoryOutput(L06_Cave, I06_Boxes_05);
                    if (I26_Oak_Door.IsClosed == false)
                        StoryOutput(L26_Lair, I26_Boxes_05);
                }

            }

        }
        return true;
    }
    public bool Do_I00_Parotti(IFObject o)
    {
        if (I00_Parotti.Location.Id == I24_Perch.Id)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, I24_Parrot_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, I24_Parrot_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, I24_Parrot_Routine_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, I24_Parrot_Routine_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, I24_Parrot_Routine_05);
                }


            }

        }
        else if ( I00_Parotti.Location.Id == Hero.Id )
        {
            if( Hero.Id == L06_Cave.Id && ST_Poetry_Sentence1.Val == 0 )
            {
                int val = Helper.RandomNumber(0, 15);
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_03_Door);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_05_Door);
                }
            }
            else if (Hero.Id == L06_Cave.Id && ST_Poetry_Sentence2.Val == 0 )
            {
                int val = Helper.RandomNumber(0, 15);
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_01_Hole);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_04_Hole);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_05);
                }
            }
            else if ( Hero.Id == L09_Ship_Below_Deck.Id && ST_Poetry_Sentence3.Val == 0 && I00_Drift_Bottle.Location.Id == I09_Tub.Id)
            {
                int val = Helper.RandomNumber(0, 15);
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_03_Bottle);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_04_Bottle);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_05);
                }

            }
            else
            {
                int val = Helper.RandomNumber(0, 30);
                if (val < 1)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_03_Bottle);
                }
                else if (val < 4)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_04_Bottle);
                }
                else if (val < 5)
                {
                    StoryOutput(L24_Treehouse, Hero_Parrot_Routine_05);
                }

            }
        }
        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }

    public bool Do_I06_Oak_Door(IFObject o)
    {
        if (I00_Flashlight.Location.Id == Hero.Id && SC_Found_Sentence1.Active == false)
        {
            int val = Helper.RandomNumber(0, 10);
            {
                if (val < 1)
                {
                    StoryOutput(L06_Cave, I06_Door_Flashed01);
                }
                else if (val < 2)
                {
                    StoryOutput(L06_Cave, I06_Door_Flashed02);
                }
                else if (val < 3)
                {
                    StoryOutput(L06_Cave, I06_Door_Flashed03);
                }
                else if (val < 4)
                {
                    StoryOutput(L06_Cave, I06_Door_Flashed04);
                }

            }
        }
       return true;
    }
    public bool Do_I31_Sand(IFObject o)
    {
        if (I00_Mussel.Location.Id == I00_Zerotank.Id )
        {
            int val = Helper.RandomNumber(0, 10);
            {
                if (val < 1)
                {
                    StoryOutput(L31_Under_Water, Do_I00_Mussel_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L31_Under_Water, Do_I00_Mussel_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L31_Under_Water, Do_I00_Mussel_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L31_Under_Water, Do_I00_Mussel_04);
                }

            }
        }
        return true;
    }
    public bool Do_I11_Trees(IFObject o)
    {
        if (I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North > 0 )
        {
            int val = Helper.RandomNumber(0, 10);
            {
                if (val < 1)
                {
                    StoryOutput(L11_Jungle, I11_Trees_Flashed01);
                }
                else if (val < 2)
                {
                    StoryOutput(L11_Jungle, I11_Trees_Flashed02);
                }
                else if (val < 3)
                {
                    StoryOutput(L11_Jungle, I11_Trees_Flashed03);
                }
                else if (val < 4)
                {
                    StoryOutput(L11_Jungle, I11_Trees_Flashed04);
                }

            }
        }
        return true;
    }
    public bool Do_Door(IFObject o)
    {
        if (I27_Door.IsClosed == true)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_05);
                }


            }

        }
        else
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_101);
                }
                else if (val < 2)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_102);
                }
                else if (val < 3)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_103);
                }
                else if (val < 4)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_104);
                }
                else if (val < 5)
                {
                    StoryOutput(L27_Shaft, I27_Door_Routine_105);
                }


            }
        }

        return true;

    }

    public bool Do_I00_Monkey(IFObject o)
    {

        if (I00_Monkey.Location.Id == L24_Treehouse.Id)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (ST_Monkey_Exhausted.Val > 0)
                {
                    if (val < 1)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_101);
                    }
                    else if (val < 2)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_102);
                    }
                    else if (val < 3)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_103);
                    }
                    else if (val < 4)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_104);
                    }
                    else if (val < 5)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_105);
                    }

                }
                else if (ST_Tekkno_Shelf_Active.Val > 0)
                {
                    if (val < 1)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Tekkno_101);
                    }
                    else if (val < 2)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Tekkno_102);
                    }
                    else if (val < 3)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Tekkno_103);
                    }
                    else if (val < 4)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Tekkno_104);
                    }
                    else if (val < 5)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Tekkno_105);
                    }

                }
                else
                {

                    if (val < 1)
                    {
                        if( I00_Smartwatch.Location.Id == I00_Monkey.Id )
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_01);
                        else
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_01a);

                    }
                    else if (val < 2)
                    {
                        if (I00_Smartwatch.Location.Id == I00_Monkey.Id)
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_02);
                        else
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_02a);
                    }
                    else if (val < 3)
                    {
                        if (I00_Smartwatch.Location.Id == I00_Monkey.Id)
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_03);
                        else
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_03a);
                    }
                    else if (val < 4)
                    {
                        StoryOutput(L24_Treehouse, I00_Monkey_Routine_04);
                    }
                    else if (val < 5)
                    {
                        if (I00_Smartwatch.Location.Id == I00_Monkey.Id)
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_05);
                        else
                            StoryOutput(L24_Treehouse, I00_Monkey_Routine_05a);
                    }
                }

            }

        }

        if (ST_Monkey_Exhausted.Val > 0)
        {
            ST_Monkey_Exhausted.Val--;
        }
        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }
    public bool Do_I00_Big_Zombie(IFObject o)
    {
        if (ST_Big_Zombie.Val == 0)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I19_Big_Zombie_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I19_Big_Zombie_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I19_Big_Zombie_Routine_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I19_Big_Zombie_Routine_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I19_Big_Zombie_Routine_05);
                }


            }

        }
        else if (ST_Big_Zombie.Val == 100)
        {
            StoryOutput(L19_Inside_Pirates_Lair, I00_Big_Zombie_To_L18_Leave);
            StoryOutput(L18_Outside_Pirates_Lair, I00_Big_Zombie_To_L18_Arrive);
            CG.TransferObject(I00_Big_Zombie, L18_Outside_Pirates_Lair);
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
            I00_Big_Zombie.ResetDescriptionLoc();
            ST_Big_Zombie.Val = 101;
        }
        else if (ST_Big_Zombie.Val == 101)
        {
            StoryOutput(L18_Outside_Pirates_Lair, I00_Big_Zombie_To_L11_Leave);
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L11_Arrive);
            CG.TransferObject(I00_Big_Zombie, L11_Jungle);
            ST_Big_Zombie.Val = 102;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 102)
        {
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L12_Leave);
            StoryOutput(L11_Jungle, I00_Big_Zombie_To_L12_Arrive);
            CG.TransferObject(I00_Big_Zombie, L12_Jungle);
            ST_Big_Zombie.Val = 103;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 103)
        {
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L13_Leave);
            StoryOutput(L11_Jungle, I00_Big_Zombie_To_L13_Arrive);
            CG.TransferObject(I00_Big_Zombie, L13_Jungle);
            ST_Big_Zombie.Val = 104;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 104)
        {
            StoryOutput(L11_Jungle, I00_Big_Zombie_To_L14_Leave);
            StoryOutput(L14_Jungle_Clearing, I00_Big_Zombie_To_L14_Arrive);
            CG.TransferObject(I00_Big_Zombie, L14_Jungle_Clearing);
            ST_Big_Zombie.Val = 105;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 105)
        {
            if (Hero.Location.Id == L14_Jungle_Clearing.Id)
            {
                // Hier kommt die Glitsch-Szene
                if (ST_Grass_Slippery.Val == 1 && ST_String_Palms.Val > 0)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_Slippery_String);

                }
                else if (ST_Grass_Slippery.Val == 1)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_Slippery_Solo);

                }
                else if (ST_Grass_Slippery.Val >= 10 && ST_String_Palms.Val > 0 && I00_Zombie_Arm.Location.Id == I00_Zerotank.Id)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_Slime_String);
                    CG.TransferObject(I00_Zombie_Arm, LocRef.Under, I14_Bushes);
                    CG.TransferObject(I00_Smartwatch, LocRef.At, I00_Zombie_Arm);
                    I14_Bushes.IsInvisibleBelow = true;
                    I14_Bushes.AddProperties(Property.searchable);
                    I00_Smartwatch.AddProperties(Property.takeable);
                    I00_Big_Zombie.AddDescription(() => Examine_I00_Big_Zombie2);
                    GG.SetScoreToken(SC_Arm_Lost);
                }
                else if (ST_Grass_Slippery.Val >= 10 && ST_String_Palms.Val == 0)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_Slime_String_No_String);


                }
                else if (ST_Grass_Slippery.Val >= 10 && ST_String_Palms.Val > 0 && I00_Zombie_Arm.Location.Id != I00_Zerotank.Id)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_Slime_String_No_Arm);


                }
                else if (ST_String_Palms.Val == 1)
                {
                    StoryOutput(L14_Jungle_Clearing, Big_Zombie_Run_String_Solo);

                }
                else
                {
                    StoryOutput(L14_Jungle_Clearing, I00_Big_Zombie_To_L11_again_Leave);

                }
            }
            else
            {
                StoryOutput(L14_Jungle_Clearing, I00_Big_Zombie_To_L11_again_Leave);
            }
            StoryOutput(L11_Jungle, I00_Big_Zombie_To_L11_again_Arrive);
            CG.TransferObject(I00_Big_Zombie, L11_Jungle);
            ST_Big_Zombie.Val = 106;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 106)
        {
            StoryOutput(L11_Jungle, I00_Big_Zombie_To_L13_again_Leave);
            StoryOutput(L12_Jungle, I00_Big_Zombie_To_L13_again_Arrive);
            CG.TransferObject(I00_Big_Zombie, L13_Jungle);
            ST_Big_Zombie.Val = 107;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 107)
        {
            StoryOutput(L12_Jungle, I00_Big_Zombie_To_L12_again_Leave);
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L12_again_Arrive);
            CG.TransferObject(I00_Big_Zombie, L11_Jungle);
            ST_Big_Zombie.Val = 108;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 108)
        {
            StoryOutput(L12_Jungle, I00_Big_Zombie_To_L11_again_Leave);
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L11_again_Arrive);
            CG.TransferObject(I00_Big_Zombie, L11_Jungle);
            ST_Big_Zombie.Val = 109;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }
        else if (ST_Big_Zombie.Val == 109)
        {
            StoryOutput(L13_Jungle, I00_Big_Zombie_To_L18_again_Leave);
            StoryOutput(L18_Outside_Pirates_Lair, I00_Big_Zombie_To_L18_Arrive);
            CG.TransferObject(I00_Big_Zombie, L18_Outside_Pirates_Lair);
            ST_Big_Zombie.Val = 101;
            // StoryOutput("##" + GG.IFInputList.CurrentIndex().ToString() + ". " + I00_Big_Zombie.Location.LocationProp.DescShort());
        }

        // StoryOutput( o, "Paul sah sich nervös um");
        return true;
    }
    public bool DoSkeletons(IFObject o)
    {
        bool dance = false;

        if( CG.LastOrder != null )
        {
            if( Hero.Location.Id != L34_Valley_Stoneplate.Id || ST_Dance.Val >= 1000 )
            {

            }
            else if( CG.LastOrder.Id == O_Stomp_Solo.Id )
            {
                if(ST_Dance.Val == 0 )
                {
                    StoryOutput(Skeleton_Dance01);
                    ST_Dance.Val = 1;
                    dance = true;
                }
                else
                {
                    StoryOutput(Skeleton_Dance_Wrong);
                    ST_Dance.Val = 0;
                    dance = true;

                }
            }
            else if (CG.LastOrder.Id == O_Turn_Solo.Id || ( CG.LastOrder.Id == O_Turn.Id && CG.LastOrder.Object1.Id == Hero.Id ) )
            {
                if (ST_Dance.Val == 1)
                {
                    StoryOutput(Skeleton_Dance02);
                    ST_Dance.Val = 2;
                    dance = true;
                }
                else
                {
                    StoryOutput(Skeleton_Dance_Wrong);
                    ST_Dance.Val = 0;
                    dance = true;

                }
            }
            else if (CG.LastOrder.Id == O_Bow.Id || CG.LastOrder.Id == O_Bow2.Id)
            {
                if (ST_Dance.Val == 2)
                {
                    StoryOutput(Skeleton_Dance03);
                    ST_Dance.Val = 3;
                    dance = true;
                }
                else
                {
                    StoryOutput(Skeleton_Dance_Wrong);
                    ST_Dance.Val = 0;
                    dance = true;

                }
            }
            else if (CG.LastOrder.Id == O_Clap.Id)
            {
                if (ST_Dance.Val == 3)
                {
                    StoryOutput(Skeleton_Dance04);
                    ST_Dance.Val = 4;
                    ST_Treasure_Allowed.Val = 200;
                    ST_Dance.Val = 1000;
                    GG.SetScoreToken(SC_Danced_Well);
                    dance = true;
                }
                else
                {
                    StoryOutput(Skeleton_Dance_Wrong);
                    ST_Dance.Val = 0;
                    dance = true;

                }
            }
            else if( ST_Dance.Val > 0 )
            {
                StoryOutput(Skeleton_Confused);
                ST_Dance.Val = 0;
                dance = true;

            }

        }

        if( dance == false )
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput( L34_Valley_Stoneplate, I34_Skeletons_Routine_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L34_Valley_Stoneplate, I34_Skeletons_Routine_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L34_Valley_Stoneplate, I34_Skeletons_Routine_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L34_Valley_Stoneplate, I34_Skeletons_Routine_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L34_Valley_Stoneplate, I34_Skeletons_Routine_05);
                }


            }

        }
        return true;
    }
    public bool Do_I00_Angry_Zombie(IFObject o)
    {
        if (I00_Angry_Zombie.Location.Id != L16_Hill.Id) return false;

        int val = Helper.RandomNumber(0, 15);
        {
            if (val < 1)
            {
                StoryOutput(L16_Hill, I00_Angry_Zombie_Routine_01);
            }
            else if (val < 2)
            {
                StoryOutput(L16_Hill, I00_Angry_Zombie_Routine_02);
            }
            else if (val < 3)
            {
                StoryOutput(L16_Hill, I00_Angry_Zombie_Routine_03);
            }
            else if (val < 4)
            {
                StoryOutput(L16_Hill, I00_Angry_Zombie_Routine_04);
            }
            else if (val < 5)
            {
                StoryOutput(L16_Hill, I00_Angry_Zombie_Routine_05);
            }


        }
        return true;
    }
    public bool DoGeyser(IFObject o)
    {
        if (Hero.Location.Id != L35_Valley_Geyser.Id) return false;

        int val = Helper.RandomNumber(0, 15);
        {
            if (val < 1)
            {
                StoryOutput(L35_Valley_Geyser, L35_Geyser_Routine_01);
            }
            else if (val < 2)
            {
                StoryOutput(L35_Valley_Geyser, L35_Geyser_Routine_02);
            }
            else if (val < 3)
            {
                StoryOutput(L35_Valley_Geyser, L35_Geyser_Routine_03);
            }

        }
        return true;
    }
    public bool Do_I00_Dynamic_Ghostpirate(IFObject o)
    {
        if( I00_Dynamic_Ghostpirate.Location.Id == L06_Cave.Id )
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L06_Cave, I00_Dynamic_Ghostpirate_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L06_Cave, I00_Dynamic_Ghostpirate_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L06_Cave, I00_Dynamic_Ghostpirate_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L06_Cave, I00_Dynamic_Ghostpirate_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L06_Cave, I00_Dynamic_Ghostpirate_05);
                }


            }

        }
        return true;
    }
    public bool Do_I00_Ghostpirates(IFObject o)
    {
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L26_Lair, I00_Ghostpirates_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L26_Lair, I00_Ghostpirates_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L26_Lair, I00_Ghostpirates_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L26_Lair, I00_Ghostpirates_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L26_Lair, I00_Ghostpirates_05);
                }


            }

        }
        return true;
    }
    public bool Do_I00_Small_Zombie(IFObject o)
    {
        if( I00_Jacket.Location.Id == I00_Small_Zombie.Id )
        {
            int val = Helper.RandomNumber(0, 15);
            if (val < 1)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Jacket_01);
            }
            else if (val < 2)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Jacket_02);
            }
            else if (val < 3)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Jacket_03);
            }
            else if (val < 4)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Jacket_04);
            }
            else if (val < 5)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Jacket_05);
            }
        }
        else
        {
            {
                int val = Helper.RandomNumber(0, 15);
                if (val < 1)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Skull_01);
                }
                else if (val < 2)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Skull_02);
                }
                else if (val < 3)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Skull_03);
                }
                else if (val < 4)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Skull_04);
                }
                else if (val < 5)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Small_Zombie_Skull_05);
                }


            }

        }
        return true;
    }
    public bool Do_I00_Zombie_Horde(IFObject o)
    {
        if( ST_Tekkno_Silent.Val == 0)
        {
            int val = Helper.RandomNumber(0, 15);
            {
                if (val < 1)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_01_Tekkno);
                }
                else if (val < 2)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_02_Tekkno);
                }
                else if (val < 3)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_03_Tekkno);
                }
                else if (val < 4)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_04_Tekkno);
                }
                else if (val < 5)
                {
                    StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_05_Tekkno);
                }


            }

        }
        else
        {
            int val = Helper.RandomNumber(0, 15);
            if (val < 1)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_01);
            }
            else if (val < 2)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_02);
            }
            else if (val < 3)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_03);
            }
            else if (val < 4)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_04);
            }
            else if (val < 5)
            {
                StoryOutput(L19_Inside_Pirates_Lair, I00_Zombie_Horde_05);
            }

        }
        return true;
    }
    public bool Do_I23_Dr_Brown(IFObject o)
    {
        int val = Helper.RandomNumber(0, 15);

        if( ST_Brown_Know.Val > 0)
        {
            if (val < 1)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_01);
            }
            else if (val < 2)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_02);
            }
            else if (val < 3)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_03);
            }
            else if (val < 4)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_04);
            }
            else if (val < 5)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_05);
            }


        }
        else
        {
            if (val < 1)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_01U);
            }
            else if (val < 2)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_02U);
            }
            else if (val < 3)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_03U);
            }
            else if (val < 4)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_04U);
            }
            else if (val < 5)
            {
                StoryOutput(L23_Shed, I23_Dr_Brown_05U);
            }

        }
        return true;
    }


    bool DoOrder(IFOrder or, IFObject? ob1, IFObject? ob2, IFObject? ob3)
    {
        IFOrderSummary ifos = CreateOrder(or, ob1, ob2, ob3);
        return GG.Parser.DoParser(ifos);
    }

    IFOrderSummary CreateOrder(IFOrder or, IFObject? ob1, IFObject? ob2, IFObject? ob3)
    {
        IFOrderSummary ifos = new();
        ifos.Id = or.Id;
        ifos.Object1 = ob1;
        ifos.Object2 = ob2;
        ifos.Object3 = ob3;
        if (ob1 != null)
            ifos.ObjectId1 = ob1.Id;
        if (ob2 != null)
            ifos.ObjectId2 = ob2.Id;
        if (ob3 != null)
            ifos.ObjectId3 = ob3.Id;
        ifos.OrderCallback = or.OrderCallback;

        return ifos;
    }
    public bool DoGoBlockedCheck(ID start, Dir dir)
    {
        bool handled = false;

        if( start == L01_Beach.Id && dir == Dir.S)
        {
            StoryOutput(L01_Beach_Sea_Blocked );
            handled = true ;

        }
        else if (start == L07_Beach_Ship.Id && dir == Dir.E)
        {
            StoryOutput(L07_Beach_Ship_Blocked);
            handled = true;

        }

        return handled;
    }

    public bool TransferAToB( ID source, ID dest )
    {
        bool handled = true;

        foreach( IFObject ifo in GG.IFObjectList.Values)
        {
            if( ifo.Id == source && ifo.IsMoveable == true )
            {
                ifo.Id = dest;
            }
        }
        return handled; 
    }
    public bool DoPreGoCheck(ID start, Dir dir)
    {
        bool ok = true;

        if( start == L07_Beach_Ship.Id && dir == Dir.N)
        {
            StoryOutput(L07_Go_North_Fail);
            ok = false;
        }
        else if (start == L07_Beach_Ship.Id && dir == Dir.S)
        {
            StoryOutput(L07_Go_South_Fail);
            ok = false;
        }

        return ok;
    }
    public bool DoGoCheck(ID start, ID end, bool regularGo = false )
    {
        bool ok = true;

        try
        {
            // Außerhalb der else-if-Verschachtelung
            if (start == L04_Stone_Path.Id && end == L05_Stone_Path_Cave.Id && ST_Waterfall_Removed.Val > 0)
            {
                if (SC_Cave_Entered.Active == false)
                {
                    StoryOutput(Enter_L05_Cave_First);
                    CG.TransferObject(Hero, L05_Stone_Path_Cave);
                    ShowLocation();
                    StoryOutput(Enter_L05_Cave_First_A);
                    CG.TransferObject(I00_Suitcase, L05_Stone_Path_Cave);

                    ok = false;

                }
                GG.SetScoreToken(SC_Cave_Entered);
            }
            /*
            if (end == L02_Dunes.Id && ST_First_Dunes.Val == 0 && (ST_First_Clearing.Val > 0 || ST_First_Camp.Val > 0 ) )
            {
                StoryOutput(First_Entry_L02_Dunes_Intro);
                StoryOutput(First_Entry_L02_Dunes);
                CG.TransferObject(Hero, L02_Dunes);
                ShowLocation();
                ST_First_Dunes.Val = 1;
                ok = false;
            }
            if ( end == L14_Jungle_Clearing.Id && ST_First_Clearing.Val == 0 )
            {
                StoryOutput(First_Entry_L14_Jungle_Clearing_Intro);
                StoryOutput(First_Entry_L14_Jungle_Clearing);
                CG.TransferObject(Hero, L14_Jungle_Clearing );
                ShowLocation();
                ST_First_Clearing.Val = 1;
                ok = false;
            }
            if (end == L18_Outside_Pirates_Lair.Id && ST_First_Camp.Val == 0)
            {
                StoryOutput(First_Entry_L18_Pirates_Camp_Intro);
                StoryOutput(First_Entry_L18_Pirates_Camp);
                CG.TransferObject(Hero, L18_Outside_Pirates_Lair);
                ShowLocation();
                ST_First_Camp.Val = 1;
                ok = false;
            }
            */

            // Innerhalb der else-if-Verschachtelung
            if (start == L07_Beach_Ship.Id && end == L08_Ship_Deck.Id)
            {
                if (L08_Ship_Deck.LocationProp.Visited == true)
                {
                    DoOrder(O_Climb, I00_Rope_End, null, null);
                    ok = false;
                }
                else
                {
                    StoryOutput(Enter_L08_Fail);
                    ok = false;
                }
            }
            else if (start == L04_Stone_Path.Id && end == L05_Stone_Path_Cave.Id && ST_Waterfall_Removed.Val == 0)
            {
                StoryOutput(Enter_I04_Waterfall_Fail);
                if (ST_Waterfall_Try.Val == 0)
                {
                    StoryOutput(Enter_I04_Waterfall_Fail_Add);

                }
                ST_Waterfall_Try.Val = 1;
                ok = false;

            }
            else if (start == L26_Lair.Id && end == L14_Jungle_Clearing.Id)
            {
                if (L14_Jungle_Clearing.LocationProp.LocDir[(int)Dir.D] == 0)
                {
                    StoryOutput(Climb_Stairs_Clearing_Init);

                    CG.TransferObject(I14_Open_Stone_Statue, L14_Jungle_Clearing);
                    CG.TransferObject(I14_Stone_Statue, I00_Zerotank2);

                    L14_Jungle_Clearing.LocationProp.LocDir[(int)Dir.D] = L26_Lair.Id;

                    L14_Jungle_Clearing.AddDescLong(() => L14_Jungle_Clearing_Long2);
                }
                else
                {
                    StoryOutput(Climb_Stairs_Clearing);
                }
                CG.TransferObject(Hero, L14_Jungle_Clearing);
                ShowLocation();
                ok = false;
            }
            else if (start == L14_Jungle_Clearing.Id && end == L26_Lair.Id)
            {
                StoryOutput(Climb_Down_Stairs_Clearing);
                CG.TransferObject(Hero, L26_Lair);
                ShowLocation();
                ok = false;
            }
            else if (start == L05_Stone_Path_Cave.Id && end == L06_Cave.Id && ST_Cave_Entered.Val == 0)
            {
                StoryOutput(Enter_L06_Cave);
                StoryOutput(Enter_L06_Cave_02);
                CG.TransferObject(Hero, L06_Cave);
                ShowLocation();

                ST_Cave_Entered.Val = 1;
                ok = false;

            }
            else if (end == L05_Stone_Path_Cave.Id && ST_New_Boxes_Grotto.Val == 1)
            {
                ST_New_Boxes_Grotto.Val = 2;
                StoryOutput(Cave_Entry_Boxes);
                CG.TransferObject(I05_Green_Box, L05_Stone_Path_Cave);
                CG.TransferObject(I05_Red_Box, L05_Stone_Path_Cave);
                CG.TransferObject(Hero, L05_Stone_Path_Cave);
                ShowLocation();
                ok = false;
            }
            else if (start == L08_Ship_Deck.Id && end == L07_Beach_Ship.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb_Down, I08_Rope, null, null);
                Handle_I08_Rope(order2);
                ok = false;
            }
            else if (start == L09_Ship_Below_Deck.Id && end == L08_Ship_Deck.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb, I09_Ladder, null, null);
                Handle_I09_Ladder(order2);
                ok = false;
            }
            else if (start == L12_Jungle.Id && end == L24_Treehouse.Id)
            {
                if (I12_Tree.Location.Id == L12_Jungle.Id)
                {
                    IFOrderSummary order2 = CreateOrder(O_Climb, I12_Tree, null, null);
                    Handle_I12_Tree(order2);
                    ok = false;
                }
            }
            else if (start == L24_Treehouse.Id && end == L12_Jungle.Id)
            {
                if (ST_Tekkno_Shelf_Active.Val > 0 )
                {
                    StoryOutput(Deactivate_Blaster_Box);
                    ST_Tekkno_Shelf_Active.Val = 0;
                }
                StoryOutput(Climb_L24_Treehouse_Down);
                CG.TransferObject(Hero, L12_Jungle);
                ShowLocation();
                ok = false;
            }
            else if (start == L03_Bay.Id && end == L21_Boat_Shore.Id && regularGo == true )
            {
                DoOrder(O_Climb_In, I03_Boat, null, null);

                ok = false;
            }
            else if (start == L21_Boat_Shore.Id && end == L03_Bay.Id && regularGo == true )
            {
                DoOrder(O_Climb_Out, I21_Boat, null, null);
                ok = false;
            }
            else if (start == L15_Slope.Id && end == L16_Hill.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb, I15_Slope, null, null);
                Handle_I15_Slope(order2);
                ok = false;
            }
            else if (start == L31_Under_Water.Id && end == L22_Boat_Sea.Id)
            {
                StoryOutput(Emerge_Water_Ok);
                if (I00_Mussel.Location.Id == I00_Zerotank.Id)
                {
                    StoryOutput(Emerge_Water_Mussel);
                }

                CG.TransferObject(Hero, L22_Boat_Sea);
                foreach (IFObject ifo in GG.IFObjectList.Values)
                {
                    if (ifo.Location != null && ifo.Location.Id == I00_Zerotank4.Id)
                    {
                        CG.TransferObject(ifo, Hero);

                        if (ifo.IsDressable)
                        {
                            DoOrder(O_Dress, ifo, null, null);
                        }
                    }
                }
                ShowLocation();
                ok = false;
            }
            else if (start == L16_Hill.Id && end == L20_Lookout.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb, I16_Lookout, null, null);
                Handle_I16_Lookout(order2);
                ok = false;
            }
            else if (start == L16_Hill.Id && end == L15_Slope.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb, I16_Slope, null, null);
                Handle_I16_Slope(order2);
                ok = false;
            }
            else if (start == L16_Hill.Id && end == L17_River.Id)
            {
                ST_Mountain_Visited.Val = 1;
                ok = true;
            }
            else if ( start == L03_Bay.Id && end == L21_Boat_Shore.Id )
            {
                L03_Bay.TargetSouthwest(L21_Boat_Shore );

            }
            else if (start == L21_Boat_Shore.Id && end == L22_Boat_Sea.Id)
            {
                DoOrder(O_Paddle_Solo, null, null, null);
                ok = false;
            }
            else if (start == L22_Boat_Sea.Id && end == L21_Boat_Shore.Id)
            {
                DoOrder(O_Paddle_Solo, null, null, null);
                ok = false;
            }
            else if (start == L22_Boat_Sea.Id && end == L31_Under_Water.Id)
            {
                DoOrder(O_Jump, I22_Sea, null, null);
                ok = false;
            }
            else if (start == L22_Boat_Sea.Id && end == L21_Boat_Shore.Id && I00_Makeshift_Paddle.Location.Id == Hero.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Paddle, I00_Makeshift_Paddle, null, null);
                Handle_I00_Makeshift_Paddle(order2);
                ok = true;
            }
            else if (start == L26_Lair.Id && end == L27_Shaft.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Climb, I26_Ladder, null, null);
                Handle_I26_Ladder(order2);
                ok = false;
            }
            else if (start == L27_Shaft.Id && end == L28_Alien_HQ.Id && I27_Door.IsClosed == true)
            {
                IFOrderSummary order2 = CreateOrder(O_Open, I27_Door, null, null);
                Handle_I27_Door(order2);
                if (ST_New_Boxes_Grotto.Val == 0)
                {
                    ST_New_Boxes_Grotto.Val = 1;
                }
                /*
                if( I27_Door.IsClosed == false )
                {
                    CG.TransferObject(Hero, L28_Alien_HQ);
                    StoryOutput(L28_Alien_HQ.LocationProp.DescLong());
                }
                */
                ok = false;
            }
            else if (start == L27_Shaft.Id && end == L28_Alien_HQ.Id && I27_Door.IsClosed == false && ST_Alien_HQ_Visit.Val == 0)
            {
                StoryOutput(Enter_Alien_HQ);

                ST_Alien_HQ_Visit.Val = 1;
                // Richtig, hier kein ok = false;
            }
            else if ((I36_Winch_Line_End.Location.Id == Hero.Id || I00_Extended_Winch_Line_End.Location.Id == Hero.Id) && end == L04_Stone_Path.Id)
            {
                StoryOutput(Walk_Line_End_Path);
                ok = false;
            }
            else if (start == L03_Bay.Id && end == L04_Stone_Path.Id && ST_Waterfall_Removed.Val == 1)
            {
                ST_Waterfall_Removed.Val = 2;
                StoryOutput(Cave_Entrance_Intro);
                CG.TransferObject(Hero, L04_Stone_Path);
                ShowLocation();
                ok = false;
            }
            else if ((I36_Winch_Line_End.Location.Id == Hero.Id ) && end == L02_Dunes.Id)
            {
                StoryOutput(Walk_Line_End_Dunes);
                ok = false;
            }
            else if ((I00_Extended_Winch_Line_End.Location.Id == Hero.Id ) && ( end == L11_Jungle.Id || end == L12_Jungle.Id || end == L13_Jungle.Id ) )
            {
                StoryOutput(Walk_Line_End_Jungle);
                ok = false;
            }
            else if (start == L11_Jungle.Id && end == L32_Crevice.Id)
            {
                if (I00_Treasure_Map.Location.Id == Hero.Id)
                {
                    StoryOutput(Find_Path);
                    CG.TransferObject(Hero, L32_Crevice);
                    GG.SetScoreToken(SC_Crevice_Found);
                    ShowLocation();
                }
                else
                {
                    StoryOutput(Fail_Path);
                    ST_Path_Crevice_Try.Val = 1;
                    ShowLocation();
                }
                ok = false;
            }
            if( ok == true )
            {
                DoWinchLine(start, end );

            }
        }
        catch // ( Exception ex )
        {

        }
        return ok;
    }

    public bool DoWinchLine(ID start, ID end)
    {
        if (        ( I36_Winch_Line_End.Location.Id == Hero.Id)
                || ( I36_Winch_Line_End.Location.Id == L03_Bay.Id && (end == L03_Bay.Id || end == L01_Beach.Id || end == L07_Beach_Ship.Id || end == L36_Small_Hill.Id ) )
                || (I36_Winch_Line_End.Location.Id == L01_Beach.Id && (end == L01_Beach.Id || end  == L07_Beach_Ship.Id || end == L36_Small_Hill.Id))
                    || (I36_Winch_Line_End.Location.Id == L07_Beach_Ship.Id && (end == L07_Beach_Ship.Id || end == L36_Small_Hill.Id))
                    || (I36_Winch_Line_End.Location.Id == L36_Small_Hill.Id && (end == L36_Small_Hill.Id))
        )
        {
            if (end == L36_Small_Hill.Id || end == L07_Beach_Ship.Id || end == L01_Beach.Id || end == L03_Bay.Id || end == L21_Boat_Shore.Id || end == L22_Boat_Sea.Id)
            {
                CG.TransferObject(I00_Line, end);
            }
            if (end == L21_Boat_Shore.Id || end == L22_Boat_Sea.Id)
            {
                I00_Line.AddDescriptionLoc(() => LocDesc_I00_Line_In_Boat);

            }
            else if (end == L31_Under_Water.Id)
            {
                I00_Extended_Winch_Line.AddDescriptionLoc(() => LocDesc_I00_Line_In_Sea);

            }
            else
            {
                I00_Line.AddDescriptionLoc(() => LocDesc_I00_Line_In_Location);

            }
        }
        if ((I00_Extended_Winch_Line_End.Location.Id == Hero.Id)
                || (I00_Extended_Winch_Line_End.Location.Id == L03_Bay.Id && (end == L03_Bay.Id || end == L01_Beach.Id || end == L07_Beach_Ship.Id || end == L36_Small_Hill.Id ))
                || (I00_Extended_Winch_Line_End.Location.Id == L01_Beach.Id && (end == L01_Beach.Id || end == L07_Beach_Ship.Id || end == L36_Small_Hill.Id))
                || (I00_Extended_Winch_Line_End.Location.Id == L07_Beach_Ship.Id && (end == L07_Beach_Ship.Id || end == L36_Small_Hill.Id))
                || (I00_Extended_Winch_Line_End.Location.Id == L36_Small_Hill.Id && (end == L36_Small_Hill.Id))
          )
        {
            if (end == L36_Small_Hill.Id || end == L07_Beach_Ship.Id || end == L01_Beach.Id || end == L03_Bay.Id || end == L21_Boat_Shore.Id || end == L22_Boat_Sea.Id)
            {
                CG.TransferObject(I00_Extended_Winch_Line, end);
            }
            CG.TransferObject(I00_Line, I00_Zerotank2);
            if (end == L21_Boat_Shore.Id || end == L22_Boat_Sea.Id)
            {
                I00_Extended_Winch_Line.AddDescriptionLoc(() => LocDesc_I00_Extended_Line_In_Boat);

            }
            else if (end == L31_Under_Water.Id)
            {
                I00_Extended_Winch_Line.AddDescriptionLoc(() => LocDesc_I00_Extended_Line_In_Sea);

            }
            else
            {
                I00_Extended_Winch_Line.AddDescriptionLoc(() => LocDesc_I00_Extended_Line_In_Location);
            }
        }
        return true;
    }

    public bool Handle_Indoor_Caribic(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Examine.Id || order.Id == O_Smell.Id )
        {
            StoryOutput(Indoor_Caribic_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_Outdoor_Caribic(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id)
        {
            StoryOutput(Outdoor_Caribic_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_Outdoor_Wind(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id || order.Id == O_Touch.Id)
        {
            StoryOutput(Outdoor_Wind_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_Outdoor_Ground(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id || order.Id == O_Touch.Id)
        {
            StoryOutput(Outdoor_Ground_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_Outdoor_Sky(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id || order.Id == O_Touch.Id)
        {
            StoryOutput(Outdoor_Sky_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_Indoor_Ground(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id || order.Id == O_Touch.Id)
        {
            StoryOutput(Indoor_Ground_Desc);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I_Dial(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id)
        {
            StoryOutput(Dial_Desc);
            StoryOutput(Helper.Insert(Dial_Desc_Number, ST_Dial_Number.Val.ToString()));
            handled = true;
        }
        else if (order.Id == O_Turn_To_Number.Id)
        {
            if (order.Object2.IsCountable == false)
            {
                StoryOutput(Turn_Number_Fail3);

            }
            else if (order.Object2.Count < 1 || order.Object2.Count > 10)
            {
                StoryOutput(Turn_Number_Fail2);
            }
            else
            {
                ST_Dial_Number.Val = order.Object2.Count;
                StoryOutput(Helper.Insert(Turn_Number, Hero, ST_Dial_Number.Val.ToString()));
            }
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I_CL_Door(IFOrderSummary order)
    {
        bool handled = false;

        return (handled);
    }
    public bool Handle_I_CL_Drawer(IFOrderSummary order)
    {
        bool handled = false;

  
        return (handled);
    }

    public bool Handle_IUI01_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_IUI01_Path_Fail);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_IUI02_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoSouth(order);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_IUI03_Path(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Follow.Id )
        {
            DoNorth(order);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_IUI01_User_Interfaces(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id || order.Id == O_Press.Id )
        {
            StoryOutput(Press_UI_Proper);
            handled = true;
        }
        else if( order.Id == O_Move.Id)
        {
            StoryOutput(Move_UI_Proper);
            handled = true;

        }

        return (handled);
    }

    public bool Handle_IUI02_User_Interfaces(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id || order.Id == O_Press.Id)
        {
            StoryOutput(Press_UI_Great);
            handled = true;
        }
        else if (order.Id == O_Move.Id)
        {
            StoryOutput(Move_UI_Great);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_IUI00_Key(IFOrderSummary order)
    {
        bool handled = false;

        if (( order.Id == O_Pull.Id || order.Id == O_Take.Id) && IUI00_Key.Location.Id == IUI01_Anthill.Id  )
        {

            StoryOutput(Take_Key);
            IUI00_Key.ResetDescriptionLoc();
            CG.TransferObject(IUI00_Key, Hero);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_IUI01_Oaktree(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id) )
        {

            StoryOutput( Climb_Tree_Fail);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_IUI01_Anthill(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Dig.Id ))
        {

            StoryOutput(Dig_Anthill_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_IUI01_Ants(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Stroke.Id || order.Id == O_Touch.Id ))
        {

            StoryOutput(Touch_Ants_Fail);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Ants_Fail);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_IUI02_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id )
        {

            StoryOutput(Open_Door_Fail);
            handled = true;
        }
        else if( order.Id == O_Knock.Id || order.Id == O_Knock_On.Id)
        {
            StoryOutput(Knock_Door);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_IUI02_Gingerbread(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Eat.Id || order.Id == O_Break.Id ) )
        {

            StoryOutput(Eat_Gingerbread);
            if( ST_Witch.Val == 0 )
            {
                StoryOutput(Eat_Gingerbread_Witch01);
            }
            else if (ST_Witch.Val == 1)
            {
                StoryOutput(Eat_Gingerbread_Witch02);
            }
            else if (ST_Witch.Val == 2)
            {
                StoryOutput(Eat_Gingerbread_Witch03);
            }
            else if (ST_Witch.Val == 3)
            {
                StoryOutput(Eat_Gingerbread_Witch04);
            }
            else
                {
                    StoryOutput(Eat_Gingerbread_Witch05);
                }

            handled = true;

            ST_Witch.Val++;
        }

        return (handled);
    }
    public bool Handle_I00_Algae(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Rub_At.Id || order.Id == O_Grease_At.Id || order.Id == O_Grease_With.Id || order.Id == O_Put_At.Id || order.Id == O_Put_On.Id) && order.ObjectId2 == I00_Neopren_Suit.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Grease_With, I00_Neopren_Suit, I00_Algae, null);
            handled = Handle_I00_Neopren_Suit(order2);
        }
        else if (order.Id == O_Take.Id)
        {
            // NW
            StoryOutput(Take_I00_Algae);
            CG.TransferObject(I00_Algae, Hero);
            GG.SetScoreToken(SC_Algae_Taken);
            I00_Algae.ResetDescriptionLoc();

            handled = true;
        }
        else if ( order.Id == O_Drop.Id )
        {
            StoryOutput(Drop_I00_Neopren_Suit);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Angry_Zombie(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id )
        {
            if( ST_Zombie_Talk.Val == 0 )
            {
                StoryOutput(Talk_I00_Angry_Zombie_Fail);
                ST_Zombie_Talk.Val++;
            }
            else if( ST_Zombie_Talk.Val == 1)
            {
                StoryOutput(Talk_I00_Angry_Zombie_Fail2);
                ST_Zombie_Talk.Val++;
            }
            else
            {
                StoryOutput(Talk_I00_Angry_Zombie_Fail3);

            }
            handled = true;
        }
        else if (order.Id == O_Kiss.Id)
        {
            StoryOutput(Kiss_I00_Angry_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Fire.Id)
        {
            if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id) && I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Angry_Zombie_Fail);

            }
            else if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id))
            {
                StoryOutput(Shoot_I00_Zombie_Fail2);
            }
            else if (I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Zombie_Fail3);
            }
            else
            {
                StoryOutput(Shoot_I00_Zombie_Fail4);

            }

            handled = true;
        }
        else if (order.Id == O_Listen_To.Id || order.Id == O_Listen.Id )
        {
            StoryOutput(Listen_I00_Angry_Zombie );
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Arrow(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Pull.Id || order.Id == O_Pull_Out.Id || ( order.Id == O_Pull_Out_Of.Id && order.ObjectId2 == I16_Mast.Id ) || order.Id == O_Pull_Off.Id || order.Id == O_Pull_Out.Id || order.Id == O_Take.Id  || ( order.Id == O_Pull_From.Id && order.ObjectId2 == I16_Mast.Id)) && I00_Arrow.Location.Id == I16_Mast.Id)
        {   
            StoryOutput(Pull_I00_Arrow);
            CG.TransferObject(I00_Arrow, Hero);
            CG.TransferObject(I00_Note, Hero);
            I00_Arrow.ResetDescriptionLoc();
            I00_Note.ResetDescriptionLoc();
            I00_Arrow.IsPulloutable = false;
            I00_Arrow.IsPulloutableP1 = false;
            I00_Arrow.IsPulloutableP2 = false;
            I00_Arrow.IsThrowable = true;
            I00_Arrow.IsThrowableP1 = true;
            I00_Arrow.IsThrowableP2 = true;
            I00_Arrow.IsShootable = true;
            I00_Arrow.IsShootableP1 = true;
            I00_Arrow.IsShootableP2 = true;
            GG.SetScoreToken(SC_Arrow_Note_Pulled);
            handled = true;
        }
        else if (order.Id == O_Take.Id && I00_Arrow.Location.Id == I16_Mast.Id)
        {
            StoryOutput(Take_I00_Arrow_Fail);
            handled = true;
        }
        else if (order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Push_To.Id || order.Id == O_Push_With.Id || order.Id == O_Move.Id || order.Id == O_Move_With.Id)
        {
            StoryOutput(Pull_I00_Arrow_Fail);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Fixate_With.Id || order.Id == O_Tie_With.Id) && order.Object2.Id == I00_String.Id)
        {
            Action_Tie_Arrow_String();
            handled = true;
        }
        else if ((order.Id == O_Put_In.Id) && order.Object2.Id == I00_Bow.Id)
        {
            StoryOutput(Load_I00_Arrow_Bow);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && order.Object2.Id == I00_Blaster_Box.Id && I00_Blaster_Box.Location.Id == I19_Pole.Id )
        {
            StoryOutput(Shoot_I00_Arrow_Boom_Box);
            handled = true;
        }
        else if ( order.Id == O_Shoot_With_At.Id && ST_L07_Rope_Pulled.Val > 0 )
        {
            StoryOutput(Shoot_I00_No_Arrow);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && order.Object2.Id == I00_Rope_End.Id)
        {
            if (I00_Bow.Location.Id != Hero.Id)
            {
                StoryOutput(Shoot_I00_Arrow_No_Bow);
                handled = true;
            }
            else if (ST_L07_Rope_Pulled.Val > 0)
            {
                StoryOutput(Shoot_I00_Arrow_Notagain);
                handled = true;
            }
            else
            {
                StoryOutput(Shoot_I00_Arrow_Missing, order.Object2);
                handled = true;

            }
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && (order.ObjectId2 == I14_Stone_Statue.Id || order.ObjectId2 == I14_Open_Stone_Statue.Id))
        {
            StoryOutput(Shoot_I00_Arrow_String_Stone_Figure);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id)
        {
            if (I00_Bow.Location.Id != Hero.Id)
            {
                StoryOutput(Shoot_I00_Arrow_No_Bow);
                handled = true;
            }
            else
            {
                StoryOutput(Shoot_I00_Arrow_Missing, order.Object2);
                handled = true;

            }
        }
        else if (order.Id == O_UseW.Id && order.Object2.Id == I00_Bow.Id)
        {
            StoryOutput(Use_I00_Arrow_Bow);
            handled = true;

        }
        else if (order.Id == O_Put_In.Id && order.Object2.Id == I00_Bamboo_Stick.Id)
        {
            StoryOutput(Put_Arrow_Stick);
            handled = true;

        }
        else if (order.Id == O_Throw_At.Id && order.Object2.Id == I00_Rope_End.Id)
        {
            StoryOutput(Throw_I00_Arrow_Ropeend_Fail);
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Rope_End.Id)
        {
            handled = DoOrder(O_Tie_With, I00_Rope_End, I00_Arrow, null);
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I36_Winch_Line_End.Id)
        {
            handled = DoOrder(O_Tie_With, I36_Winch_Line_End, I00_Arrow, null);
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Extended_Winch_Line_End.Id)
        {
            handled = DoOrder(O_Tie_With, I00_Extended_Winch_Line_End, I00_Arrow, null);
        }
        else if (order.Id == O_Fire.Id)
        {
            StoryOutput(Shoot_I00_Arrow_Target);
            handled = true;

        }
        else if (order.Id == O_Shoot_With_At.Id && (order.Object2.Id == I07_Shipwreck.Id || order.Object2.Id == I07_Bow.Id))
        {
            StoryOutput(Shoot_I00_Arrow_Bow_Fail);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && (order.ObjectId2 == I00_Blaster_Box.Id ))
        {
            StoryOutput(Shoot_I00_Arrow_Boom_Box_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && (order.ObjectId2 == I23_Dr_Brown.Id))
        {
            StoryOutput(Give_I00_Arrow_Brown_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Arrow_Cord(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Shoot_With_At.Id && order.Object2.Id == I00_Rope_End.Id)
        {
            if (I00_Bow.Location.Id != Hero.Id)
            {
                StoryOutput(Shoot_I00_Arrow_No_Bow);
                handled = true;
            }
            else if (ST_L07_Rope_Pulled.Val > 0)
            {
                StoryOutput(Shoot_I00_Arrow_Notagain);
                handled = true;
            }
            else
            {
                StoryOutput(Shoot_I00_Arrow_String_Ok);
                CG.TransferObject(I00_Arrow_Cord, L07_Beach_Ship);
                I00_Arrow_Cord.AddDescriptionLoc(() => LocDesc_I00_Arrow_Cord);
                I00_Arrow_Cord.AddDescription(() => Examine_I00_Arrow_Cord2);
                ST_L07_Rope_Pulled.Val = 1;
                GG.SetScoreToken( SC_Rope_End_Shot );
                I00_Arrow_Cord.IsShootable = false;
                I00_Arrow_Cord.IsShootableP2 = false;
                I00_Arrow_Cord.IsShootableP1 = false;
                I00_Arrow_Cord.IsThrowable = false;
                I00_Arrow_Cord.IsThrowableP1 = false;
                I00_Arrow_Cord.IsThrowableP2 = false;
                I00_Arrow_Cord.IsPullableP1 = true;
                I00_Arrow_Cord.IFWordsG = new();
                I00_Arrow_Cord.IFWordsE = new();
                I00_Arrow_Cord.IFWordsS = new();
                I00_Arrow_Cord.SynIFWordsG = new();
                I00_Arrow_Cord.SynIFWordsE = new();
                I00_Arrow_Cord.SynIFWordsS = new();
                I00_Arrow_Cord.AddNamesG( Sex.female, Article.yes, N_G_Schnur);
                I00_Arrow_Cord.AddNamesE(Sex.female, Article.yes, N_E_String);
                I00_Arrow_Cord.AddNamesS(Sex.male, Article.yes, N_S_Cordel);
                I00_Arrow_Cord.AddSynNamesG(N_G_Pfeil);
                I00_Arrow_Cord.AddSynNamesE(N_E_Arrow, N_E_Cord);
                I00_Arrow_Cord.AddSynNamesS(N_S_Flecha, N_S_Hilo);
                I00_Arrow_Cord.ResetAppendix();
                I00_Arrow_Cord.AddDescription(() => Examine_I00_String2);

                handled = true;

            }
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && (order.ObjectId2 == I14_Stone_Statue.Id || order.ObjectId2 == I14_Open_Stone_Statue.Id))
        {
            StoryOutput(Shoot_I00_Arrow_String_Stone_Figure);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id )
        {
            if (I00_Bow.Location.Id != Hero.Id)
            {
                StoryOutput(Shoot_I00_Arrow_No_Bow);
                handled = true;
            }
            else
            {
                StoryOutput(Shoot_I00_Arrow_String_Missing);
                handled = true;

            }
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && order.Object2.Id != I00_Rope_End.Id)
        {
            StoryOutput(Shoot_I00_Arrow_String_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id && ST_L07_Rope_Pulled.Val == 1)
        {
            StoryOutput(Take_I00_Arrow_String_Fail);
            handled = true;

        }
        else if (order.Id == O_Pull.Id && ST_L07_Rope_Pulled.Val == 1)
        {
            StoryOutput(Pull_I00_Arrow_String_Ok);
            ST_L07_Rope_Pulled.Val = 2;
            CG.TransferObject(I00_Arrow_Cord, I00_Zerotank2);
            I00_Rope_End.AddDescription(() => Examine_I00_Rope_End2);
            I00_Rope_End.AddDescriptionLoc(() => LocDesc_I00_Rope_End2);
            CG.TransferObject(I00_String, Hero);
            GG.SetScoreToken(SC_Rope_End_Pulled);
            L09_Ship_Below_Deck.GetLocation().Accessible = true;
            L10_Captains_Cabin.GetLocation().Accessible = true;
            handled = true;

        }
        else if (order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Push_To.Id || order.Id == O_Push_With.Id || order.Id == O_Move.Id || order.Id == O_Move_With.Id)
        {
            StoryOutput(Pull_I00_Arrow_Fail);
            handled = true;
        }
        else if ((order.Id == O_Put_In.Id) && order.Object2.Id == I00_Bow.Id)
        {
            StoryOutput(Load_I00_Arrow_Bow);
            handled = true;
        }
        else if (order.Id == O_UseW.Id && order.Object2.Id == I00_Bow.Id )
        {
            StoryOutput(Use_I00_Arrow_Bow);
            handled = true;

        }
        else if (order.Id == O_Put_In.Id && order.Object2.Id == I00_Bamboo_Stick.Id)
        {
            StoryOutput(Put_Arrow_Stick);
            handled = true;

        }
        else if (order.Id == O_Throw_At.Id && order.Object2.Id == I00_Rope_End.Id)
        {
            StoryOutput(Throw_I00_Arrow_Ropeend_Fail);
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Rope_End.Id)
        {
            handled = DoOrder(O_Tie_With, I00_Rope_End, I00_Arrow, null);
        }
        else if (order.Id == O_Fire.Id)
        {
            StoryOutput(Shoot_I00_Arrow_Target);
            handled = true;

        }
        else if (order.Id == O_Shoot_With_At.Id && order.Object2.Id == I00_Blaster_Box.Id && I00_Blaster_Box.Location.Id == I19_Pole.Id)
        {
            StoryOutput(Shoot_I00_Arrow_Boom_Box);
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && ( order.Object2.Id == I07_Shipwreck.Id || order.Object2.Id == I07_Bow.Id ) )
        {
            StoryOutput(Shoot_I00_Arrow_Bow_Fail2 );
            handled = true;
        }
        else if (order.Id == O_Shoot_With_At.Id && (order.ObjectId2 == I00_Blaster_Box.Id))
        {
            StoryOutput(Shoot_I00_Arrow_Boom_Box_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && (order.ObjectId2 == I23_Dr_Brown.Id))
        {
            StoryOutput(Give_I00_Arrow_Brown_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool HandleObj_I00_Arrow_Cord(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Shoot_With_At.Id )
        {
            StoryOutput(Shoot_I00_Arrow_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool HandleObj_I00_Arrow(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Shoot_With_At.Id)
        {
            StoryOutput(Shoot_I00_Arrow_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Bamboo_Stick(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Pull_Out.Id )
        {
            if (I00_Bamboo_Stick.DescriptionLoc != null)
            {
                StoryOutput(Pull_I00_Bamboo_Stick);
                CG.TransferObject(I00_Bamboo_Stick, LocRef.In, Hero);
                I00_Bamboo_Stick.ResetDescriptionLoc();
                GG.SetScoreToken(SC_Bamboo_Stick);
                I00_Bamboo_Stick.IsPullable = false;
                I00_Bamboo_Stick.IsPulloutable = false;
                I00_Bamboo_Stick.IsPulloutableP1 = false;
                I00_Bamboo_Stick.IsPulloutableP2 = false;
                handled = true;

            }
        }
        else if ( order.Id == O_Break.Id )
        {
            StoryOutput(Break_I00_Bamboo_Stick);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_I00_Bamboo_Stick_Fail);
            handled = true;
        }
        else if (order.Id == O_Put_In.Id && ( order.Object2.Id == I00_Arrow.Id || order.ObjectId2 == I00_Arrow_Cord.Id ) ) 
        {
            StoryOutput(Put_Arrow_Stick);
            handled = true;

        }
        else if (order.Id == O_Paddle.Id)
        {
            StoryOutput(Paddle_I00_Bamboo_Stick_Fail );
            handled = true;

        }
        else if (order.Id == O_Bite.Id)
        {
            StoryOutput(Bite_I00_Bamboo_Stick_Fail);
            handled = true;

        }
        else if (order.Id == O_Use.Id)
        {
            StoryOutput(Use_I00_Bamboo_Stick_Fail);
            handled = true;

        }
        else if ( ( order.Id == O_Pole.Id && Hero.Location.Id == L21_Boat_Shore.Id ) || (order.Id == O_Put_In.Id && order.ObjectId2 == I21_Beach.Id ) )  
        {
            StoryOutput(Pole_Boat_Fail);
            handled = true;

        }
        else if (order.Id == O_Jump_With.Id)
        {
            StoryOutput(Jump_With_I00_Bamboo_Stick_Fail);
            handled = true;

        }
        else if ( ( order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id ) && order.ObjectId2 == I00_String.Id )
        {
            handled = DoOrder(O_Tie_With, I00_String, I00_Bamboo_Stick, null);

        }
        else if ( order.Id == O_UseW.Id && order.ObjectId2 == I12_Leaves.Id )
        {
            handled = DoOrder(O_Move_With, I12_Leaves, I00_Bamboo_Stick, null);
        }
        else if (order.Id == O_UseW.Id && order.ObjectId2 == I15_Slope.Id)
        {
            StoryOutput(Jump_With_I00_Bamboo_Stick_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Beardy_Ghostpirate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Dynamic_Ghostpirate.Location.Id == L26_Lair.Id)
        {
            StartDialog(I00_Beardy_Ghostpirate, Beardy_Ghostpirate_Standard, Talk_Ghostpirates);
            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Beardy_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Beardy_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id)
        {
            StoryOutput(Listen_Ghostpirates);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Beige_Fabric_Strips(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I00_Gray_Fabric_Strips.Id))
        {
            StoryOutput(Tie_Strips_Ok);
            CG.TransferObject(I00_Beige_Fabric_Strips, I00_Zerotank2);
            CG.TransferObject(I00_Gray_Fabric_Strips, I00_Zerotank2);
            CG.TransferObject(I00_Long_Fabric_Strips, Hero);
            GG.SetScoreToken(SC_Strips_Tied);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I08_Mast.Id))
        {
            StoryOutput(Tie_Strips_Mast_Fail1);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I08_Steering_Wheel.Id))
        {
            StoryOutput(Tie_Strips_Mast_Fail2);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I36_Winch_Line_End.Id || order.ObjectId2 == I00_Line.Id ))
        {
            StoryOutput(Tie_Strips_Line_End_Fail);
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I08_Mast.Id || order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I08_Steering_Wheel.Id || order.ObjectId2 == I08_Rope.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail);
            handled = true;

        }
        else if (order.Id == O_Turn.Id || order.Id == O_Wrap.Id || order.Id == O_Use.Id || order.Id == O_Twist.Id || (order.Id == O_Wrap_Around.Id && order.ObjectId2 == order.ObjectId1) || order.Id == O_Tie.Id || ( order.Id == O_Tie_With.Id && order.ObjectId2 == order.ObjectId1 ) ) 
        {
            StoryOutput(Turn_I00_Short_Fabrics_Fail);
            handled = true;

        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.ObjectId2 == I36_Crank.Id)
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail2, order.Object1, order.Object2);
            handled = true;

        }
        return (handled);
    }
    public bool HandleObj_I00_Big_Zombie(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Give.Id && order.ObjectId1 == I00_Tennis_Rackets.Id )
        {
            StoryOutput(Give_I00_Big_Zombie_Tennis_Rackets_Fail);
            handled = true;
        }

        return (handled);
    }

    public bool Handle_I00_Big_Zombie(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Big_Zombie.Location.Id == L19_Inside_Pirates_Lair.Id)
        {
            StartDialog(I00_Big_Zombie, Big_Zombie_Standard, Talk_Big_Zombie);
            handled = true;
        }
        else if (order.Id == O_Talk.Id && I00_Big_Zombie.Location.Id != L19_Inside_Pirates_Lair.Id)
        {
            StoryOutput(Talk_I00_Big_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat.Id || order.Id == O_Kick.Id || order.Id == O_Beat_With.Id || order.Id == O_Attack.Id || order.Id == O_Attack_With.Id )
        {
            StoryOutput(Beat_Big_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Big_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Big_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && (order.ObjectId2 == I00_Smartwatch.Id))
        {
            DoOrder(O_Give_To, I00_Smartwatch, I00_Big_Zombie, null );
            handled = true;
        }
        else if (order.Id == O_Show_To.Id && (order.ObjectId2 == I00_Smartwatch.Id))
        {
            DoOrder(O_Show_To, I00_Smartwatch, I00_Big_Zombie, null);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.Id != I00_Big_Zombie.Id )
        {
            DoOrder(O_Give_To, order.Object2, I00_Big_Zombie, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Big_Zombie, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id || order.Id == O_Listen_To.Id)
        {
            StoryOutput(Listen_I00_Big_Zombie );
            handled = true;

        }
        else if (order.Id == O_Fire.Id)
        {
            if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id) && I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Zombie_Fail);

            }
            else if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id))
            {
                StoryOutput(Shoot_I00_Zombie_Fail2);
            }
            else if (I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Zombie_Fail3);
            }
            else
            {
                StoryOutput(Shoot_I00_Zombie_Fail4);

            }

            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Blaster_Box(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id && I00_Blaster_Box.Location.Id == I19_Pole.Id )
        {
            StoryOutput(Take_I00_Blaster_Box_Fail );
            ST_Try_Take_Blaster_Box.Val = 1;
            handled = true;

        }
        else if (order.Id == O_Take.Id && I00_Blaster_Box.Location.Id == I24_Shelf.Id )
        {
            StoryOutput(Take_I00_Blaster_Box_Shelf_Fail);
            handled = true;

        }
        else if (order.Id == O_Take.Id )
        {
            StoryOutput(Take_I00_Blaster_Box_Ok);
            CG.TransferObject(I00_Blaster_Box, Hero);
            GG.SetScoreToken(SC_Blaster_Taken);
            handled = true;

        }
        else if ((order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Use.Id || order.Id == O_Play.Id || order.Id == O_Turn_On.Id || order.Id == O_Light.Id) && I00_Blaster_Box.Location.Id == I19_Pole.Id)
        {
            StoryOutput(Activate_I00_Blaster_Box_Fail_Pole);

            handled = true;
        }
        else if ((order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Use.Id || order.Id == O_Play.Id || order.Id == O_Turn_On.Id || order.Id == O_Light.Id) && Hero.Location.Id != L24_Treehouse.Id)
        {
            StoryOutput(Activate_I00_Blaster_Box_Fail);

            handled = true;
        }
        else if ((order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Light.Id || order.Id == O_Use.Id || order.Id == O_Play.Id || order.Id == O_Turn_On.Id || order.Id == O_Light.Id) && Hero.Location.Id == L24_Treehouse.Id && ST_Tekkno_Shelf_Active.Val == 0 )
        {
            if( I00_Blaster_Box.Location.Id != I24_Shelf.Id )
            {
                DoOrder(O_Drop, I00_Blaster_Box, null, null);
            }
            StoryOutput(Activate_I00_Blaster_Box_Ok);
            ST_Tekkno_Shelf_Active.Val = 1;

            handled = true;
        }
        else if ((order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Use.Id || order.Id == O_Play.Id || order.Id == O_Turn_On.Id || order.Id == O_Light.Id) && Hero.Location.Id == L24_Treehouse.Id && ST_Tekkno_Shelf_Active.Val > 0)
        {
            StoryOutput(Activate_I00_Blaster_Box_Fail2);

            handled = true;
        }
        else if ((order.Id == O_Activate.Id || order.Id == O_Switch_Off.Id || order.Id == O_Stop.Id || order.Id == O_Use.Id ) && Hero.Location.Id == L24_Treehouse.Id && ST_Tekkno_Shelf_Active.Val == 1)
        {
            StoryOutput(Deactivate_I00_Blaster_Box_Ok);
            ST_Tekkno_Shelf_Active.Val = 0;

            handled = true;
        }
        else if ((order.Id == O_Deactivate.Id || order.Id == O_Switch_Off.Id || order.Id == O_Stop.Id || order.Id == O_Use.Id) && I00_Blaster_Box.Location.Id == I19_Pole.Id )
        {
            StoryOutput(Deactivate_I00_Blaster_Box_Fail);
            ST_Tekkno_Shelf_Active.Val = 0;

            handled = true;
        }
        else if ((order.Id == O_Deactivate.Id || order.Id == O_Switch_Off.Id || order.Id == O_Stop.Id || order.Id == O_Use.Id) )
        {
            StoryOutput(Deactivate_I00_Blaster_Box_Fail2);
            ST_Tekkno_Shelf_Active.Val = 0;

            handled = true;
        }
        else if ((order.Id == O_Drop.Id && Hero.Location.Id == L24_Treehouse.Id) || (order.Id == O_Put_On.Id && order.ObjectId2 == I24_Shelf.Id))
        {
            StoryOutput(Place_I00_Blaster_Box_Shelf);
            CG.TransferObject(order.Object1, LocRef.On, I24_Shelf);
            I00_Blaster_Box.AddDescriptionLoc(() => LocDesc_I00_Blaster_Box2);
            GG.SetScoreToken(SC_Blaster_Placed);
            handled = true;


        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && order.ObjectId2 == I00_Monkey.Id )
        {
            StoryOutput(Show_I00_Blaster_Box_Monkey);
            handled = true;

        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Show_I00_Blaster_Box_Small_Zombie);
            handled = true;

        }
        else if ( ( order.Id == O_Take_With.Id || order.Id == O_Push_With.Id || order.Id == O_Move_With.Id || order.Id == O_Pull_With.Id || order.Id == O_Beat_With.Id || order.Id == O_Hit_With.Id) && ( order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id ) && I00_Blaster_Box.Location.Id == I19_Pole.Id)
        {
            StoryOutput(Push_Item_I00_Blaster_Box_Ok, order.Object1, order.Object2);
            CG.TransferObject(I00_Blaster_Box, L19_Inside_Pirates_Lair);
            ST_Tekkno_Silent.Val = 1;
            I00_Blaster_Box.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Blaster_Thrown);
            I00_Blaster_Box.IsPushwithable = false;
            I00_Blaster_Box.IsPushwithableP1 = false;
            I00_Blaster_Box.IsPushwithableP2 = false;

            handled = true;
        }
        else if ( order.Id == O_Shoot_With.Id && ( order.ObjectId2 == I00_Arrow.Id || order.ObjectId2 == I00_Arrow_Cord.Id) )
        {
            StoryOutput(Shoot_I00_Arrow_Boom_Box_Fail );
            handled = true;
        }
        else if (order.Id == O_Examine.Id )
        {
            StoryOutput( order.Object1.Description() );
            if(ST_Tekkno_Shelf_Active.Val > 0 )
            {
                StoryOutput( I00_Blaster_Box_On);

            }
            else if( I00_Blaster_Box.Location.Id == I24_Shelf.Id && ST_Tekkno_Shelf_Active.Val == 0 )
            {
                StoryOutput(I00_Blaster_Box_Off);

            }
            else if (I00_Blaster_Box.Location.Id == I19_Pole.Id)
            {
                StoryOutput(I00_Blaster_Box_On);
            }
            handled = true;
        }


        return (handled);

    }
    public bool HandleObj_I00_Blaster_Box(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Throw_At.Id && order.Object1.Location.Id == Hero.Id && order.Object1.IsThrowable && I00_Blaster_Box.Location.Id == I19_Pole.Id )
        {
            StoryOutput(Throw_Item_I00_Blaster_Box_Ok, order.Object1);
            CG.TransferObject(order.Object1, L19_Inside_Pirates_Lair);
            CG.TransferObject(I00_Blaster_Box, L19_Inside_Pirates_Lair);
            ST_Tekkno_Silent.Val = 1;
            I00_Blaster_Box.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Blaster_Thrown);
            handled = true;
        }
        else if ( ( order.Id == O_Hit_With.Id || order.Id == O_Push_With.Id || order.Id == O_Move_With.Id ) && ( order.ObjectId1 == I00_Bamboo_Stick.Id ) )
        {
            StoryOutput(Hit_Item_I00_Blaster_Box_Ok, order.Object1);
            CG.TransferObject(I00_Blaster_Box, L19_Inside_Pirates_Lair);
            ST_Tekkno_Silent.Val = 1;
            I00_Blaster_Box.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Blaster_Thrown);
            handled = true;
        }

        return (handled);

    }

    public bool Handle_I00_Bow(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Bow.Location.Id == L23_Shed.Id)
        {
            if (ST_Vegetarian_Book.Val > 0)
            {
                StoryOutput(Take_I00_Bow_Ok);
                CG.TransferObject(I00_Bow, Hero);
                GG.SetScoreToken( SC_Bow_Taken);
                I00_Bow.ResetDescriptionLoc();
                handled = true;
            }
            else
            {
                ST_Try_Take_Bow.Val = 1;

                if( ST_Brown_Know.Val > 0 )
                {
                    StoryOutput(Take_I00_Bow_Fail);
                    StoryOutput(Take_I00_Bow_Add);

                }
                else
                {
                    StoryOutput(Take_I00_Bow_Fail_Man);
                    StoryOutput(Take_I00_Bow_Man_Add);

                }
                handled = true;
            }
        }
        else if ( order.Id == O_Throw.Id || order.Id == O_Throw_At.Id )
        {
            if( I00_Bow.Location.Id == Hero.Id )
            {
                StoryOutput(Throw_I00_Bow_Fail);

            }
            else
            {
                StoryOutput(Throw_I00_Bow_Fail2);

            }
            handled = true;
        }
        else if (order.Id == O_UseW.Id && ( order.Object2.Id == I00_Arrow_Cord.Id || order.ObjectId2 == I00_Arrow.Id) )
        {
            StoryOutput(Use_I00_Arrow_Bow);
            handled = true;

        }
        else if (order.Id == O_Charge.Id)
        {
            StoryOutput(Charge_I00_Bow_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Book(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Read.Id || order.Id == O_Open.Id )
        {
            StoryOutput(Read_I00_Book);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I23_Dr_Brown.Id)
        {
            StartDialog(I23_Dr_Brown, Brown_Standard, Talk_Dr_Brown, (ID)(int)DrBrownDial.main_book_start);
            handled = true;
        }
        else if ((order.Id == O_Give.Id || order.Id == O_Show.Id) && Hero.Location.Id == L23_Shed.Id )
        {
            StoryOutput( To_Dr_Brown );

            handled = DoOrder(O_Give_To, I00_Book, I23_Dr_Brown, null);
        }
        else if (order.Id == O_Take.Id && I00_Book.Location.Id == I05_Book_Box.Id )
        {
            StoryOutput(Take_I00_Book);
            CG.TransferObject(I00_Book, Hero);
            GG.SetScoreToken( SC_Book_Taken);
            handled = true;
        }
        else if (order.Id == O_Throw.Id || order.Id == O_Throw_At.Id)
        {
            StoryOutput(Throw_I00_Book_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Canister(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Fill_In.Id || order.Id == O_UseW.Id || order.Id == O_Pour_In.Id || order.Id == O_Pour_At.Id) && order.ObjectId2 == I07_Tank.Id)
        {
            StoryOutput(Fill_Tank);
            CG.TransferObject(I00_Canister, I00_Zerotank2);
            GG.SetScoreToken(SC_UFO_Fueled);
            I07_Display.AddDescription(() => Examine_I07_Display2);
            ST_Tank_Filled.Val = 1;
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I07_Tank_Fail2);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Coconut(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id )
        {
            StoryOutput(Take_I00_Coconut);
            CG.TransferObject(I00_Coconut, Hero);
            GG.SetScoreToken( SC_Coconut_Taken);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Parotti.Id)
        {
            if (ST_Parrot_Talk.Val < 2)
            {
                StoryOutput(Show_Coconut_Too_Early);

            }
            else
            {
                if (ST_Tekkno_Shelf_Active.Val > 0 && Hero.Location.Id == L24_Treehouse.Id)
                {
                    StoryOutput(Deactivate_Blaster_Box);
                    ST_Tekkno_Shelf_Active.Val = 0;
                }

                StartDialog(I00_Parotti, Parrot_Standard, Talk_Parotti, (ID)(int)ParottiDial.main_coconut_start);
            }

            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Monkey.Id)
        {
            StoryOutput(Give_I00_Coconut_Monkey_Fail);

            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I12_Anaconda.Id)
        {
            StoryOutput(Give_I00_Coconut_Boa_Fail);

            handled = true;
        }
        else if ( order.Id == O_Throw_At.Id && order.ObjectId2 == I00_Rope_End.Id )
        {
            StoryOutput(Throw_I00_Coconut_Rope_Fail);

            handled = true;

        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_I00_Coconut_Fail);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Play.Id)
        {
            StoryOutput(Knock_I00_Coconut);
            handled = true;
        }
        else if (order.Id == O_Open.Id || order.Id == O_Break.Id || order.Id == O_Open_With.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I00_Coconut_Fail);
            handled = true;
        }
        else if ( order.Id == O_Throw_At.Id && order.Object2.IsThrowTarget && order.Object2.Id != I00_Blaster_Box.Id )
        {
            StoryOutput(Throw_I00_Coconut_Fail, order.Object2);
            handled = true;

        }
        else if (order.Id == O_Throw_At.Id && order.Object2.IsThrowTarget == false)
        {
            StoryOutput(Throw_I00_Coconut_Fail2, order.Object2);
            handled = true;

        }
        else if ( ( order.Id == O_Put_At.Id || order.Id == O_Put_On.Id ) && ( order.Object2.Id == I18_Graves.Id || order.Object2.Id == I18_Gravecross_Shabby.Id || order.Object2.Id == I18_Gravecross_Crooked.Id) )
        {
            StoryOutput(Place_I00_Coconut_Graves_Fail);
            handled = true;

        }


        return (handled);
    }
    public bool Handle_I00_Cling_Film(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Pull_From.Id || order.Id == O_Pull_Off.Id || order.Id == O_Pull_Out.Id || order.Id == O_Remove_From.Id ) && ( I00_Cling_Film.Location.Id == I00_Wrapped_Fruit_Mush.Id ) )
        {
            StoryOutput(Take_I00_Cling_Film);
            CG.TransferObject(I00_Cling_Film, Hero);
            CG.TransferObject(I00_Wrapped_Fruit_Mush, I00_Zerotank);
            CG.TransferObject(I00_Fruit_Mush, I09_Barrel );
            GG.SetScoreToken(SC_Clinge_Taken);
            handled = true;

        }
        else if ( order.Id == O_Clean.Id )
        {
            if( Hero.Location.Id == L01_Beach.Id )
            {
                StoryOutput( With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I01_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L03_Bay.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I03_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L04_Stone_Path.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I04_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L04_Stone_Path.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I04_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L05_Stone_Path_Cave.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I05_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L07_Beach_Ship.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I07_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L09_Ship_Below_Deck.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I09_Water_Leak, null);
                handled = true;
            }
            else if (Hero.Location.Id == L17_River.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I17_Water, null);
                handled = true;
            }
            else if (Hero.Location.Id == L21_Boat_Shore.Id)
            {
                StoryOutput(With_Water);
                DoOrder(O_Clean_With, I00_Cling_Film, I21_Water, null);
                handled = true;
            }
        }
        else if ( (order.Id == O_Wrap_Around.Id || order.Id == O_UseW.Id || order.Id == O_Put_On.Id) && order.Object2.Id == I00_Tennis_Rackets.Id)
        {
            StoryOutput(Wrap_Cling_Film_Fail);
            handled = true;
        }
        else if ((order.Id == O_Clean_With.Id || order.Id == O_Dip_In.Id || order.Id == O_UseW.Id) && (order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I04_Sea.Id || (order.ObjectId2 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0) || order.ObjectId2 == I05_Water.Id || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Leak.Id || order.ObjectId2 == I09_Water_Tub.Id || order.ObjectId2 == I17_Waterfall.Id || order.ObjectId2 == I17_Water.Id || order.ObjectId2 == I21_Water.Id || order.ObjectId2 == I21_Sea.Id))
        {
            CG.TransferObject(I00_Cling_Film, I00_Zerotank);
            CG.TransferObject(I00_Clean_Cling_Film, Hero);
            StoryOutput(Clean_I00_Cling_Film);
            GG.SetScoreToken(SC_Clinge_Cleaned);
            handled = true;

        }
        else if (order.Id == O_Stretch_Over.Id)
        {
            StoryOutput(Stretch_Over_Dirty_Film_Fail, order.Object2);
            handled = true;

        }
        return (handled);
    }
    public bool HandleObj_I00_Cling_Film(IFOrderSummary order)
    {
        bool handled = false;

        if ( (order.Id == O_UseW.Id) && (order.ObjectId1 == I01_Water.Id || order.ObjectId1 == I01_Sea.Id || order.ObjectId1 == I03_Sea.Id || order.ObjectId1 == I03_Water.Id || order.ObjectId1 == I04_Water.Id || order.ObjectId1 == I01_Sea.Id || order.ObjectId1 == I03_Sea.Id || order.ObjectId1 == I04_Sea.Id || (order.ObjectId1 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0) || order.ObjectId1 == I05_Water.Id || order.ObjectId1 == I07_Water.Id || order.ObjectId1 == I07_Sea.Id || order.ObjectId1 == I09_Water_Leak.Id || order.ObjectId1 == I09_Water_Tub.Id || order.ObjectId1 == I17_Waterfall.Id || order.ObjectId1 == I17_Water.Id || order.ObjectId1 == I21_Water.Id || order.ObjectId1 == I21_Sea.Id))
        {

            handled = DoOrder( O_UseW, I00_Cling_Film, order.Object1, null  );

        }
        else if (order.Id == O_Wipe_Off.Id )
        {
            StoryOutput(Wipe_Off_I00_Cling_Film_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Clean_Cling_Film(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Wrap_Around.Id || order.Id == O_UseW.Id || order.Id == O_Put_On.Id || order.Id == O_Attach_To.Id || order.Id == O_Stretch_Over.Id) && order.Object2.Id == I00_Tennis_Rackets.Id)
        {
            StoryOutput(Wrap_Around_I00_Tennis_Rackets);
            CG.TransferObject(I00_Clean_Cling_Film, I00_Zerotank2);
            CG.TransferObject(I00_Tennis_Rackets, I00_Zerotank2);
            CG.TransferObject(I00_Makeshift_Paddle, Hero);
            GG.SetScoreToken(SC_Paddle_Built);

            handled = true;

        }
        else if ( order.Id == O_Stretch_Over.Id )
        {
            StoryOutput(Stretch_Over_Film_Fail, order.Object2);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Crowbar(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Crowbar.Location.Id == I24_Shelf.Id )
        {
            StoryOutput(Take_I00_Crowbar);
            CG.TransferObject(I00_Crowbar, Hero);
            GG.SetScoreToken(SC_Crowbar_Taken);

            handled = true;

        }
        else if (order.Id == O_UseW.Id && order.ObjectId2 == I17_Sluice_Gate.Id )
        {
            StoryOutput(Use_Crowbar_Gate_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Diary(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Read.Id || order.Id == O_Open.Id )
        {
            if (I00_Diary.Location.Id != Hero.Id)
            {
                StoryOutput(Read_Diary_Fail);
                handled = true;

            }
            else
            {
                I00_Diary.IFWordsE = new();
                I00_Diary.IFWordsG = new();
                I00_Diary.IFWordsS = new();
                I00_Diary.SynIFWordsE = new();
                I00_Diary.SynIFWordsG = new();
                I00_Diary.SynIFWordsS = new();

                I00_Diary.AddNamesG(Sex.neuter, Article.yes, N_G_Tagebuch);
                I00_Diary.AddNamesE(Sex.neuter, Article.yes, N_E_Diary);
                I00_Diary.AddNamesS(Sex.male, Article.yes, N_S_Diario);
                I00_Diary.AddSynNamesG(A_G_gebunden, N_G_Buch);
                I00_Diary.AddSynNamesE(N_E_Hardcover, N_E_Book);
                I00_Diary.AddSynNamesS(N_S_Libro, A_S_encuadernada);


                StartDialog(I00_Diary, Diary_Standard, Talk_Diary);
                handled = true;
            }
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I00_Diary);
            CG.TransferObject(I00_Diary, Hero);
            GG.SetScoreToken( SC_Diary_Taken);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Diary_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Doubloon(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Read.Id )
        {
            StoryOutput(Examine_I00_Doubloon);
            if (ST_Code_Console.Val == 1)
            {
                StoryOutput(Examine_I00_Doubloon_Add);
                ST_Code_Console.Val = 2;
                GG.SetScoreToken(SC_Doubloon_Taken);
            }
            else
            {
                ST_Doubloon_Examined.Val = 1;
            }
            handled = true;
        }
        else if ( order.Id == O_Turn.Id )
        {
            StoryOutput(Examine_I00_Doubloon_Back);
            handled = true;
        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && order.Object2.IsTalkable == true )
        {
            StoryOutput(Show_I00_Doubloon_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Drift_Bottle(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Drift_Bottle.Location.Id == I09_Tub.Id )
        {
            if( ST_Tub_Filled.Val == 0 )
            {
                StoryOutput(Take_I00_Drift_Bottle_Failed);
                ST_Try_Take_Drift_Bottle.Val = 1;
            }
            else
            {
                StoryOutput(Take_I00_Drift_Bottle_Ok);
                CG.TransferObject(I00_Drift_Bottle, Hero);
                GG.SetScoreToken(SC_Drift_Bottle_Taken);
            }

            handled = true;
        }
        else if ( order.Id == O_Take_With.Id && I00_Drift_Bottle.Location.Id == I09_Tub.Id && ( order.ObjectId2 == I00_Tennis_Rackets.Id || order.ObjectId2 == I00_Makeshift_Paddle.Id || order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id ) )
        {
            StoryOutput(Take_With_I00_Drift_Bottle_Failed, order.Object2);

        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Read.Id )
        {
            if( I00_Drift_Bottle.Location.Id == I09_Tub.Id )
            {
                StoryOutput(Read_I00_Drift_Bottle_Failed);
            }
            else
            {
                StoryOutput(Read_I00_Drift_Bottle_Ok);

                if(ST_Poetry_Sentence2.Val == 0 )
                {
                    StoryOutput(Read_I00_Drift_Bottle_Ok2);
                    ST_Poetry_Sentence2.Val = 1;
                }
                GG.SetScoreToken(SC_Found_Sentence2);
            }
            handled = true;
        }
        else if( ( order.Id == O_Break.Id || order.Id == O_Break_With.Id || order.Id == O_Open.Id || order.Id == O_Close.Id || order.Id == O_Push.Id || order.Id == O_Pull.Id || order.Id == O_Move.Id ) && I00_Drift_Bottle.Location.Id != Hero.Id)
        {
            StoryOutput(Action_I00_Drift_Bottle_Fail);
            handled = true;

        }
        else if ( order.Id == O_Open.Id || order.Id == O_Break.Id)
        {
            StoryOutput(Open_I00_Drift_Bottle_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Dynamic_Ghostpirate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Dynamic_Ghostpirate.Location.Id == L06_Cave.Id)
        {
            StartDialog(I00_Dynamic_Ghostpirate, Dynamic_Ghostpirate_Standard, Talk_Dynamic_Ghostpirate);
            handled = true;
        }
        else if (order.Id == O_Talk.Id && I00_Dynamic_Ghostpirate.Location.Id == L26_Lair.Id)
        {
            StartDialog(I00_Beardy_Ghostpirate, Beardy_Ghostpirate_Standard, Talk_Ghostpirates);
            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Dynamic_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Dynamic_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id || order.Id == O_Listen_To.Id)
        {
            StoryOutput(Listen_Dynamic_Pirate_Ok);
            handled = true;
        }
        else if (order.Id == O_Listen.Id)
        {
            if (I00_Dynamic_Ghostpirate.Location.Id == L26_Lair.Id)
            {
                StoryOutput(Listen_Ghostpirates);
            }
            else
            {
                StoryOutput(Listen_Dynamic_Ghostpirate);

            }
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Dead_Fish(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            if (order.Object1.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Take_I00_Dead_Fish_Fail_Already_Taken);
                handled = true;
            }
            else
            {
                StoryOutput(Take_I00_Dead_Fish_Fail_Not_Touch);
                ST_Try_Take_Fish.Val = 1;
                handled = true;

            }
        }
        else if ( ( order.Id == O_Take_With.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
                    || ( order.Id == O_Fill_In.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
                    || (order.Id == O_Put_In.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
                    || (order.Id == O_Put_On.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
                    || (order.Id == O_Push_Under.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
                )
        {
            StoryOutput(Take_With_I00_Dead_Fish);
            CG.TransferObject(I00_Dead_Fish, LocRef.In, I00_Tin_Bowl);
            GG.SetScoreToken(SC_Fish_Taken);
            CG.I00_Dead_Fish.IsFillItem = false;
            I00_Tin_Bowl.IsFillable = false;
            I00_Tin_Bowl.IsFillableP1 = false;
            I00_Tin_Bowl.IsFillableP2 = false;
            ST_Try_Take_Fish.Val = 2;

            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Tin_Bowl.Id && I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
        {
            StoryOutput(Take_With_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if (order.Id == O_Drop.Id)
        {
            StoryOutput(Drop_I00_Dead_Fish);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if (order.Id == O_Smell.Id)
        {
            StoryOutput(Smell_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if (order.Id == O_Kiss.Id)
        {
            StoryOutput(Kiss_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if (order.Id == O_Touch.Id)
        {
            StoryOutput(Touch_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if (order.Id == O_Stroke.Id)
        {
            StoryOutput(Stroke_I00_Dead_Fish_Fail);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id) && order.Object2.Id == I12_Anaconda.Id)
        {
            StoryOutput(Throw_I00_Dead_Fish_Boa_Fail);
            handled = true;

        }
        else if ((order.Id == O_Spear_With.Id) && order.Object2.Id == I00_Bamboo_Stick.Id)
        {
            StoryOutput(Spear_I00_Dead_Fish_Bamboo_Fail);
            handled = true;

        }
        else if ((order.Id == O_UseW.Id || order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.Object2.Id == I12_Anaconda.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Show_To, I00_Tin_Bowl, I12_Anaconda, null);
            handled = Handle_I00_Tin_Bowl(order2);

        }
        else if ((order.Id == O_UseW.Id || order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.Object2.Id == I23_Dr_Brown.Id)
        {
            handled = DoOrder(O_Show_To, I00_Tin_Bowl, I23_Dr_Brown, null);
        }
        else if (order.Id == O_Put_On.Id && order.ObjectId2 == I12_Low_Leaf.Id && I12_Anaconda.Location.Id == L12_Jungle.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Put_On, I00_Tin_Bowl, I12_Low_Leaf, null);
            handled = Handle_I00_Tin_Bowl(order2);
        }
        else if (order.Id == O_Put_Under.Id && order.ObjectId2 == I12_Anaconda.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Put_Under, I00_Tin_Bowl, I12_Anaconda, null);
            handled = Handle_I00_Tin_Bowl(order2);
        }
        else if (order.Id == O_Put_At.Id && order.ObjectId2 == I12_Tree.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Put_Under, I00_Tin_Bowl, I12_Tree, null);
            handled = Handle_I00_Tin_Bowl(order2);
        }

        return (handled);
    }
    public bool Handle_I00_Extended_Winch_Line(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Cut_With.Id || order.Id == O_Cut.Id)
        {
            StoryOutput(Cut_Line_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Line_Fail);
            handled = true;

        }
        else if ( ( order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Long_Rope.Id )
        {
            handled = DoOrder(O_Tie_With, I00_Long_Rope, I00_Extended_Winch_Line, null);
        }
        else if (order.Id == O_Unwind.Id || order.Id == O_Pull.Id )
        {
            StoryOutput(Unwind_Line_Fail);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I00_Extended_Winch_Line_End(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I31_Tow_Hook.Id))
        {
            StoryOutput(Attach_Line_Ufo);

            CG.TransferObject(I00_Extended_Winch_Line_End, I00_Zerotank2);
            CG.TransferObject(I31_Connected_Winch_Line, L31_Under_Water);
            CG.TransferObject(I07_Connected_Winch_Line, L07_Beach_Ship);
            CG.TransferObject(I36_Connected_Winch_Line, L36_Small_Hill);
            CG.TransferObject(I00_Extended_Winch_Line, I00_Zerotank2);
            GG.SetScoreToken(SC_UFO_Attached);

            ST_Rope_Ufo.Val = 1;

            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I07_Shipwreck.Id || order.ObjectId2 == I00_Rope_End.Id))
        {
            StoryOutput(Tie_Winch_Line_End_Ship_fail);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I00_Arrow.Id || order.ObjectId2 == I00_Arrow_Cord.Id))
        {
            StoryOutput(Tie_Winch_Line_End_fail);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id))
        {
            StoryOutput(Tie_Winch_Line_End_fail3, order.Object2);
            handled = true;
        }
        else if (order.Id == O_Pull.Id)
        {
            StoryOutput(Pull_Extended_Winch_Line_End);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id || order.Id == O_Throw.Id) && (order.ObjectId2 == I36_Railing.Id || order.ObjectId2 == I07_Shipwreck.Id))
        {
            StoryOutput(Throw_Winch_Line_End_Railing_fail3, order.Object2);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id || order.Id == O_Throw.Id) && (order.ObjectId2 == I07_Railing.Id || order.ObjectId2 == I07_Shipwreck.Id))
        {
            StoryOutput(Throw_Winch_Line_End_L07_Railing_fail3, order.Object2);
            handled = true;
        }
        return (handled);
    }
    public bool HandleObj_I00_Flashlight(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Light_With.Id )
        {
            handled = DoOrder(O_Shine_At, order.Object2, order.Object1, null);
        }
        return (handled);
    }

    public bool Handle_I00_Flashlight(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Shine_At.Id || order.Id == O_UseW.Id ) && ( order.ObjectId2 == I07_Bow.Id || order.ObjectId2 == I07_Shipwreck.Id ) )
        {
            CG.TransferObject(I07_Green_Arrow, L07_Beach_Ship);
            StoryOutput(Shine_I07_Bow);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I01_Sand.Id)
        {
            CG.TransferObject(I01_Green_Arrow, L01_Beach);
            StoryOutput(Shine_I01_Sand);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && ( order.ObjectId2 == I02_Sand.Id || order.ObjectId2 == I02_Dunes.Id ) )
        {
            CG.TransferObject(I02_Green_Arrow, L02_Dunes);
            StoryOutput(Shine_I02_Dunes);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I03_Boat.Id)
        {
            CG.TransferObject(I03_Green_Arrow, L03_Bay);

            StoryOutput(Shine_I03_Boat);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && (order.ObjectId2 == I02_Sand.Id || order.ObjectId2 == I02_Dunes.Id))
        {
            CG.TransferObject(I02_Green_Arrow, L02_Dunes);
            StoryOutput(Shine_I02_Dunes);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I12_Trees.Id)
        {
            // NW
            CG.TransferObject(I12_Green_Arrow, L12_Jungle );

            StoryOutput(Shine_I12_Trees);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I12_Tree.Id)
        {
            CG.TransferObject(I12_Green_Arrow, L12_Jungle);
            // NW
            StoryOutput(Shine_I12_Tree);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I13_Trees.Id)
        {
            CG.TransferObject(I13_Green_Arrow, L13_Jungle);

            // NW
            StoryOutput(Shine_I13_Trees);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I06_Oak_Door.Id)
        {
            CG.TransferObject(I06_Writing, L06_Cave);

            // NW
            StoryOutput(Shine_I06_Oak_Door);
            ST_Poetry_Sentence1.Val = 1;
            GG.SetScoreToken(SC_Found_Sentence1);

            handled = true;
        }
        else if ((order.Id == O_Shine_At.Id || order.Id == O_UseW.Id) && (order.ObjectId2 == I11_Trees.Id))
        {
            CG.TransferObject(I11_Green_Arrow, L11_Jungle);
            StoryOutput(Shine_I11_Trees);
            L11_Jungle.LocationProp.LocDir[1] = L32_Crevice.Id;
            L11_Jungle.AddDescLong(() => L11_Jungle_Long2);
            GG.SetScoreToken(SC_Bush_Path_Found);
            handled = true;
        }
        else if (order.Id == O_Take.Id )
        {
            // NW
            StoryOutput(Take_I00_Flashlight);
            CG.TransferObject(I00_Flashlight, Hero);
            GG.SetScoreToken(SC_Flashlight_Taken);

            handled = true;
        }
        else if (order.Id == O_Switch_On.Id || order.Id == O_Activate.Id )
        {
            // NW
            StoryOutput(Switch_On_I00_Flashlight);

            handled = true;
        }


        return (handled);
    }
    public bool Handle_I00_Ghostpirates(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Dynamic_Ghostpirate.Location.Id == L26_Lair.Id)
        {
            StartDialog(I00_Beardy_Ghostpirate, Beardy_Ghostpirate_Standard, Talk_Ghostpirates);
            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Ghostpirates, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Ghostpirates, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id)
        {
            StoryOutput(Listen_Ghostpirates);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Golden_Trumpet(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Take.Id || order.Id == O_Pick.Id || order.Id == O_Pull.Id || order.Id == O_Pluck.Id || order.Id == O_Pull_Out.Id || order.Id == O_Pick.Id ) && I00_Golden_Trumpet.Location.Id == I15_Tree.Id && I15_Planting_Hole.Location.Id != L15_Slope.Id )
        {
            I00_Golden_Trumpet.ResetDescriptionLoc();
            I00_Golden_Trumpet.AddDescription(() => Examine_I00_Golden_Trumpet2);
            CG.TransferObject(I00_Golden_Trumpet, Hero);
            StoryOutput(Take_I00_Golden_Trumpet);
            GG.SetScoreToken( SC_Trumpet_Taken);

            I00_Golden_Trumpet.IsTakeMCAbleP1 = true;
            I00_Golden_Trumpet.IsTakeMCAbleP2 = true;
            I00_Golden_Trumpet.IsPluckableP1 = false;
            I00_Golden_Trumpet.IsPluckableP2 = false;

            I00_Golden_Trumpet.AddProperties(Property.plantableP1);
            CG.TransferObject(I15_Planting_Hole, L15_Slope );

            handled = true;
        }
        else if ( ( order.Id == O_Pick.Id || order.Id == O_Pull.Id || order.Id == O_Pluck.Id || order.Id == O_Pull.Id || order.Id == O_Pick.Id) && I15_Planting_Hole.Location.Id == L15_Slope.Id) 
        {
            StoryOutput(Pluck_I00_Golden_Trumpet_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Parotti.Id)
        {
            if (ST_Parrot_Talk.Val < 2)
            {
                StoryOutput(Show_Trumpet_Too_Early);

            }
            else
            {

                StartDialog(I00_Parotti, Parrot_Standard, Talk_Parotti, (ID)(int)ParottiDial.main_trumpet_start);
            }
            handled = true;

        }
        else if (( order.Id == O_Plant_In.Id || order.Id == O_Put_In.Id ) && order.ObjectId2 == I15_Planting_Hole.Id)
        {
            StoryOutput(Plant_I00_Golden_Trumpet);
            CG.TransferObject(I15_Planting_Hole, I00_Zerotank2);
            CG.TransferObject(I00_Golden_Trumpet, LocRef.At, I15_Tree );
            I00_Golden_Trumpet.AddDescriptionLoc(() => LocDesc_I00_Golden_Trumpet);
            I00_Golden_Trumpet.AddDescription(() => Examine_I00_Golden_Trumpet);
            I00_Golden_Trumpet.AddProperties(Property.takeable, Property.showable, Property.pullableP2, Property.pluckable, Property.eatableP2, Property.blowableP3, Property.playableP3);

            I00_Golden_Trumpet.IsTakeMCAbleP1 = false;
            I00_Golden_Trumpet.IsTakeMCAbleP2 = false;
            I00_Golden_Trumpet.IsPluckableP1 = true;
            I00_Golden_Trumpet.IsPluckableP2 = true;

            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_I00_Golden_Trumpet_Fail);
            handled = true;
        }
        else if (order.Id == O_Blow.Id || order.Id == O_Play.Id)
        {
            StoryOutput(Play_I00_Golden_Trumpet_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Gray_Fabric_Strips(IFOrderSummary order)
    {
        bool handled = false;


        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I00_Beige_Fabric_Strips.Id))
        {
            IFOrderSummary order2 = CreateOrder(O_Attach_To, I00_Beige_Fabric_Strips, I00_Gray_Fabric_Strips, null);
            handled = Handle_I00_Beige_Fabric_Strips(order2);

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I08_Mast.Id))
        {
            StoryOutput(Tie_Strips_Mast_Fail1);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I08_Steering_Wheel.Id))
        {
            StoryOutput(Tie_Strips_Mast_Fail2);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I36_Winch_Line_End.Id || order.ObjectId2 == I00_Line.Id))
        {
            StoryOutput(Tie_Strips_Line_End_Fail);
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I08_Mast.Id || order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I08_Steering_Wheel.Id || order.ObjectId2 == I08_Rope.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail);
            handled = true;

        }
        else if (order.Id == O_Turn.Id || order.Id == O_Wrap.Id || order.Id == O_Use.Id || order.Id == O_Twist.Id || (order.Id == O_Wrap_Around.Id && order.ObjectId2 == order.ObjectId1) || order.Id == O_Tie.Id || (order.Id == O_Tie_With.Id && order.ObjectId2 == order.ObjectId1))
        {
            StoryOutput(Turn_I00_Short_Fabrics_Fail);
            handled = true;

        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.ObjectId2 == I36_Crank.Id)
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail2, order.Object1, order.Object2);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_I00_Hand(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Put_At.Id || order.Id == O_Put_On.Id ) && order.ObjectId2 == I27_Handscanner.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Open, I27_Door, null, null);
            Handle_I27_Door(order2);

            handled = true;
        }
        else if (order.Id == O_Drop.Id)
        {
            StoryOutput(Drop_I00_Hand);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Face(IFOrderSummary order)
    {
        bool handled = false;

        if ( order.Id == O_Touch.Id )
        {
            StoryOutput(Touch_I00_Face);
            handled = true;
        }
        else if (order.Id == O_Drop.Id)
        {
            StoryOutput(Drop_I00_Face);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Mind(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drop.Id)
        {
            StoryOutput(Drop_I00_Mind);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Head(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I00_Head);
            handled = true;
        }
        else if (order.Id == O_Drop.Id)
        {
            StoryOutput(Drop_I00_Head);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Skin(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Touch.Id || order.Id == O_Stroke.Id)
        {
            StoryOutput(Touch_I00_Skin);
            handled = true;
        }
        else if (order.Id == O_Bite.Id)
        {
            StoryOutput(Bite_I00_Skin);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Hat(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I18_Gravecross_Crooked.Location.Id != L18_Outside_Pirates_Lair.Id)
        {
            StoryOutput(Take_I00_Hat);

            CG.TransferObject(I00_Hat, Hero);
            GG.SetScoreToken( SC_Hat_Taken);
            I00_Hat.ResetDescriptionLoc();
            handled = true;
        }
        else if (order.Id == O_Dress.Id && I00_Hat.IsDressed == false)
        {
            bool doDress = true;
            if(I00_Hat.Location.Id != Hero.Id)
            {
                DoOrder(O_Take, I00_Hat, null, null);
                GG.SetScoreToken(SC_Hat_Taken);
            }
            if (I00_Hat.Location.Id != Hero.Id)
            {
                doDress = false;
            }

            if (doDress == true)
            {
                StoryOutput(Wear_Hat);
                if (I00_Jacket.Location.Id == Hero.Id && I00_Jacket.IsDressed == true && SC_Pirate_Look.Active == false)
                {
                    if (ST_Curtz_Know.Val == 0)
                    {
                        StoryOutput(Wear_Hat_Curtz_Unknown);

                    }
                    else
                    {
                        StoryOutput(Wear_Hat_Curtz_Known);
                    }

                    StoryOutput(Pirate_Look);

                    GG.SetScoreToken(SC_Pirate_Look);
                }
                I00_Hat.IsDressed = true;
            }
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && (order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I05_Water.Id || order.ObjectId2 == I04_Waterfall.Id || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I04_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I17_River.Id || order.ObjectId2 == I17_Water.Id))
        {
            StoryOutput(Fill_I00_Hat_Water);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Hat_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StoryOutput(Give_Hat_Big_Zombie_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Give_Hat_Small_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Parotti.Id)
        {
            StoryOutput(Give_Hat_Parotti_Fail);
            handled = true;
        }
        else if ((order.Id == O_Put_On.Id || order.Id == O_Put_At.Id) && ( order.ObjectId2 == I14_Stone_Statue.Id || order.ObjectId2 == I14_Open_Stone_Statue.Id) )
        {
            StoryOutput(Put_Hat_Statue_Fail);
            handled = true;
        }
        else if ( order.Id == O_Remove.Id )
        {
            handled = DoOrder(O_Undress, I00_Hat, null, null);
        }
        return (handled);
    }
    public bool Handle_I00_Hip_Flask(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Hip_Flask.Location.Id == I18_Big_Hole.Id && SC_Rum_Taken.Active == false)
        {
            StoryOutput(Take_I00_Hip_Flask);

            CG.TransferObject(I00_Hip_Flask, Hero);
            CG.TransferObject(I18_Gravecross_Crooked, L18_Outside_Pirates_Lair);
            CG.TransferObject(I18_Big_Hole, I00_Zerotank2);
            GG.SetScoreToken(SC_Rum_Taken);

            // Hier erhält das Objekt seinen endgültigen Namen
            I00_Hip_Flask.IFWordsE = new();
            I00_Hip_Flask.IFWordsG = new();
            I00_Hip_Flask.IFWordsS = new();
            I00_Hip_Flask.SynIFWordsE = new();
            I00_Hip_Flask.SynIFWordsG = new();
            I00_Hip_Flask.SynIFWordsS = new();
            I00_Hip_Flask.AddNamesG(Sex.male, Article.yes, N_G_Flachmann)
            .AddNamesE(Sex.female, Article.yes, N_E_Hip, N_E_Flask)
            .AddNamesS(Sex.female, Article.yes, N_S_Petaca)
            .AddSynNamesG(N_G_Flasche, N_G_Rum, N_G_Metall, A_G_metallen, N_G_Alkohol)
            .AddSynNamesE(AN_E_Metal, N_E_Alcohol, N_E_Rum, A_E_metallic)
            .AddSynNamesS(N_S_Metal, N_S_Alcohol, N_S_Ron, A_S_metalica)
            .AddDescription(() => Examine_I00_Hip_Flask);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Put_On.Id) && order.ObjectId2 == I16_Leaf_Litter.Id)
        {
            StoryOutput(Pour_I00_Hip_Flask);
            CG.TransferObject(I00_Hip_Flask, I00_Zerotank);
            CG.TransferObject(I16_Leaf_Litter, I00_Zerotank);
            CG.TransferObject(I16_Rum_Soaked_Leaf_Litter, L16_Hill);
            GG.SetScoreToken(SC_Rum_Leaves);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Put_On.Id) && ( order.ObjectId2 == I00_Sack_With_Foliage.Id || order.ObjectId2 == I15_Leaf_Pile.Id || order.ObjectId2 == I15_Dry_Leaves.Id) )
        {
            StoryOutput(Pour_I00_Hip_Flask_Fail2);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I00_Hip_Flask_Fail);
            handled = true;
        }
        else if (order.Id == O_Smell.Id)
        {
            StoryOutput(Smell_I00_Hip_Flask);
            handled = true;
        }
        else if (order.Id == O_Put_In.Id && order.ObjectId2 == I00_Thick_Book.Id )
        {
            StoryOutput(Put_In_I00_Hip_Flask_Book);
            handled = true;
        }
        else if (order.Id == O_Examine_In.Id)
        {
            if (I00_Hip_Flask.IsClosed == true)
            {
                StoryOutput(Look_In_I00_Hip_Flask_Fail);

            }
            else
            {
                StoryOutput(Look_In_I00_Hip_Flask);

            }
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Parotti.Id)
        {
            StoryOutput(Give_Schnaps_To_Parotti_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Monkey.Id)
        {
            StoryOutput(Give_Schnaps_To_Monkey_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StoryOutput(Give_Schnaps_To_Big_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Give_Schnaps_To_Small_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I27_Door.Id)
        {
            StoryOutput(Give_Schnaps_To_Door_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && (order.ObjectId2 == I00_Ghostpirates.Id || order.ObjectId2 == I00_Old_Ghostpirate.Id || order.ObjectId2 == I00_Beardy_Ghostpirate.Id || order.ObjectId2 == I00_Dynamic_Ghostpirate.Id))
        {
            StoryOutput(Give_Schnaps_To_Ghostpirates_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I23_Dr_Brown.Id)
        {
            StoryOutput(Give_Schnaps_To_Dr_Brown_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id) && order.ObjectId2 != I16_Leaf_Litter.Id)
        {
            StoryOutput(Pour_I00_Hip_Flask_Fail);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I00_Jacket(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Jacket.Location.Id == I00_Small_Zombie.Id)
        {
            StoryOutput(Take_Jacket_Fail);
            handled = true;
        }
        else if ( order.Id == O_Dress.Id && I00_Jacket.IsDressed == false )
        {
            bool doDress = true;

            if(I00_Jacket.Location.Id != Hero.Id)
            {
                DoOrder(O_Take, I00_Jacket, null, null);
            }
            if (I00_Jacket.Location.Id != Hero.Id)
            {
                doDress = false;
            }

            if (doDress == true)
            {
                StoryOutput(Wear_Jacket);
                I00_Jacket.IsDressed = true;
                if (I00_Hat.Location.Id == Hero.Id && I00_Hat.IsDressed == true && SC_Pirate_Look.Active == false)
                {
                    StoryOutput(Pirate_Look);

                    GG.SetScoreToken(SC_Pirate_Look);
                }
            }
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Jacket_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StoryOutput(Give_Jacket_Big_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Give_Jacket_Small_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Remove.Id)
        {
            handled = DoOrder(O_Undress, I00_Jacket, null, null);
        }
        return (handled);
    }
    public bool Handle_I00_Lighter(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_UseW.Id && order.ObjectId2 == I16_Leaf_Litter.Id )
        {
            DoOrder(O_Light_With, I16_Leaf_Litter, I00_Lighter, null);
            handled = true;
        }
        else if (order.Id == O_UseW.Id && order.ObjectId2 == I16_Wet_Leaf_Litter.Id)
        {
            DoOrder(O_Light_With, I16_Wet_Leaf_Litter, I00_Lighter, null);
            handled = true;
        }
        else if (order.Id == O_UseW.Id && order.ObjectId2 == I16_Burning_Leaf_Litter.Id)
        {
            DoOrder(O_Light_With, I16_Burning_Leaf_Litter, I00_Lighter, null);

            handled = true;
        }
        else if (order.Id == O_UseW.Id && order.ObjectId2 == I16_Rum_Soaked_Leaf_Litter.Id)
        {
            DoOrder(O_Light_With, I16_Rum_Soaked_Leaf_Litter, I00_Lighter, null);

            handled = true;
        }
        else if ( order.Id == O_UseW.Id )
        {
            DoOrder(O_Light_With, order.Object2, I00_Lighter, null);

            handled = true;

        }
        else if ( order.Id == O_Turn_On.Id || order.Id == O_Use.Id )
        {
            StoryOutput(Turn_On_Lighter);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Leaf_Blower(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Activate.Id || order.Id == O_Turn_On.Id || order.Id == O_Use.Id || order.Id == O_Switch_On.Id)
        {
            StoryOutput(Turn_On_Leaf_Blower);
            handled = true;
        }
        else if ( order.Id == O_Stop.Id || order.Id == O_Switch_Off.Id)
        {
            StoryOutput(Turn_Off_Leaf_Blower_Fail);
            handled = true;
        }
        else if ( order.Id == O_Charge_With.Id && order.ObjectId2 == I28_Charging_Cable.Id )
        {
            StoryOutput(Charge_Leaf_Blower_Fail);
            handled = true;

        }
        else if (order.Id == O_Charge.Id && Hero.Location.Id == L28_Alien_HQ.Id)
        {
            StoryOutput(Charge_Leaf_Blower_Solo_Fail);
            handled = DoOrder(O_Charge_With, I00_Leaf_Blower, I28_Charging_Cable, null);

        }
        else if ( ( order.Id == O_Open_With.Id || order.Id == O_Break_With.Id ) && order.ObjectId2 == I00_Crowbar.Id )
        {
            StoryOutput(Break_Leaf_Blower_Fail);
            handled = true;

        }
        else if (order.Id == O_Repair.Id )
        {
            StoryOutput(Repair_Leaf_Blower_Fail);
            handled = true;

        }
        else if (order.Id == O_Use.Id || order.Id == O_UseW.Id)
        {
            StoryOutput(Repair_Leaf_Blower_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool ObjHandle_I00_Lighter(IFOrderSummary order)
    {
        bool handled = false;
        if( order.Id == O_Light_With.Id )
        {
            if( order.Object1.IsLightable == true )
            {
                StoryOutput(Fail_Light_Object_Lighter_01, order.Object1);

            }
            else
            {
                StoryOutput(Fail_Light_Object_Lighter_02, order.Object1);

            }
            handled = true;
        }


        return handled;
    }
    public bool Handle_I00_Long_Fabric_Strips(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && order.ObjectId2 == I08_Mast.Id)
        {
            if (ST_Stripes_Ship_Mast.Val == 0)
            {
                StoryOutput(Tie_Stripes_Mast_Ok);
                CG.TransferObject(I00_Long_Fabric_Strips, L08_Ship_Deck);
                ST_Stripes_Ship_Mast.Val = 1;
                if( ST_Stripes_Ship_Wheel.Val > 0 )
                {
                    I00_Long_Fabric_Strips.AddDescriptionLoc(() => Examine_I00_Long_Fabric_Strips2);
                    I00_Long_Fabric_Strips.AddDescription(() => LocDesc_I00_Long_Fabric_Strips);
                }

                handled = true;

            }
            else
            {
                StoryOutput(Tie_Stripes_Mast_Fail);
                handled = true;

            }
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && order.ObjectId2 == I08_Steering_Wheel.Id)
        {
            if (ST_Stripes_Ship_Wheel.Val == 0)
            {
                StoryOutput(Tie_Stripes_Wheel_Ok);
                CG.TransferObject(I00_Long_Fabric_Strips, L08_Ship_Deck);
                ST_Stripes_Ship_Wheel.Val = 1;
                if (ST_Stripes_Ship_Wheel.Val > 0)
                {
                    I00_Long_Fabric_Strips.AddDescriptionLoc(() => Examine_I00_Long_Fabric_Strips2);
                    I00_Long_Fabric_Strips.AddDescription(() => LocDesc_I00_Long_Fabric_Strips);
                }

                handled = true;

            }
            else
            {
                StoryOutput(Tie_Stripes_Wheel_Fail);
                handled = true;

            }
        }
        else if (order.Id == O_Take.Id && (ST_Stripes_Ship_Mast.Val > 0 || ST_Stripes_Ship_Wheel.Val > 0))
        {
            StoryOutput(Take_Stripes_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I36_Winch_Line_End.Id || order.ObjectId2 == I00_Line.Id))
        {
            StoryOutput(Tie_Long_Strip_Line_End_Fail);
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I08_Mast.Id || order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I08_Steering_Wheel.Id || order.ObjectId2 == I08_Rope.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) )
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail2, order.Object1, order.Object2);
            handled = true;

        }
        else if ( order.Id == O_Turn.Id || order.Id == O_Wrap.Id || order.Id == O_Use.Id || order.Id == O_Twist.Id || ( order.Id == O_Wrap_Around.Id && order.ObjectId2 == order.ObjectId1) || order.Id == O_Tie.Id || (order.Id == O_Tie_With.Id && order.ObjectId2 == order.ObjectId1)) 
        {
            StoryOutput(Turn_I00_Fabrics_Fail );
            handled = true;

        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.ObjectId2 == I36_Crank.Id)
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Long_Rope(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && order.ObjectId2 == I36_Winch_Line_End.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Attach_To, I36_Winch_Line_End, I00_Long_Rope, null);
            handled = Handle_I36_Winch_Line_End(order2);
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I08_Mast.Id || order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I08_Steering_Wheel.Id || order.ObjectId2 == I08_Rope.Id))
        {
            StoryOutput(Tie_I00_Fabrics_Somewhere_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id ) && ( order.ObjectId2 == I00_Line.Id || order.ObjectId2 == I00_Extended_Winch_Line.Id ) )
        {
            StoryOutput(Tie_Rope_Line_Fail );
            handled = true;
        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.ObjectId2 == I36_Crank.Id)
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }
        return (handled);
    }


    public bool Handle_I00_Makeshift_Paddle(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Paddle.Id || order.Id == O_Use.Id )
        {
            handled = DoPaddleSoloGame(order);
        }
        return (handled);
    }
    public bool Handle_I00_Metal_Bucket_Slime(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id) && ( order.ObjectId2 == I14_Grass.Id || order.ObjectId2 == I14_Path.Id ) )
        {
            StoryOutput(Pour_Slime_Grass);
            ST_Grass_Slippery.Val = 10;
            CG.TransferObject(I00_Metal_Bucket_Slime, I00_Zerotank2);
            CG.TransferObject(I00_Metal_Bucket, Hero);
            GG.SetScoreToken(SC_Pour_Goo_Grass);

            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id) && order.ObjectId2 == I00_String.Id && I00_String.Location.Id == L14_Jungle_Clearing.Id )
        {
            StoryOutput(Pour_Slime_String);
            handled = true;
        }
        else if (order.Id == O_Pour_Solo.Id || order.Id == O_Tip_Solo.Id)
        {
            if (Hero.Location.Id == L14_Jungle_Clearing.Id)
            {
                IFOrderSummary order2 = CreateOrder(O_Pour_At, I00_Metal_Bucket_Slime, I14_Grass, null);
                handled = Handle_I00_Metal_Bucket_Slime(order2);
            }
            else
            {
                StoryOutput(Pour_Slime_Failed);
                handled = true;

            }

        }
        else if (order.Id == O_Take.Id && I00_Metal_Bucket_Slime.Location.Id == L20_Lookout.Id )
        {
            StoryOutput(Take_Slime_Bucket);
            CG.TransferObject(I00_Metal_Bucket_Slime, Hero);
            GG.SetScoreToken(SC_Metal_Bucket_Taken);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id))
        {
            StoryOutput(Pour_Slime_Bucket_Somewhere_Fail);
            handled = true;
        }
        else if ( order.Id == O_Examine_In.Id || order.Id == O_Search.Id )
        {
            StoryOutput( Examine_I00_Metal_Bucket_Slime );
            handled = true;

        }
        return (handled);
    }

    public bool Handle_I00_Microspikes(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Microspikes.Location.Id == I18_Chest.Id)
        {
            StoryOutput(Take_Spikes);
            CG.TransferObject( I00_Microspikes, Hero);
            GG.SetScoreToken(SC_Microspikes_Taken);
            handled = true;
        }
        else if (order.Id == O_Dress.Id  && I00_Microspikes.IsDressed == false && ST_Microspikes.Val == 0 )
        {
            bool doDress = true;
            if(I00_Microspikes.Location.Id != Hero.Id)
            {
                DoOrder(O_Take, I00_Microspikes, null, null);
            }
            if (I00_Microspikes.Location.Id != Hero.Id)
            {
                doDress = true;
            }

            if (doDress == true)
            {

                StoryOutput(Wear_Spikes);
                I00_Microspikes.IsDressed = true;
                ST_Microspikes.Val = 1;
                GG.SetScoreToken(SC_Microspikes_Worn);
                L16_Hill.GetLocation().Accessible = true;
                L17_River.GetLocation().Accessible = true;
            }
            handled = true;
        }
        else if ( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Microspikes_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Monkey(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StartDialog(I00_Monkey, Monkey_Standard, Talk_Monkey);
            handled = true;
        }
        else if (order.Id == O_Kiss.Id)
        {
            StoryOutput(Kiss_Monkey_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Beat_With.Id && ( order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Rake.Id || order.ObjectId2 == I00_Crowbar.Id)) || order.Id == O_Beat.Id ) 
        {
            StoryOutput(Beat_Monkey_Fail);
            handled = true;
        }
        else if ( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id )
        {
            StoryOutput(Light_Monkey_Fail);
            handled = true;

        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Coconut.Id)
        {
            StoryOutput(Give_I00_Coconut_Monkey_Fail);

            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Monkey, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Monkey, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id || order.Id == O_Listen_To.Id )
        {
            StoryOutput(Listen_Monkey_Ok);
            handled = true;

        }
        return (handled);
    }
    public bool HandleObj_I00_Monkey(IFOrderSummary order)
    {
        bool handled = false;

        if( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && order.ObjectId1 == I00_Protein_Bar.Id )
        {
            /*
            IFDialogEntry ifde = I00_Monkey.Dialogs[0].FindIdEntry((ID)(int)MonkeyDial.main_protein_start);
            if (ifde != null)
            {
                if (ifde.GetState() == IFGame.State.once)
                {
                    CurrentDialog.SetUsed(ifde.Id);
                }
            }
            */

            StartDialog(I00_Monkey, Monkey_Standard, Talk_Monkey, (ID)(int)MonkeyDial.main_protein_start );
            handled = true;
        }

        return (handled);
    }

    public bool Handle_I00_Mussel(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Mussel.Location.Id == L31_Under_Water.Id )
        {             
            StoryOutput(Take_I00_Mussel);
            CG.TransferObject(I00_Mussel, Hero);
            handled = true;
        }
        else if ( order.Id == O_UseW.Id )
        {
            handled = DoOrder(O_Cut_With, order.Object2, order.Object1, null);
        }
        return (handled);
    }
    public bool Handle_I00_Neopren_Suit(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Grease_With.Id || order.Id == O_Rub_With.Id ) && order.ObjectId2 == I00_Algae.Id)
        {
            bool dressNeopren = false;
            if (I00_Neopren_Suit.IsDressed)
            {
                dressNeopren = true;
                I00_Neopren_Suit.IsDressed = false;
            }
            StoryOutput(Grease_Suit_Ok);
            CG.TransferObject(I00_Algae, I00_Zerotank2);
            CG.TransferObject(I00_Neopren_Suit, I00_Zerotank2);
            CG.TransferObject(I00_Neopren_Suit_Protected, Hero);
            GG.SetScoreToken(SC_Algae_Taken);
            GG.SetScoreToken(SC_Suit_Algae);

            if( dressNeopren == true )
            {
                I00_Neopren_Suit_Protected.IsDressed = true;
            }

            handled = true;
        }
        else if (order.Id == O_Take.Id && I00_Neopren_Suit.Location.Id == I33_Rock.Id )
        {
            // NW
            StoryOutput(Take_I00_Neopren_Suit);
            CG.TransferObject(I00_Neopren_Suit, Hero);
            GG.SetScoreToken(SC_Suit_Taken);
            I00_Neopren_Suit.ResetDescriptionLoc();

            handled = true;
        }
        else if (order.Id == O_Dress.Id && I00_Neopren_Suit.IsDressed == false && I00_Jacket.IsDressed )
        {
            if( I00_Neopren_Suit.Location.Id != Hero.Id )
            {
                handled = DoOrder(O_Take, I00_Neopren_Suit, null, null);
            }

            if (I00_Neopren_Suit.Location.Id == Hero.Id)
            {
                StoryOutput(Wear_I00_Neopren_Suit_Over_Jacket);
                I00_Neopren_Suit.IsDressed = true;

                handled = true;
            }
        }
        else if (order.Id == O_Drop.Id || order.Id == O_Put_In.Id || order.Id == O_Put_At.Id || order.Id == O_Put_On.Id || order.Id == O_Put_Behind.Id || order.Id == O_Put_Under.Id)
        {
            StoryOutput(Drop_I00_Suit_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Neopren_Suit_Protected(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drop.Id || order.Id == O_Put_In.Id || order.Id == O_Put_At.Id || order.Id == O_Put_On.Id || order.Id == O_Put_Behind.Id || order.Id == O_Put_Under.Id)
        {
            StoryOutput(Drop_I00_Suit_Fail);
            handled = true;

        }
        return (handled);
    }


    public bool Handle_I00_Note(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Note.Location.Id == I16_Mast.Id)
        {
            StoryOutput(Take_I00_Note_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Pull.Id || (order.Id == O_Pull_From.Id && order.ObjectId2 == I16_Mast.Id) ) && I00_Note.Location.Id == I16_Mast.Id)
        {
            StoryOutput(Pull_I00_Note_Fail);
            handled = true;
        }
        else if ( order.Id == O_Read.Id || order.Id == O_Examine.Id)
        {
            StoryOutput(I00_Note.Description());

            if( ST_Poetry_Sentence1.Val > 0 )
            {
                StoryOutput(Poetry_01);
            }
            if (ST_Poetry_Sentence2.Val > 0)
            {
                StoryOutput(Poetry_02);
            }
            if (ST_Poetry_Sentence3.Val > 0)
            {
                StoryOutput(Poetry_03);
            }
            if (ST_Poetry_Sentence4.Val > 0)
            {
                StoryOutput(Poetry_04);
            }

            handled = true;
        }
        else if ( order.Id == O_Drop.Id || order.Id == O_Put_In.Id || order.Id == O_Put_At.Id || order.Id == O_Put_On.Id || order.Id == O_Put_Behind.Id || order.Id == O_Put_Under.Id )
        {
            StoryOutput(Drop_I00_Note_Fail);
            handled = true;

        }
        else if ( ( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id ) || ( order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id ) )
        {
            StoryOutput(Burn_I00_Note_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Old_Ghostpirate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Dynamic_Ghostpirate.Location.Id == L26_Lair.Id)
        {
            StartDialog(I00_Beardy_Ghostpirate, Beardy_Ghostpirate_Standard, Talk_Ghostpirates);
            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Ghostpirates_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Old_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Old_Ghostpirate, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id)
        {
            StoryOutput(Listen_Ghostpirates);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Parotti(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Catch.Id)
        {
            StoryOutput(Take_I00_Parroti_Fail);
            handled = true;
        }
        else if (order.Id == O_Talk.Id)
        {
            StartDialog(I00_Parotti, Parrot_Standard, Talk_Parotti);
            handled = true;
        }
        else if (I00_Parotti.Location.Id == Hero.Id && (order.Id == O_Drop.Id || order.Id == O_Put_In.Id || order.Id == O_Put_On.Id || order.Id == O_Put_At.Id || order.Id == O_Put_Behind.Id || order.Id == O_Put_Under.Id))
        {
            StoryOutput(Drop_I00_Parroti_Fail);
            handled = true;
        }
        else if (order.Id == O_Kiss.Id  )
        {
            StoryOutput( Kiss_Parrot_Fail );
            handled = true;
        }
        else if (order.Id == O_Touch.Id)
        {
            StoryOutput(Touch_Parotti_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Parotti_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Beat_With.Id || order.Id == O_Kill_With.Id ) && ( order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id ))
        {
            StoryOutput(Beat_Parotti_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id ))
        {
            StoryOutput(Light_Parotti_Fail);
            handled = true;
        }
        else if (order.Id == O_Catch.Id )
        {
            StoryOutput(Catch_Parotti_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == true)
        {
            StoryOutput(Give_Parotti_Fail);
            handled = true;
        }
        else if ( order.Id == O_Give_To.Id && order.Object2.IsTalkable == false )
        {
            DoOrder(O_Give_To, order.Object2, I00_Parotti, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id )
        {
            DoOrder(O_Show_To, order.Object2, I00_Parotti, null);
            handled = true;
        }
        else if (order.Id == O_Listen_To.Id || order.Id == O_Listen.Id)
        {
            StoryOutput(Listen_I00_Parroti);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I00_Pennant(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Read.Id)
        {
            ST_Pennant_Know.Val = 1;
        }

        if (I00_Pennant.Location.Id == Hero.Id && (order.Id == O_Examine.Id || order.Id == O_Read.Id))
        {
            StoryOutput(Examine_I00_Pennant2);
            ST_Code_Console_Know.Val = 1;
            GG.SetScoreToken(SC_Code_Received);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Examine.Id || order.Id == O_Read.Id))
        {
            StoryOutput(Examine_I00_Pennant);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Take.Id ))
        {
            StoryOutput(Take_I00_Pennant_Fail);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Take_With.Id) && ( order.ObjectId2 == I00_Bamboo_Stick.Id ) )
        {
            StoryOutput(Take_I00_Pennant_Fail_Bamboo_Stick_Too_Short);
            handled = true;
        }
        else if (I00_Pennant.Location.Id != I08_Mast.Id && (order.Id == O_Take_With.Id) && (order.ObjectId2 == I00_Bamboo_Stick.Id))
        {
            StoryOutput(Parotti_Pennant_Reaction);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Take_With.Id) && (order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Take_I00_Pennant_Fail_Rake_Too_Short);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Take_With.Id) )
        {
            StoryOutput(Take_I00_Pennant_Fail);
            handled = true;
        }
        else if (I00_Pennant.Location.Id == I08_Mast.Id && (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Parotti.Id ))
        {
            StartDialog(I00_Parotti, Parrot_Standard, Talk_Parotti, (ID)(int)ParottiDial.main_pennant_start);

            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            if( I00_Pennant.Location.Id == Hero.Id )
            {
                StoryOutput(Light_Pennant_Fail);
            }
            else
            {
                StoryOutput(Light_Pennant_Fail2);

            }
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I00_Plastic_Bucket(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && ST_Take_Plastic_Bucket.Val < 3)
        {
            StoryOutput(Take_I00_Plastic_Bucket);
            if (ST_Take_Plastic_Bucket.Val == 0)
                ST_Take_Plastic_Bucket.Val = 1;

            handled = true;
        }
        else if (order.Id == O_Take.Id && I00_Plastic_Bucket.Location.Id == I26_Cleaning_Cabinet.Id)
        {
            StoryOutput(Take_I00_Plastic_Bucket_Ok);
            CG.TransferObject(I00_Plastic_Bucket, Hero);
            GG.SetScoreToken(SC_Bucket_Taken);
            handled = true;
        }
        else if ((order.Id == O_Fill_With.Id || order.Id == O_UseW.Id ) && (order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I05_Water.Id || ( order.ObjectId2 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0) || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I04_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I17_River.Id || order.ObjectId2 == I17_Water.Id || order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Water_Tub.Id))
        /*
        else if ( ( order.Id == O_Fill_With.Id || order.Id == O_UseW.Id ) && (order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I05_Water.Id || order.Id == O_Fill_In.Id || ( order.ObjectId2 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0 ) || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I04_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I17_River.Id || order.ObjectId2 == I17_Water.Id || order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Water_Tub.Id))
        */
        {
            StoryOutput(Fill_I00_Plastic_Bucket);
            CG.TransferObject(I00_Plastic_Bucket, I00_Zerotank);
            CG.TransferObject(I00_Plastic_Bucket_Water, Hero);
            GG.SetScoreToken(SC_Bucket_Filled);
            handled = true;
        }
        else if ( order.Id == O_Fill.Id && Hero.Location.Id == L01_Beach.Id )
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I01_Water, null );
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L03_Bay.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I03_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L04_Stone_Path.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I04_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L05_Stone_Path_Cave.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I05_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L07_Beach_Ship.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I07_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L09_Ship_Below_Deck.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I09_Water_Leak, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L17_River.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I17_Water, null);
        }

        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I17_Waterfall.Id)
        {
            StoryOutput(Fill_I00_Plastic_Bucket_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Tip_In.Id || order.Id == O_Scatter_At.Id) && order.ObjectId2 == I09_Tub.Id)
        {
            StoryOutput(Pour_I00_Plastic_Bucket_Fail);
            handled = true;
        }
        else if (order.Id == O_Wipe_Off.Id )
        {
            StoryOutput(Wipe_Off_I00_Plastic_Bucket_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool HandleObj_I00_Plastic_Bucket(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Fill_In.Id || order.Id == O_UseW.Id) && (order.ObjectId1 == I01_Water.Id || order.ObjectId1 == I03_Water.Id || order.ObjectId1 == I04_Water.Id || order.ObjectId1 == I05_Water.Id  || (order.ObjectId1 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0) || order.ObjectId1 == I07_Water.Id || order.ObjectId1 == I04_Sea.Id || order.ObjectId1 == I03_Sea.Id || order.ObjectId1 == I01_Sea.Id || order.ObjectId1 == I07_Sea.Id || order.ObjectId1 == I17_River.Id || order.ObjectId1 == I17_Water.Id || order.ObjectId1 == I09_Water_Leak.Id || order.ObjectId1 == I09_Water_Tub.Id))
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L01_Beach.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I01_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L03_Bay.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I03_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L04_Stone_Path.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I04_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L07_Beach_Ship.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I07_Water, null);
        }
        else if (order.Id == O_Fill.Id && Hero.Location.Id == L17_River.Id)
        {
            StoryOutput(Fill_With_Water);
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, I17_Water, null);
        }

        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I17_Waterfall.Id)
        {
            StoryOutput(Fill_I00_Plastic_Bucket_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Put_On.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Tip_In.Id || order.Id == O_Scatter_At.Id) && order.ObjectId2 == I09_Tub.Id)
        {
            StoryOutput(Pour_I00_Plastic_Bucket_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I00_Plastic_Bucket_Water(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Tip_In.Id || order.Id == O_Empty_At.Id || order.Id == O_Scatter_At.Id) && order.ObjectId2 == I16_Burning_Leaf_Litter.Id)
        {
            StoryOutput(Extinguish_Burning_Leaf_Litter);
            CG.TransferObject(I16_Burning_Leaf_Litter, I00_Zerotank2);
            CG.TransferObject(I16_Wet_Leaf_Litter, L16_Hill);
            CG.TransferObject(I00_Plastic_Bucket_Water, I00_Zerotank3);
            CG.TransferObject(I00_Plastic_Bucket, Hero);
            GG.SetScoreToken(SC_Leaf_Extinguished);
            handled = true;
        }
        else if ( ( order.Id == O_Pour_At.Id || order.Id == O_Tip_At.Id || order.Id == O_Empty_At.Id || order.Id == O_Scatter_At.Id ) && order.ObjectId2 == I14_Grass.Id)
        {

            if (ST_Grass_Slippery.Val == 0)
            {
                StoryOutput(Pour_Water_Grass);
                ST_Grass_Slippery.Val = 1;
            }
            else if (ST_Grass_Slippery.Val == 1)
            {
                StoryOutput(Pour_Water_Grass2);
            }
            else
            {
                StoryOutput(Pour_Water_Grass3);

            }
            CG.TransferObject(I00_Plastic_Bucket_Water, I00_Zerotank);
            CG.TransferObject(I00_Plastic_Bucket, Hero);
            handled = true;
        }
        else if ( ( order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Tip_In.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I09_Tub.Id)
        {
            if (ST_Tub_Filled.Val == 0)
            {
                StoryOutput(Pour_Water_Tub);
                I09_Tub.AddDescription(() => Examine_I09_Tub2);
                CG.TransferObject(I09_Water_Tub, I09_Tub);
                L09_Ship_Below_Deck.AddDescLong(() => L09_Ship_Below_Deck_Long2);
                ST_Tub_Filled.Val = 1;
            }
            else 
            {
                StoryOutput(Pour_Water_Tub_Failed);
            }
            CG.TransferObject(I00_Plastic_Bucket_Water, I00_Zerotank);
            CG.TransferObject(I00_Plastic_Bucket, Hero);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Monkey.Id)
        {
            StoryOutput(Pour_Water_Monkey_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Parotti.Id)
        {
            StoryOutput(Pour_Water_Parrot_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StoryOutput(Pour_Water_Big_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Pour_Water_Small_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I23_Dr_Brown.Id)
        {
            StoryOutput(Pour_Water_Dr_Brown_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && ( order.ObjectId2 == I00_Ghostpirates.Id || order.ObjectId2 == I00_Old_Ghostpirate.Id || order.ObjectId2 == I00_Dynamic_Ghostpirate.Id || order.ObjectId2 == I00_Beardy_Ghostpirate.Id ) ) 
        {
            StoryOutput(Pour_Water_Ghostpirates_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I27_Door.Id)
        {
            StoryOutput(Pour_Water_Door_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Diary.Id)
        {
            StoryOutput(Pour_Water_Diary_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pour_At.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Empty_At.Id) && order.ObjectId2 == I00_Pennant.Id)
        {
            StoryOutput(Pour_Water_Pennant_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Pour.Id || order.Id == O_Pour_Solo.Id || order.Id == O_Empty.Id ) && Hero.Location.Id == L09_Ship_Below_Deck.Id )
        {
            StoryOutput(In_Tub);

            handled = DoOrder(O_Pour_In, I00_Plastic_Bucket_Water, I09_Tub, null);
        }
        else if ((order.Id == O_Pour.Id || order.Id == O_Pour_Solo.Id || order.Id == O_Empty.Id) && Hero.Location.Id == L16_Hill.Id && I16_Burning_Leaf_Litter.Location.Id == L16_Hill.Id)

        {
            StoryOutput(At_Burning_Leaf_Litter);
            handled = DoOrder(O_Pour_At, I00_Plastic_Bucket_Water, I16_Burning_Leaf_Litter, null);
        }
        else if ((order.Id == O_Pour.Id || order.Id == O_Pour_Solo.Id || order.Id == O_Empty.Id) && Hero.Location.Id == L14_Jungle_Clearing.Id)
        {
            handled = DoOrder(O_Pour_In, I14_Grass, null, null);
        }
        else if ( ( order.Id == O_Fill_With.Id || order.Id == O_UseW.Id) && (order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I05_Water.Id || (order.ObjectId2 == I04_Waterfall.Id && ST_Waterfall_Removed.Val == 0) || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I04_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I17_River.Id || order.ObjectId2 == I17_Water.Id || order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Water_Tub.Id))
        {
            StoryOutput(Fill_I00_Plastic_Bucket_Water_Fail);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I00_Plastic_Skull(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Use.Id)
        {
            if (ST_Skull_Loaded.Val == 0)
            {
                StoryOutput(Skull_Activate_Fail);
                GG.SetScoreToken(SC_Skull_Activated);
            }
            else
            {
                StoryOutput(Skull_Activate_Ok);
                GG.SetScoreToken(SC_Skull_Activated);
            }
            handled = true;
        }
        else if ( ( order.Id == O_Connect_With.Id || order.Id == O_Charge_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I28_Charging_Cable.Id)
        {
            StoryOutput(Load_Skull_Ok);
            ST_Skull_Loaded.Val = 1;
            GG.SetScoreToken(SC_Skull_Loaded);
            handled = true;

        }
        else if (order.Id == O_Charge.Id && Hero.Location.Id == L28_Alien_HQ.Id )
        {
            StoryOutput( With_Charging_Cable );
            handled = DoOrder(O_Charge_With, I00_Plastic_Skull, I28_Charging_Cable, null );

        }
        else if (order.Id == O_Charge.Id )
        {
            StoryOutput(Load_Skull_What);
            handled = true;

        }
        else if (order.Id == O_Take.Id && I00_Plastic_Skull.Location.Id == I05_Green_Box.Id)
        {
            StoryOutput(Take_Skull);
            CG.TransferObject( I00_Plastic_Skull, Hero);
            GG.SetScoreToken(SC_Skull_Taken);
            handled = true;

        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            if (ST_Skull_Loaded.Val == 0)
            {
                StartDialog(I00_Small_Zombie, Small_Zombie_Standard, Talk_Small_Zombie, (ID)(int)SmallZombieDial.main_skull_fail_start);
                handled = true;
            }
            else
            {
                StartDialog(I00_Small_Zombie, Small_Zombie_Standard, Talk_Small_Zombie, (ID)(int)SmallZombieDial.main_skull_start);

            }
            handled = true;

        }

        return (handled);

    }
    public bool HandleObj_I00_Plastic_Skull(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Attach_To.Id) 
        {
            handled = DoOrder(O_Attach_To, order.Object2, order.Object1, null );
        }

        return (handled);

    }

    public bool Handle_I00_Protein_Bar(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id && I00_Protein_Bar.Location.Id  == I10_Ledge.Id )
        {
            StoryOutput(Take_I00_Protein_Bar_Ledge_Ok);
            CG.TransferObject(I00_Protein_Bar, Hero);
            I00_Protein_Bar.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Protein_Bar_Taken);

            handled = true;
        }
        else if ( order.Id == O_Eat.Id )
        {
            StoryOutput(Eat_I00_Protein_Bar_Fail );
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I00_Pulser(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Press.Id || order.Id == O_Push.Id || order.Id == O_Use.Id)
        {
            if (Hero.Location.Id == L27_Shaft.Id && I27_Door.IsClosed == true)
            {
                StartDialog(I27_Door, Door_Standard, Talk_Door);
            }
            else
            {
                StoryOutput(Press_I00_Pulser);
            }

            handled = true;
        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I27_Door.Id )
        {
            StartDialog(I27_Door, Door_Standard, Talk_Door);
            handled = true;
        }
        else if (order.Id == O_Take.Id && I00_Pulser.Location.Id == L20_Lookout.Id )
        {
            StoryOutput(Take_Pulser);
            CG.TransferObject(I00_Pulser, Hero);
            GG.SetScoreToken(SC_Pulser_Taken);
            handled = true;
        }
        else if (order.Id == O_Activate.Id || order.Id == O_Use.Id)
        {
            StoryOutput(Activate_Pulser);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I23_Dr_Brown.Id)
        {
            StoryOutput(Show_I00_Pulser_Brown);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I00_Rake(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Rake.Location.Id == I19_Garden_Shed.Id )
        {
           StoryOutput(Take_Rake);
            CG.TransferObject(I00_Rake, Hero);
            GG.SetScoreToken( SC_Rake_Taken);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I00_Rag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id )
        {
            I00_Rag.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Rag_Taken);
            // richtig, hier folgt kein "handled = true"
        }
        else if ( ( order.Id == O_Plug_In.Id || order.Id == O_Fill_In.Id || order.Id == O_Stuff_In.Id || order.Id == O_Put_In.Id ) && order.ObjectId2 == I06_Big_Windhole.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I06_Big_Windhole, I00_Rag, null);
            handled = Handle_I06_Big_Windhole(order2);
            handled = true;
        }
        else if ( order.Id == O_Clean_With.Id || order.Id == O_UseW.Id )
        {
            StoryOutput(Clean_I00_Rag);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I00_Rope_End(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Move.Id) && ST_L07_Rope_Pulled.Val == 0)
        {
            ST_Try_L07_Rope_Pulled.Val = 1;
            StoryOutput(Pull_I00_Rope_End);
            handled = true;
        }
        else if ((order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Move.Id) && ST_L07_Rope_Pulled.Val == 1)
        {
            StoryOutput(Pull_I00_Rope_End2);
            handled = true;
        }
        else if ((order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Move.Id) && ST_L07_Rope_Pulled.Val == 2)
        {
            StoryOutput(Pull_I00_Rope_End3);
            handled = true;
        }
        else if ((order.Id == O_Take.Id) && ST_L07_Rope_Pulled.Val == 0)
        {
            StoryOutput(Take_I00_Rope_Fail01);
            handled = true;
        }
        else if ((order.Id == O_Take.Id) && ST_L07_Rope_Pulled.Val > 0)
        {
            StoryOutput(Take_I00_Rope_Fail02);
            handled = true;
        }
        else if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            if (ST_L07_Rope_Pulled.Val < 1)
            {
                ST_Try_L07_Rope_Pulled.Val = 1;

                StoryOutput(Climb_I00_Rope_End_Fail);

            }
            else if (ST_L07_Rope_Pulled.Val < 2)
            {
                ST_Try_L07_Rope_Pulled.Val = 1;
                StoryOutput(Climb_I00_Rope_End_Fail);

            }
            else if (I36_Winch_Line_End.Location.Id == Hero.Id || I00_Extended_Winch_Line_End.Location.Id == Hero.Id)
            {
                StoryOutput(Climb_I00_Rope_End_Fail2);

            }
            else
            {
                CG.TransferObject(Hero, LocRef.In, L08_Ship_Deck);
                // Absolute Besonderheit: Diese Aktion kann aufgerufen werden während der Schnellreise
                // Dann muss die Darstellung unterdrückt werden
                if (GG.Parser.Silence == false)
                {
                    StoryOutput(Climb_I00_Rope_End);
                    ShowLocation();
                }
                GG.SetScoreToken(SC_Ship_Entered);
                L07_Beach_Ship.LocationProp.LocDir[9] = L08_Ship_Deck.Id;

                if (I00_Parotti.Location.Id == Hero.Id && I00_Pennant.Location.Id == I08_Mast.Id)
                {
                    StoryOutput(Parotti_Pennant_Reaction);

                }

            }
            handled = true;
        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Push_With.Id || order.Id == O_Move_With.Id) && order.Object2.Id == I00_Bamboo_Stick.Id && ST_L07_Rope_Pulled.Val == 0)
        {
            StoryOutput(Pull_I00_Rope_End_Stick_Fail);
            handled = true;

        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Push_With.Id || order.Id == O_Move_With.Id) && order.Object2.Id != I00_Bamboo_Stick.Id && ST_L07_Rope_Pulled.Val == 0)
        {
            StoryOutput(Pull_I00_Rope_End_Fail);
            handled = true;

        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Push_With.Id || order.Id == O_Move_With.Id) && ST_L07_Rope_Pulled.Val >= 0)
        {
            StoryOutput(Pull_I00_Rope_End_Fail2);
            handled = true;

        }
        else if ( order.Id == O_Shoot_With.Id && ( order.ObjectId2 == I00_Arrow.Id || order.ObjectId2 == I00_Arrow_Cord.Id))
        {
            handled = DoOrder(O_Shoot_With_At, order.Object2, order.Object1, null);
        }
        else if (order.Id == O_Jump.Id || order.Id == O_Jump_At.Id)
        {
            if (ST_L07_Rope_Pulled.Val > 0)
            {
                StoryOutput(Jump_I00_Rope_End_Fail1);

            }
            else
            {
                StoryOutput(Jump_I00_Rope_End_Fail2);

            }
            handled = true;

        }
        else if (order.Id == O_Untie.Id)
        {
            if (ST_L07_Rope_Pulled.Val < 2)
            {
                StoryOutput(Untie_I00_Rope_End_Fail);

            }
            else
            {
                StoryOutput(Untie_I00_Rope_End_Fail2);

            }
            handled = true;
        }
        else if (order.Id == O_Fire.Id)
        {
            if( I00_Arrow.Location.Id == Hero.Id )
            {
                StoryOutput(Shoot_Arrow);
                handled = DoOrder(O_Shoot_With_At, I00_Arrow, I00_Rope_End, null);
            }
            else if ( I00_Arrow_Cord.Location.Id == Hero.Id )
            {
                StoryOutput(Shoot_Arrow_Cord);
                handled = DoOrder(O_Shoot_With_At, I00_Arrow_Cord, I00_Rope_End, null);
            }
        }
        else if (order.Id == O_Shoot_With.Id && order.Id == I00_Arrow.Id )
        {
            handled = DoOrder(O_Shoot_At, I00_Arrow, I00_Rope_End, null);
        }
        else if (order.Id == O_Shoot_With.Id && order.Id == I00_Arrow_Cord.Id)
        {
            handled = DoOrder(O_Shoot_At, I00_Arrow_Cord, I00_Rope_End, null);
        }
        else if ( ( order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id ) && order.ObjectId2 == I00_String.Id )
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && ( order.ObjectId2 == I36_Winch_Line_End.Id || order.ObjectId2 == I00_Extended_Winch_Line_End.Id) ) 
        {
            if(ST_L07_Rope_Pulled.Val < 2 )
            {
                StoryOutput(Tie_Ship_Rope_Line_Fail);

            }
            else
            {
                StoryOutput(Tie_Ship_Rope_Line_Fail2);

            }

            handled = true;

        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Arrow.Id)
        {
            if( ST_L07_Rope_Pulled.Val == 0 )
            {
                StoryOutput(Tie_Rope_Arrow_Fail3);

            }
            else
            {
                StoryOutput(Tie_Rope_Arrow_Fail);

            }
            handled = true;

        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Arrow_Cord.Id)
        {
            if (ST_L07_Rope_Pulled.Val == 0)
            {
                StoryOutput(Tie_Rope_Arrow_Fail3);

            }
            else
            {
                StoryOutput(Tie_Rope_Arrow_Fail);

            }
            handled = true;

        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            if (ST_L07_Rope_Pulled.Val == 0)
            {
                StoryOutput(Tie_Rope_Arrow_Fail3);

            }
            else
            {
                StoryOutput(Tie_Rope_Arrow_Fail);

            }
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_String.Id && ST_L07_Rope_Pulled.Val == 0))
        {
            StoryOutput(Tie_I00_String_Rope_End_Fail);
            handled = true;

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Bamboo_Stick.Id)
        {
            if (ST_L07_Rope_Pulled.Val == 0)
            {
                StoryOutput(Take_Rope_Stick_Fail);

            }
            else
            {
                StoryOutput(Take_Rope_Stick_Fail2);

            }
            handled = true;

        }
        else if ( ( order.Id == O_Cut_With.Id || order.Id == O_UseW.Id ) && order.ObjectId2 == I00_Mussel.Id)
        {
            StoryOutput(Cut_Rope_Mussel_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I00_Rum_Bottle(IFOrderSummary order)
    {
        bool handled = false;

        return (handled);
    }
    public bool Handle_I00_Sack(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Fill_With.Id || order.Id == O_UseW.Id ) && (order.ObjectId2 == I15_Leaf_Pile.Id || (order.ObjectId2 == I15_Dry_Leaves.Id && I15_Leaf_Pile.Location.Id == L15_Slope.Id)))
        {
            CG.TransferObject(I15_Leaf_Pile, I00_Zerotank2);
            CG.TransferObject(I00_Sack, I00_Zerotank2);
            CG.TransferObject(I00_Sack_With_Foliage, Hero);
            StoryOutput(Take_Leafs);
            GG.SetScoreToken(SC_Sack_Leaves);
            handled = true;
        }
        else if ((order.Id == O_Fill_With.Id || order.Id == O_UseW.Id) && (order.ObjectId2 == I15_Dry_Leaves.Id ) )
        {
            StoryOutput(Take_Leafs_Fail);
            handled = true;

        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I34_Treasure.Id)
        {
            if(SC_Treasure_Taken.Active == false )
            {
                StoryOutput(Take_Treasure);
                CG.TransferObject(I00_Sack, I00_Zerotank2);
                CG.TransferObject(I00_Sack_With_Treasure, Hero);
                I34_Treasure.AddDescription(() => Examine_I34_Treasure3);
                GG.SetScoreToken(SC_Treasure_Taken);

            }
            else
            {
                StoryOutput(Take_Treasure_Fail2);

            }
            handled = true;
        }
        else if ( order.Id == O_Take.Id && I00_Sack.Location.Id == I08_Locker.Id )
        {
            StoryOutput(Take_Sack);
            CG.TransferObject(I00_Sack, Hero);
            GG.SetScoreToken(SC_Sack_Taken);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Sack_Fail);
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Metal_Bucket_Slime.Id)
        {
            StoryOutput(Fill_Sack_Slime);
            handled = true;
        }
        else if ( ( order.Id == O_Fill_With.Id || order.Id == O_UseW.Id )  && ( order.ObjectId2 == I01_Water.Id || order.ObjectId2 == I01_Sea.Id || order.ObjectId2 == I03_Sea.Id || order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I04_Sea.Id || order.ObjectId2 == I04_Water.Id || order.ObjectId2 == I05_Water.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Water_Tub.Id || order.ObjectId2 == I17_Water.Id || order.ObjectId2 == I17_Waterfall.Id || order.ObjectId2 == I04_Waterfall.Id || order.ObjectId2 == I33_River.Id || order.ObjectId2 == I33_Water.Id)) 
        {
            StoryOutput(Fill_Sack_Water);
            handled = true;
        }
        else if (order.Id == O_Open.Id )
        {
            StoryOutput(Open_Sack_Ok);
            handled = true;
        }
        else if (order.Id == O_Close.Id)
        {
            StoryOutput(Close_Sack_Ok);
            handled = true;
        }
        if ((order.Id == O_Spread_On.Id || order.Id == O_Pour_At.Id || order.Id == O_Put_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Put_Under.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Empty_At.Id) )
        {
            StoryOutput(Spread_Sack_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Sack_With_Foliage(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Spread_On.Id || order.Id == O_Pour_At.Id || order.Id == O_Put_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Put_Under.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Empty_At.Id) && (order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I16_Lookout.Id))
        {
            CG.TransferObject(I00_Sack_With_Foliage, I00_Zerotank2);
            CG.TransferObject(I00_Sack, Hero);
            CG.TransferObject(I16_Leaf_Litter, L16_Hill);
            StoryOutput(Drop_Leafs);
            GG.SetScoreToken(SC_Leaves_Mast);
            handled = true;
        }
        else if ((order.Id == O_Spread_On.Id || order.Id == O_Pour_At.Id || order.Id == O_Put_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Put_Under.Id || order.Id == O_Tip_At.Id || order.Id == O_Scatter_At.Id || order.Id == O_Put_Beside.Id || order.Id == O_Empty_At.Id) && (order.ObjectId2 == I08_Mast.Id ))
        {
            StoryOutput(Drop_Leafs_Mast_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Sack_Foliage_Fail);
            handled = true;

        }
        else if ((order.Id == O_Pour.Id || order.Id == O_Pour_Solo.Id || order.Id == O_Empty.Id || order.Id == O_Empty_Solo.Id || order.Id == O_Spread.Id|| order.Id == O_Empty_At.Id) && Hero.Location.Id == L16_Hill.Id )
        {
            handled = DoOrder(O_Pour_At, I00_Sack_With_Foliage, I16_Mast, null);
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Not_Hungry);
            handled = true;

        }
        else if (order.Id == O_Smell.Id)
        {
            StoryOutput(Smell_Sack_Foliage);
            handled = true;

        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_Sack_Foliage_Ok);
            handled = true;
        }
        else if (order.Id == O_Close.Id)
        {
            StoryOutput(Close_Sack_Foliage_Ok);
            handled = true;
        }
        else if (order.Id == O_Drop.Id && Hero.Location.Id == L16_Hill.Id)
        {
            handled = DoOrder(O_Put_Beside, I00_Sack_With_Foliage, I16_Mast, null);
        }
        else if (order.Id == O_Empty.Id && Hero.Location.Id == L16_Hill.Id)
        {
            handled = DoOrder(O_Put_Beside, I00_Sack_With_Foliage, I16_Mast, null);
        }

            return (handled);

        }
    public bool Handle_I00_Sack_With_Treasure(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && (order.ObjectId2 == I00_Beardy_Ghostpirate.Id  || order.ObjectId2 == I00_Dynamic_Ghostpirate.Id || order.ObjectId2 == I00_Old_Ghostpirate.Id || order.ObjectId2 == I00_Ghostpirates.Id ))
        {
            StartDialog(I00_Beardy_Ghostpirate, Beardy_Ghostpirate_Standard, Talk_Ghostpirates, (ID)(int)GhostpiratesDial.main_treasure_deliver_start );

            handled = true;
        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_Sack_Treasure_Ok);
            handled = true;
        }
        else if (order.Id == O_Close.Id)
        {
            StoryOutput(Close_Sack_Treasure_Ok);
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I34_Treasure.Id)
        {
            StoryOutput(Take_Treasure_Fail2);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I00_Small_Zombie(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id && I00_Small_Zombie.Location.Id == L19_Inside_Pirates_Lair.Id)
        {
            StartDialog(I00_Small_Zombie, Small_Zombie_Standard, Talk_Small_Zombie);
            handled = true;
        }
        else if (order.Id == O_Beat.Id || order.Id == O_Kick.Id || order.Id == O_Beat_With.Id || order.Id == O_Attack.Id || order.Id == O_Attack_With.Id)
        {
            StoryOutput(Beat_Small_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Small_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Small_Zombie_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I00_Small_Zombie, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I00_Small_Zombie, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id || order.Id == O_Listen_To.Id )
        {
            if( I00_Jacket.Location.Id == I00_Small_Zombie.Id )
            {
                StoryOutput(Listen_Small_Zombie_Jacket);
                handled = true;

            }
            else
            {
                StoryOutput(Listen_Small_Zombie_Skull);
                handled = true;

            }
        }
        else if (order.Id == O_Fire.Id)
        {
            if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id) && I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Zombie_Fail);
            }
            else if ((I00_Arrow.Location.Id == Hero.Id || I00_Arrow_Cord.Location.Id == Hero.Id))
            {
                StoryOutput(Shoot_I00_Zombie_Fail2);
            }
            else if (I00_Bow.Location.Id == Hero.Id)
            {
                StoryOutput(Shoot_I00_Zombie_Fail3);
            }
            else
            {
                StoryOutput(Shoot_I00_Zombie_Fail4 );

            }

            handled = true;
        }
        return (handled);
    }

    public bool Handle_I00_Smartwatch(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Smartwatch.Location.Id == I00_Monkey.Id)
        {
            ST_View_Smartwatch.Val = 1;
            StoryOutput(Take_I00_Smartwatch_Fail);
            handled = true;
        }
        else if (order.Id == O_Examine.Id)
        {
            ST_View_Smartwatch.Val = 1;
            StoryOutput(Examine_I00_Smartwatch);

            if (I00_Smartwatch.Location.Id == I00_Monkey.Id)
            {
                StoryOutput(Examine_I00_Smartwatch_Monkey);
            }
            handled = true;

        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StartDialog(I00_Big_Zombie, Big_Zombie_Standard, Talk_Big_Zombie, (ID)(int)BigZombieDial.main_watch_start);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            StoryOutput(Show_I00_Smartwatch_Big_Zombie);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Small_Zombie.Id)
        {
            StoryOutput(Give_I00_Smartwatch_Small_Zombie_Fail);
            handled = true;
        }
        else if ((order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.ObjectId2 == I00_Monkey.Id)
        {
            StoryOutput(Give_I00_Smartwatch_Monkey_Fail);
            handled = true;
        }
        else if (I00_Smartwatch.Location.Id == I00_Zombie_Arm.Id && (order.Id == O_Pull.Id || order.Id == O_Take.Id))
        {
            GG.IFInputList.AddWaitEvent("IsArmThere");
            StoryOutput(Remove_I00_Smartwatch);
            I00_Smartwatch.IsDressed = false;
            CG.TransferObject(I00_Smartwatch, Hero);
            CG.TransferObject(I00_Zombie_Arm, I00_Zerotank2);
            I00_Smartwatch.ResetDescriptionLoc();
            GG.SetScoreToken(SC_Watch_Taken_Second);
            handled = true;

        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Smartwatch_Fail);
            handled = true;
        }
        else if (order.Id == O_Put_In.Id && order.ObjectId2 == I00_Plastic_Bucket_Water.Id)
        {
            StoryOutput(Put_In_Smartwatch_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Use.Id)
        {
            handled = DoOrder(O_Dress, order.Object1, null, null);
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I28_Console.Id)
        {
            StoryOutput(Connect_Smartwatch_Console_Fail);
            handled = true;

        }
        else if ( order.Id == O_Activate.Id || order.Id == O_Switch_On.Id )
        {
            StoryOutput(Activate_Smartwatch_Water_Fail);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_I00_String(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Take.Id || order.Id == O_Pull.Id) && ST_String_Untied.Val == 0)
        {
            StoryOutput(Take_I00_String_Fail);
            handled = true;
        }
        else if ((order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Untie.Id) && I00_String.Location.Id == L14_Jungle_Clearing.Id && ST_String_Palms.Val == 1 && I00_Zombie_Arm.Location.Id == I00_Zerotank.Id)
        {
            StoryOutput(Take_I00_String_Fail2);
            handled = true;
        }
        else if ((order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Untie.Id) && I00_String.Location.Id == L14_Jungle_Clearing.Id && ST_String_Palms.Val == 0 && I00_Zombie_Arm.Id == I00_Zerotank.Id)
        {
            StoryOutput(Untie_I00_String2);
            I00_String.AddDescription(() => Examine_I00_String2);
            I00_String.ResetDescriptionLoc();
            I00_String.IsBackground = false;

            I00_String.IsUntieableP1 = false;
            I00_String.IsUntieableP2 = false;
            I00_String.IsUntieable = false;
            CG.TransferObject(I00_String, Hero);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && ST_String_Untied.Val == 0)
        {
            StoryOutput(Tie_I00_String_Failed);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I14_Palms.Id || order.ObjectId2 == I14_Palm_Left.Id || order.ObjectId2 == I14_Palm_Right.Id) && (ST_String_Palms.Val == 0))
        {
            if( I00_Arrow_Cord.Location.Id != I00_Zerotank2.Id)
            {
                StoryOutput(Connect_I00_String_Palms_Fail);
                handled = true;

            }
            else
            {
                StoryOutput(Connect_I00_String_Palms);
                ST_String_Palms.Val = 1;
                I00_String.AddDescriptionLoc(() => LocDesc_I00_String_Palms);
                I00_String.IsBackground = true;
                GG.SetScoreToken(SC_Attach_String_Palms);
                CG.TransferObject(I00_String, L14_Jungle_Clearing);
                handled = true;

            }
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I14_Palms.Id || order.ObjectId2 == I14_Palm_Left.Id || order.ObjectId2 == I14_Palm_Right.Id) && (ST_String_Palms.Val > 0))
        {
            StoryOutput(Connect_I00_String_Palms_Fail2);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I08_Mast.Id || order.ObjectId2 == I16_Mast.Id || order.ObjectId2 == I08_Steering_Wheel.Id || order.ObjectId2 == I08_Rope.Id) )
        {
            StoryOutput(Tie_I00_String_Somewhere_Fail);
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Rope_End.Id && ST_L07_Rope_Pulled.Val == 0 ))
        {
            StoryOutput(Tie_I00_String_Rope_End_Fail);
            handled = true;

        }
        else if ( order.Id == O_Stretch.Id && order.ObjectId2 == I14_Palms.Id )
        {
            DoOrder(O_Connect_With, I00_String, I14_Palms, null );
            handled = true;
        }
        else if (order.Id == O_Untie.Id && ST_String_Untied.Val == 0)
        {
            StoryOutput(Untie_I00_String);

            ST_String_Untied.Val = 1;

            I00_String.AddDescription(() => Examine_I00_String2);
            I00_String.ResetDescriptionLoc();
            I00_String.IsBackground = false;

            I00_String.IsUntieableP1 = false;
            I00_String.IsUntieableP2 = false;
            I00_String.IsUntieable = false;
            CG.TransferObject(I00_String, Hero);
            GG.SetScoreToken(SC_String_untied);

            handled = true;
        }
        else if (order.Id == O_Untie.Id && ST_String_Palms.Val > 0)
        {
            I00_String.IsBackground = false;
            I00_String.ResetDescriptionLoc();
            StoryOutput(Untie_I00_String_Palms);
            ST_String_Palms.Val = 0;
            handled = true;
        }
        else if (order.Id == O_Take.Id && ST_String_Palms.Val > 0)
        {
            StoryOutput(Take_I00_String_Fail3);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.Object2.Id == I00_Arrow.Id)
        {
            Action_Tie_Arrow_String();
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id ) && ( order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I36_Winch_Line_End.Id || order.ObjectId2 == I00_Extended_Winch_Line_End.Id ))
        {
            StoryOutput(Tie_Winchline_String_Fail);
            handled = true;

        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && order.ObjectId2 == I00_String.Id)
        {
            StoryOutput(Tie_String_Stick_Fail);

            handled = true;
        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && order.ObjectId2 == I36_Crank.Id)
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Suitcase(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id )
        {
            StoryOutput(Take_I00_Suitcase_Fail);
            handled = true;
        }
        else if (order.Id == O_Clean_With.Id)
        {
            StoryOutput(Clean_I00_Suitcase_Fail);
            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I00_Suitcase_Fail);
            handled = true;

        }
        else if( order.Id == O_Search.Id )
        {
            handled = DoOrder(O_Examine_In, I00_Suitcase, null, null);
        }
        else if (order.Id == O_Examine_Under.Id)
        {
            StoryOutput(Examine_I00_Suitcase_Under);
            handled = true;
        }
        else if (order.Id == O_Pull.Id || order.Id == O_Pull_With.Id)
        {
            StoryOutput(Pull_I00_Suitcase);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I00_Tennis_Rackets(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Cover_With.Id || order.Id == O_Wrap_Around2.Id || order.Id == O_Attach_To.Id) && order.ObjectId2 == I00_Clean_Cling_Film.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Wrap_Around, I00_Clean_Cling_Film, I00_Tennis_Rackets, null);
            Handle_I00_Clean_Cling_Film(order2);
            handled = true;
        }
        else if (order.Id == O_Wrap_In.Id && order.ObjectId2 == I00_Clean_Cling_Film.Id )
        {
            handled = DoOrder(O_Wrap_Around, I00_Clean_Cling_Film, I00_Tennis_Rackets, null);
        }
        else if (order.Id == O_Wrap.Id && I00_Clean_Cling_Film.Location.Id == Hero.Id )
        {
            handled = DoOrder(O_Wrap_Around, I00_Clean_Cling_Film, I00_Tennis_Rackets, null);
        }
        else if (order.Id == O_Wrap_In.Id && order.ObjectId2 == I00_Cling_Film.Id)
        {
            handled = DoOrder(O_Wrap_Around, I00_Cling_Film, I00_Tennis_Rackets, null);
        }
        else if (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Big_Zombie.Id)
        {
            if( I00_Zombie_Arm.Location.Id == I00_Zerotank.Id )
            {
                StoryOutput(Show_Zombie_Tennis);

            }
            else
            {
                StoryOutput(Show_Zombie_Tennis2);

            }
            handled = true;
        }
        else if (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Monkey.Id)
        {
            StoryOutput(Show_Monkey_Tennis);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I00_Tennis_Rackets);
            CG.TransferObject(I00_Tennis_Rackets, Hero);
            GG.SetScoreToken(SC_Racket_Taken);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Thick_Book(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id || order.Id == O_Read.Id || order.Id == O_Examine_In.Id )
        {
            ST_Read_Book.Val = 1;
            StoryOutput(Read_I00_Thick_Book);
            GG.SetScoreToken(SC_Book_Opened);

            if(I18_Gravecross_Crooked.Location.Id == I00_Zerotank.Id )
            {
                if( I18_Gravecross_Shabby.IsInvisibleAt == false )
                    StoryOutput(Read_I00_Thick_Book3);
                else
                    StoryOutput(Read_I00_Thick_Book2);

            }
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Tin_Bowl(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id && I00_Tin_Bowl.Location.Id == L23_Shed.Id)
        {
            ST_Tin_Bowl_Taken.Val = 1;

            if( ST_Brown_Know.Val > 0 )
                StoryOutput(Take_I00_Tin_Bowl);
            else
                StoryOutput(Take_I00_Tin_Bowl_Man);

            CG.TransferObject(I00_Tin_Bowl, Hero);
            GG.SetScoreToken(SC_Can_Taken);
            I00_Tin_Bowl.ResetDescriptionLoc();
            handled = true;
        }
        else if (order.Id == O_Take.Id && I00_Tin_Bowl.Location.Id == I12_Low_Leaf.Id)
        {
            StoryOutput(Take_I00_Tin_Bowl_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_UseW.Id || order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && order.Object2.Id == I12_Anaconda.Id)
        {
            if( I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Show_I00_Tin_Bowl_Snake);
                handled = DoOrder( O_Put_On, I00_Tin_Bowl, I12_Low_Leaf, null);
            }
            else
            {
                StoryOutput(Show_I00_Tin_Bowl_Snake_Fail);
                handled = true;

            }
        }
        else if ((order.Id == O_UseW.Id || order.Id == O_Give_To.Id || order.Id == O_Show_To.Id) && order.Object2.Id == I23_Dr_Brown.Id)
        {
            if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Show_Fish_Brown);
                handled = true;
            }
            else
            {
                StoryOutput(Show_Bowl_Brown);
                handled = true;

            }
            /*
            if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Show_I00_Tin_Bowl_Snake);
                handled = DoOrder(O_Put_On, I00_Tin_Bowl, I12_Low_Leaf, null);
            }
            else
            {
                StoryOutput(Show_I00_Tin_Bowl_Snake_Fail);
                handled = true;

            }
            */
        }
        else if ( ( order.Id == O_Put_On.Id && order.ObjectId2 == I12_Low_Leaf.Id && I12_Anaconda.Location.Id == L12_Jungle.Id) || ( order.Id == O_Drop.Id && Hero.Location.Id == L12_Jungle.Id && I12_Low_Leaf.Location.Id == L12_Jungle.Id ) )
        {
            if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Put_On_I00_Tin_Bowl_Leaf);
                CG.TransferObject(I12_Anaconda, I00_Zerotank);
                CG.TransferObject(I00_Tin_Bowl, LocRef.On, I12_Low_Leaf);
                GG.SetScoreToken(SC_Snake_scared_away);
                L24_Treehouse.GetLocation().Accessible = true;
                DoLocation(order);
                handled = true;
            }
            else
            {
                StoryOutput(Put_On_I00_Tin_Bowl_Leaf_Fail);
                handled = true;

            }
            /*
            if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Show_Fish_Brown);
                handled = true;
            }
            else
            {
                StoryOutput(Show_Bowl_Brown);
                handled = true;

            }
            */
        }
        /*
        else if ((order.Id == O_Show_To.Id || order.Id == O_Give_To.Id ) && order.ObjectId2 == I23_Dr_Brown.Id )
        {
            if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                StoryOutput(Show_Fish_Brown);
                handled = true;
            }
            else
            {
                StoryOutput(Show_Bowl_Brown);
                handled = true;

            }
        }
        */
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Dead_Fish.Id && I00_Dead_Fish.Location.Id != I00_Tin_Bowl.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_In, I00_Dead_Fish, I00_Tin_Bowl, null);
            Handle_I00_Dead_Fish(order2);
            handled = true; 
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Dead_Fish.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_In, I00_Dead_Fish, I00_Tin_Bowl, null);
            Handle_I00_Dead_Fish(order2);
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 != I00_Dead_Fish.Id )
        {
            StoryOutput(Fill_I00_Tin_Bowl_Fail, order.Object2 );
            handled = true;
        }
        else if (order.Id == O_Fill.Id )
        {
            StoryOutput(Fill_I00_Tin_Bowl_Fail2);
            handled = true;
        }
        else if ((order.Id == O_Put_Under.Id) && order.Object2.Id == I12_Anaconda.Id)
        {
            handled = DoOrder(O_Put_On, I00_Tin_Bowl, I12_Low_Leaf, null);
            handled = true;

        }
        else if (order.Id == O_Put_Under.Id && order.ObjectId2 != I00_Dead_Fish.Id)
        {
            StoryOutput(Put_Under_I00_Tin_Bowl_Fail, order.Object2);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id) && order.Object2.Id == I12_Anaconda.Id)
        {
            StoryOutput(Throw_I00_Dead_Fish_Boa_Fail);
            handled = true;

        }
        else if ((order.Id == O_Put_At.Id) && order.Object2.Id == I12_Tree.Id)
        {
            StoryOutput(Put_At_I00_Dead_Fish_Tree);
            handled = true;

        }
        else if ((order.Id == O_Knock.Id) || order.Id == O_Beat.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Beat_I00_Tin_Bowl);
            handled = true;

        }
        else if (( order.Id == O_Throw.Id || order.Id == O_Throw_At.Id ) && order.ObjectId2 == I00_Angry_Zombie.Id )
        {
            StoryOutput(Throw_I00_Tin_Bowl_Angry_Zombie);
            handled = true;

        }
        else if ((order.Id == O_Throw.Id || order.Id == O_Throw_At.Id) && ( order.ObjectId2 == I00_Big_Zombie.Id || order.ObjectId2 == I00_Small_Zombie.Id ) )
        {
            StoryOutput(Throw_I00_Tin_Bowl_Zombie);
            handled = true;

        }
        return handled;
    }
    public bool Handle_I00_Treasure_Map(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Read.Id)
        {
            StoryOutput(Examine_I00_Treasure_Map);
            handled = true;
        }
        else if ( ( order.Id == O_Give_To.Id || order.Id == O_Show_To.Id ) && ( order.Id == I00_Ghostpirates.Id || order.Id == I00_Dynamic_Ghostpirate.Id || order.ObjectId2 == I00_Beardy_Ghostpirate.Id || order.ObjectId2 == I00_Old_Ghostpirate.Id ) )
        {
            StoryOutput(Show_I00_Treasure_Map_Ghostpirates);
            handled = true;

        }
        else if ( ( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Flashlight.Id ) || (order.Id == O_Light.Id && I00_Flashlight.Location.Id == Hero.Id ) )
        {
            StoryOutput(Light_I00_Treasure_Map);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Wrapped_Fruit_Mush(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Take_With.Id )
        {
            StoryOutput(Take_I00_Fruit_Mush_Fail );
            handled = true;
        }
        else if (order.Id == O_Eat.Id || order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I00_Fruit_Mush_Fail);
            handled = true;
        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Examine_On.Id )
        {
            I00_Wrapped_Fruit_Mush.IsInvisibleOn = false;
        }
        else if (( order.Id == O_Put_In.Id || order.Id == O_Fill_In.Id) && ( order.ObjectId2 == I00_Sack.Id || order.ObjectId2 == I00_Sack_With_Foliage.Id || order.ObjectId2 == I00_Sack_With_Treasure.Id))  
        {
            StoryOutput(PutIn_I00_Fruit_Mush_Fail);
            handled = true;
        }
        else if ((order.Id == O_Clean_With.Id ) && (order.ObjectId2 == I09_Water_Leak.Id || order.ObjectId2 == I09_Leak.Id ))
        {
            StoryOutput(Clean_I00_Fruit_Mush_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Fruit_Mush(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Take_With.Id)
        {
            StoryOutput(Take_I00_Fruit_Mush_Fail);
            handled = true;
        }
        else if (order.Id == O_Eat.Id || order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I00_Fruit_Mush_Fail);
            handled = true;
        }
        return (handled);
    }
    public bool Handle_I00_Zerotank2(IFOrderSummary order)
    {
        bool handled = false;

        // Cheat
        if (order.Id == O_Use.Id)
        {
            GG.CurrentChapter = CG.CH_03.Id;
            CG.TransferObject(I00_Microspikes, Hero);
            I00_Microspikes.IsDressed = true;
            CG.TransferObject(I00_Hat, Hero);
            I00_Hat.ResetDescriptionLoc();
            I00_Hat.IsDressed = true;
            CG.TransferObject(I00_Jacket, Hero);
            I00_Jacket.ResetDescriptionLoc();
            I00_Jacket.IsDressed = true;
            CG.TransferObject(I00_Parotti, Hero);
            I00_Parotti.ResetDescriptionLoc();
            CG.TransferObject(I00_String, Hero);
            I00_String.ResetDescriptionLoc();
            CG.TransferObject(I00_Plastic_Bucket, Hero);
            CG.TransferObject(I00_Metal_Bucket_Slime, Hero);
            CG.TransferObject(I00_Sack, Hero);
            I00_Microspikes.IsDressed = true;
            CG.TransferObject(Hero, L28_Alien_HQ);
            ST_Code_Console_Know.Val = 1;
            ST_Code_Console.Val = 1;
            ST_String_Untied.Val = 1;
            I27_Door.IsClosed = false;
            I28_Door.IsClosed = false;
            I26_Stone_Door.IsClosed = false;
            ST_L07_Rope_Pulled.Val = 2;
            ST_New_Boxes_Grotto.Val = 1;
            ST_Big_Zombie.Val = 100;
            ST_Cave_Entered.Val = 1;
            ST_Ufo_Hint.Val = 2;
            ST_New_Boxes_Grotto.Val = 1;
  

            Action_RemoveWaterfall();

            // Freigeschaltet für Kapitel 4 
            // ST_Fuel_Empty.Val = 1;
           handled = true;
        }
        return handled;
    }
    public bool Handle_I00_Zerotank(IFOrderSummary order)
    {
        bool handled = false;

        // Cheat
        if (order.Id == O_Use.Id)
        {
            CG.TransferObject(I07_UFO, L07_Beach_Ship);
            CG.TransferObject(I07_Button, L07_Beach_Ship);
            CG.TransferObject(I00_Neopren_Suit, Hero);
            CG.TransferObject(I00_Thick_Book, Hero);
            CG.TransferObject(I00_Metal_Bucket_Slime, Hero);
            CG.TransferObject(I00_String, Hero);
            CG.TransferObject(I00_Arrow_Cord, I00_Zerotank2);
            CG.TransferObject(I00_Dynamic_Ghostpirate, L24_Treehouse);
            ST_Read_Book.Val = 1;
            ST_Big_Zombie.Val = 100;

            ST_Poetry_Puzzle.Val = 1;
            // Action_RemoveWaterfall();

            CG.TransferObject(P_Me, L05_Stone_Path_Cave );  
            // ST_Ufo_Hint.Val = 2;
            ST_Fuel_Empty.Val = 3;
            ST_Read_Book.Val = 1;
            ST_String_Untied.Val = 1;
            // ST_Code_Console_Know.Val = 1;
            /*
            Action_RemoveWaterfall();
            CG.TransferObject(I00_Dead_Fish, I00_Tin_Bowl);
            CG.TransferObject(I00_Bamboo_Stick, Hero);
            I00_Tin_Bowl.ResetDescriptionLoc();
            I00_Bamboo_Stick.ResetDescriptionLoc();

            CG.TransferObject(I00_String, Hero);
            CG.TransferObject(I00_Plastic_Bucket_Water, Hero);
            CG.TransferObject(I05_Green_Box, L05_Stone_Path_Cave);
            CG.TransferObject(I05_Red_Box, L05_Stone_Path_Cave);

            CG.TransferObject(I00_Mussel, Hero);
            CG.TransferObject(I00_Beige_Fabric_Strips, Hero);
            CG.TransferObject(I00_Gray_Fabric_Strips, Hero);
            CG.TransferObject(I00_Long_Rope, Hero);
            CG.TransferObject(I00_Makeshift_Paddle, Hero);

            CG.TransferObject(I07_UFO, L07_Beach_Ship);
            CG.TransferObject(I07_Button, L07_Beach_Ship);
            CG.TransferObject(I00_Sack_With_Treasure, Hero );

            ST_Parrot_Talk.Val = 1;
            CG.TransferObject(I00_Diary, Hero);

            CG.TransferObject(I00_Flashlight, Hero);
            CG.TransferObject(I00_Jacket, Hero);
            I00_Jacket.IsDressed = true;
            CG.TransferObject(I00_Hat, Hero);
            I00_Hat.IsDressed = true;



            CG.TransferObject(Hero, L08_Ship_Deck );
            ST_Big_Zombie.Val = 100;
            ST_Fuel_Empty.Val = 1;
            ST_Poetry_Puzzle.Val = 1;

            ST_Poetry_Sentence1.Val = 1;
            ST_Poetry_Sentence2.Val = 1;
            ST_Poetry_Sentence3.Val = 1;
            */
            ShowLocation();
            handled = true;
        }
        return (handled);
    }

    public bool IsArmThere()
    {
        if(I00_Zombie_Arm.Location.Id == I14_Bushes.Id )
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool Handle_I00_Zombie_Arm(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id && I00_Zombie_Arm.Location.Id != Hero.Id)
        {
            GG.IFInputList.AddWaitEvent("IsArmThere");
            StoryOutput(Arm_Taken);
            CG.TransferObject( I00_Zombie_Arm, Hero);
            GG.SetScoreToken(SC_Arm_Taken);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I00_Zombie_Horde(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StoryOutput(Talk_Zombie_Hord_Failed);
            handled = true;
        }
        else if ( order.Id == O_Listen.Id || order.Id == O_Listen_To.Id )
        {
            StoryOutput(Listen_I00_Zombie_Horde);
            handled = true;

        }
        else if ( order.Id == O_Beat.Id || order.Id == O_Kick.Id )
        {
            StoryOutput(Kick_I00_Zombie_Horde_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I01_Parachute(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Examine.Id || order.Id  == O_Pull.Id || order.Id == O_Move.Id || order.Id == O_Touch.Id )
        {
            StoryOutput(Examine_I01_Parachute);
            CG.TransferObject(order.Object1, LocRef.In, I00_Zerotank2);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_I01_Parachute);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I01_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I01_Sea);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }

        return (handled);

    }


    public bool Handle_I01_Dunes(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            DoNorth(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I01_Bay(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            DoWest(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I01_Sand(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id )
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sand_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Sand_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I01_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I01_Shipwreck(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Enter.Id)
        {
            StoryOutput(Climb_I01_Shipwreck_Fail);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I01_Shipwreck_Fail);
            handled = true;
        }
        else if ( order.Id == O_Go_To.Id )
        {
            DoEast(order);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I01_Jungle(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            CG.TransferObject(Hero, L02_Dunes);
            ShowLocation();
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I01_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I01_Water);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id )
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);
    
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I02_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            DoSouth(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I02_Jungle(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            DoNorth(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I02_Dunes(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id)
        {
            DoSouth(order);
            handled = true;
        }
        else if ( order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Dunes_Fail);
            handled = true;
        }
        if (order.Id == O_Dig.Id || order.Id == O_Search.Id || ( order.Id == O_Examine.Id && ST_Watch_Dunes.Val > 0 ) )
        {
            if( ST_Watch_Dunes.Val > 0 )
            {
                StoryOutput(Dig_Dunes_Watch);
                CG.TransferObject( I00_Smartwatch, Hero);
                GG.SetScoreToken(SC_Watch_Found);
                ST_Watch_Dunes.Val = 0;
                handled = true;
            }
            else
            {
                StoryOutput(Dig_I01_Sand);
                handled = true;

            }

        }


        return (handled);

    }
    public bool Handle_I02_Sand(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            if (ST_Watch_Dunes.Val > 0)
            {
                Handle_I02_Dunes(order);
                handled = true;
            }
            else
            {
                StoryOutput(Dig_I01_Sand);
                handled = true;

            }
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sand_Fail);
            handled = true;
        }
        else if ( order.Id == O_Take.Id )
        {
            StoryOutput(Take_Sand_Fail);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I02_Sea_Oats(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sea_Oats_Ok);
            handled = true;
        }
        else if (order.Id == O_Pluck.Id || order.Id == O_Pick.Id)
        {
            StoryOutput(Pluck_Sea_Oats_Ok);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Sea_Oats_Fail);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_I02_Sea_Oats);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I03_Sand(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sand_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Sand_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I03_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I01_Water);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I01_Sea);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I03_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I01_Sea);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I03_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id || order.Id == O_Follow.Id )
        {
            DoOrder(O_East, null, null, null);  
            handled = true;
        }
        else if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I03_Boat(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Enter.Id || order.Id == O_Climb_In.Id || order.Id == O_Climb.Id || order.Id == O_Jump.Id || order.Id == O_Jump_In.Id || order.Id == O_Go_To.Id)
        {
            StoryOutput(Climb_I03_Boat);
            CG.TransferObject(Hero, LocRef.In, L21_Boat_Shore);
            DoGoCheck(L03_Bay.Id, L21_Boat_Shore.Id);
            DoWinchLine(L03_Bay.Id, L21_Boat_Shore.Id);
            DoLocation(null);
            handled = true;
        }
        else if (order.Id == O_Push.Id || order.Id == O_Pull.Id || order.Id == O_Move.Id || (order.Id == O_Push_To.Id && (order.ObjectId2 == I03_Water.Id || order.ObjectId2 == I03_Sea.Id)))
        {
            StoryOutput(Move_I03_Boat_Fail);
            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {

            StoryOutput(Break_I03_Boat);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I03_Boat);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {

            StoryOutput(Search_I03_Boat);
            handled = true;
        }
        else if (order.Id == O_Paddle.Id)
        {
            if (I00_Makeshift_Paddle.Location.Id == Hero.Id)
            {
                StoryOutput(Paddle_Boat_Fail2);
            }
            else
            {
                StoryOutput(Paddle_Boat_Fail);

            }
            handled = true;
        }
        else if (order.Id == O_Unmoor.Id)
        {
            handled = DoOrder(O_Climb_In, I03_Boat, null, null);
        }
        return (handled);

    }
    public bool Handle_I03_Stonepath(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id || order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path);
            DoNorthwest(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I03_Seaweed(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Seaweed_Fail);
            handled = true;
        }
        else if ( order.Id == O_Take.Id || order.Id == O_Take_With.Id )
        {
            StoryOutput(Take_Seaweed_Fail);
            handled = true;

        }
        else if( ( order.Id == O_Examine.Id || order.Id == O_Examine_Under.Id || order.Id == O_Search.Id ) && I03_Seaweed.IsInvisibleBelow == true )
        {
            I03_Seaweed.IsInvisibleBelow = false;
            DoOrder(O_Examine, I03_Seaweed, null, null);
            handled = true;
        }
        else if( order.Id == O_Search.Id )
        {
            StoryOutput(Search_Seaweed);
            DoShowContent(order);
            handled = true;
        }
        else if (order.Id == O_Smoke.Id)
        {
            StoryOutput(Smoke_Seaweed_Fail);
            handled = true;
        }
        else if (order.Id == O_Rake.Id || order.Id == O_Rake_With.Id ) 
        {
            StoryOutput(Rake_Seaweed_Fail);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I04_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I04_Sea_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I05_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Water_Fail);
            handled = true;

        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }


    public bool Handle_I04_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I04_Sea_Fail);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I04_Stonepath(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id || order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path);
            DoSoutheast(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I04_Cave_Entrance(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Enter.Id || order.Id == O_Go_Through.Id)
        {
            DoNortheast(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I04_Hill(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            StoryOutput(Climb_I04_Hill_Fail);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I04_Waterfall(IFOrderSummary order)
    {
        bool handled = false;

      if (order.Id == O_Enter.Id || order.Id == O_Climb_In.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id || order.Id == O_Go_Behind.Id )
        {
            if (ST_Waterfall_Removed.Val > 0)
            {
                StoryOutput(Enter_I04_Waterfall_Ok);
                DoNortheast(order);
                handled = true;
            }
            else
            {
                StoryOutput(Enter_I04_Waterfall_Fail);
                handled = true;
            }
        }
        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Water_Ok);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I05_Book_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id && I05_Book_Box.IsClosed == true)
        {
            StoryOutput(Open_I05_Book_Box_Failed);
            ST_Book_Box_Open_Try.Val = 1;
            handled = true;
        }
        else if ((order.Id == O_Open_With.Id || order.Id == O_Break_With.Id || order.Id == O_Unlock_With.Id || order.Id == O_Pry_With.Id || order.Id == O_Lever_With.Id) && order.ObjectId2 == I00_Crowbar.Id && I05_Book_Box.IsClosed == true)
        {
            StoryOutput(Open_I05_Book_Box_Ok);
            I05_Book_Box.IsClosed = false;
            GG.SetScoreToken(SC_Open_Box);

            handled = true;
        }
        else if ((order.Id == O_Open_With.Id || order.Id == O_Break_With.Id || order.Id == O_Unlock_With.Id || order.Id == O_Pry_With.Id || order.Id == O_Lever_With.Id) && order.ObjectId2 == I00_Crowbar.Id )
        {
            StoryOutput(Open_I05_Book_Box_Fail);
            handled = true;
        }
        else if (order.Id == O_Break.Id && I05_Book_Box.IsClosed == false)
        {
            StoryOutput(Break_I05_Book_Box_Failed);
            handled = true;
        }
        else if ((order.Id == O_Open_With.Id || order.Id == O_Open.Id ||  order.Id == O_Break_With.Id || order.Id == O_Break.Id || order.Id == O_Unlock_With.Id || order.Id == O_Pry_With.Id || order.Id == O_Lever_With.Id) )
        {
            StoryOutput(Open_I05_Book_Box_Fail);
            handled = true;
        }
        else if (order.Id == O_Close.Id && I05_Book_Box.IsClosed == false)
        {
            StoryOutput(Close_I05_Book_Box_Failed);
            handled = true;
        }
        else if (order.Id == O_Examine_Behind.Id )
        {
            StoryOutput(Examine_Behind_I05_Book_Box);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I05_Green_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_I05_Green_Box_Fail);
            handled = true;
        }
        else if (order.Id == O_Examine_Behind.Id)
        {
            StoryOutput(Examine_Behind_I05_Book_Box);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I05_Flotsam(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Search.Id )
        {
            StoryOutput(Search_I05_Flotsam);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I05_Boxes(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Search.Id)
        {
            StoryOutput( Examine_I05_Boxes);
            handled = true;

        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_I05_Boxes_Fail);
            handled = true;

        }
        else if (order.Id == O_Close.Id)
        {
            StoryOutput(Close_I05_Boxes_Fail);
            handled = true;

        }
        else if (order.Id == O_Break.Id )
        {
            StoryOutput(Break_I05_Boxes_Fail);
            handled = true;

        }
        else if (order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_I05_Boxes_With_Fail );
            handled = true;

        }
        else if (order.Id == O_Examine_Behind.Id)
        {
            StoryOutput(Examine_Behind_I05_Book_Box);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I05_Red_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I05_Red_Box_Fail);
            handled = true;
        }
        else if (order.Id == O_Examine_Behind.Id)
        {
            StoryOutput(Examine_Behind_I05_Book_Box);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I05_Stonepath(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoSouthwest(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I06_Oak_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id && ST_Door_Password.Val < 2)
        {
            StoryOutput(Open_I06_Oak_Door_Fail);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I06_Oak_Door);

            if (I00_Dynamic_Ghostpirate.Location.Id == L06_Cave.Id)
            {
                StoryOutput(Knock_I06_Oak_Door_Pirate_Fail);
                handled = true;
            }
            else if( ST_Door_Password.Val >= 2 )
            {
                StoryOutput(Knock_I06_Oak_Door_Pirate_Fail2);
                handled = true;

            }
            else
            {
                StoryOutput(Knock_I06_Oak_Door_Pirate_Ok);
                CG.TransferObject(I00_Dynamic_Ghostpirate, L06_Cave);
                I00_Dynamic_Ghostpirate.IsBackground = false;
                I00_Dynamic_Ghostpirate.AddDescriptionLoc(() => LocDesc_I06_Dynamic_Ghostpirate);
                handled = true;
            }
        }
        else if ( order.Id == O_Kick.Id)
        {
            StoryOutput(Kick_I06_Oak_Door_Fail);
            handled = true;

        }
        else if (order.Id == O_Talk.Id)
        {
            StoryOutput(Talk_I06_Oak_Door_Fail);
            handled = true;

        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I00_Oak_Door_Fail);
            handled = true;

        }
        else if (order.Id == O_Go_Through.Id )
        {
            handled = DoOrder(O_East, null, null, null);

        }
        return (handled);

    }
    public bool Handle_I06_Big_Windhole(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Fill_With.Id || order.Id == O_Plug_With.Id ) && order.ObjectId2 == I00_Rag.Id ) 
        {
            StoryOutput(Fill_Hole_Ok);
            CG.TransferObject(I00_Rag, I06_Small_Windhole);
            CG.TransferObject(I06_Small_Windhole, L06_Cave);
            CG.TransferObject(I06_Big_Windhole, I00_Zerotank2);
            GG.SetScoreToken(SC_Hole_Reduced);
            I00_Rag.IsMoveable = false;

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I06_Stalactites(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Listen_To.Id && I06_Big_Windhole.Location.Id == L06_Cave.Id )
        {
            ST_Listen_Big_Windhole.Val = 1;
            StoryOutput(Listen_Big_Windhole );

            handled = true;
        }
        else if (order.Id == O_Listen_To.Id && I06_Small_Windhole.Location.Id == L06_Cave.Id)
        {
            StoryOutput(Listen_Small_Windhole);
            ST_Poetry_Sentence3.Val = 1;
            GG.SetScoreToken(SC_Found_Sentence3);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I06_Stalagmites(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Listen_To.Id && I06_Big_Windhole.Location.Id == L06_Cave.Id)
        {
            ST_Listen_Big_Windhole.Val = 1;
            StoryOutput(Listen_Big_Windhole);

            handled = true;
        }
        else if (order.Id == O_Listen_To.Id && I06_Small_Windhole.Location.Id == L06_Cave.Id)
        {
            StoryOutput(Listen_Small_Windhole);
            ST_Poetry_Sentence3.Val = 1;
            GG.SetScoreToken(SC_Found_Sentence3);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I07_Sand(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Dig_I01_Sand);
            DoLocation(null);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sand_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Sand_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I07_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I01_Water);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I01_Sea);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I07_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id || order.Id == O_Follow.Id)
        {
            DoOrder(O_West, null, null, null);
            handled = true;
        }
        else if (order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I07_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I01_Sea);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Water);
            handled = true;
        }

        return (handled);

    }

    public bool Handle_I07_Railing(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id )
        {
            StoryOutput(Climb_I00_Railing_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool HandleObj_I07_Railing(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Throw_At.Id && ( order.ObjectId1 == I00_Line.Id || order.ObjectId1 == I00_Long_Rope.Id || order.ObjectId1 == I36_Winch_Line_End.Id || order.ObjectId1 == I00_String.Id ) )
        {
            StoryOutput(Throw_Something_I07_Railing_Fail, order.Object1);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_I07_Path);
            CG.TransferObject(Hero, L36_Small_Hill);
            ShowLocation();
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_Shipwreck(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Enter.Id || order.Id == O_Climb_On.Id)
        {
            if( ST_L07_Rope_Pulled.Val > 0 )
            {
                DoOrder(O_Climb, I00_Rope_End, null, null);

            }
            else 
            {
                StoryOutput(Climb_I07_Shipwreck_Fail);
            }
            handled = true;
        }
        else if (order.Id == O_Jump.Id || order.Id == O_Jump_On.Id )
        {
            StoryOutput(Jump_I07_Shipwreck_Fail);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I07_Shipwreck_Ok);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_UFO(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Open.Id && I07_UFO.IsClosed == false )
        {
            StoryOutput(Open_Lock_Gate_Fail);
            handled = true;

        }
        else if (order.Id == O_Close.Id && I07_UFO.IsClosed == true)
        {
            StoryOutput(Close_Lock_Gate_Fail);
            handled = true;

        }
        else if (order.Id == O_Open.Id || order.Id == O_Close.Id)
        {
            StoryOutput(Open_Close_Lock_Gate_Fail);
            handled = true;
        }
        else if ( order.Id == O_Enter.Id || order.Id == O_Climb_In.Id )
        if (I07_UFO.IsClosed == true)
        {
            StoryOutput(Go_Through_Lock_Gate_Fail2);
            handled = true;

        }
        else if (Hero.IsSeated == false)
        {
            handled = DoOrder(O_Sit, I07_Seat, null, null);
        }
        else
        {
            StoryOutput(Go_Through_Lock_Gate_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I07_Lock_Gate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id && I07_UFO.IsClosed == false)
        {
            StoryOutput(Open_Lock_Gate_Fail);
            handled = true;

        }
        else if (order.Id == O_Close.Id && I07_UFO.IsClosed == true)
        {
            StoryOutput(Close_Lock_Gate_Fail);
            handled = true;

        }
        else if (order.Id == O_Close.Id && Hero.IsSeated)
        {
            StoryOutput(Open_Close_Lock_Gate_Fail2);
            handled = true;
        }
        else if (order.Id == O_Open.Id || order.Id == O_Close.Id)
        {
            StoryOutput(Open_Close_Lock_Gate_Fail);
            handled = true;
        }
        else if ( order.Id == O_Go_Through.Id )
        {
            if( I07_UFO.IsClosed == true )
            {
                StoryOutput(Go_Through_Lock_Gate_Fail2);
                handled = true;

            }
            else if( Hero.IsSeated == false )
            {
                handled = DoOrder(O_Sit, I07_Seat, null, null);
            }
            else
            {
                StoryOutput(Go_Through_Lock_Gate_Fail);
                handled = true;

            }
        }
        return (handled);

    }
    public bool Handle_I07_Bow(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id)
        {
            StoryOutput(Push_I07_Bow_Fail);
            handled = true;
        }
        else if (order.Id == O_Knock.Id)
        {
            StoryOutput(Knock_I07_Bow);
            handled = true;
        }
        else if (order.Id == O_Clean.Id)
        {
            StoryOutput(Clean_I07_Bow);
            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_I07_Bow_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id && order.Important == true )
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_Button(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id || order.Id == O_Press.Id)
        {
            if (I07_UFO.IsClosed == true)
            {
                I07_UFO.IsClosed = false;
                I07_Lock_Gate.IsClosed = false;
                StoryOutput(Open_Lock_Gate_Ok);
                GG.SetScoreToken(SC_UFO_Opened);
                handled = true;
            }
            else
            {
                I07_UFO.IsClosed = true;
                I07_Lock_Gate.IsClosed = true;
                StoryOutput(Close_Lock_Gate_Ok);
                handled = true;

            }
        }
        return (handled);

    }
    public bool Handle_I07_Seat(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id || order.Id == O_Press.Id)
        {
            StoryOutput(Push_Seat);
            if (I00_Flashlight.Location.Id == I07_Seat.Id)
            {
                StoryOutput(Push_Seat_Flashlight);
                CG.TransferObject(I00_Flashlight, I07_UFO);
            }
            handled = true;
        }
        else if ( order.Id == O_Sit.Id || order.Id == O_Sit_On.Id || order.Id == O_Take.Id )
        {
            if( Hero.IsSeated == true )
            {
                StoryOutput(Sit_Seat_Already);
                handled = true;

            }
            else
            {
                StoryOutput(Sit_Seat_Ok);
                Hero.IsSeated = true;
                if( I00_Flashlight.Location.Id == I07_Seat.Id)
                {
                    StoryOutput(Sit_Seat_Flashlight);
                }
                handled = true;
            }
        }
        else if( order.Id == O_Examine.Id || order.Id == O_Examine_Under.Id )
        {
            I07_Seat.IsInvisibleBelow = false;
        }
        return (handled);

    }
     public bool Handle_I07_Display(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Read.Id)
        {
            if (ST_Tank_Filled.Val > 0 )
            {
                StoryOutput(Read_I07_Display2);

            }
            else
            {
                StoryOutput(Read_I07_Display);
            }
            if (ST_Fuel_Empty.Val == 0)
                ST_Fuel_Empty.Val = 1;
            handled = true;
        }
        else if ( order.Id == O_Activate.Id )
        {
            StoryOutput(Activate_I07_Display);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I07_Tank(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Canister.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_In, I00_Canister, I07_Tank, null);
            handled = Handle_I00_Canister(order2);

        }
        else if (order.Id == O_Fill_With.Id && ( order.ObjectId2 == I07_Water.Id || order.ObjectId2 == I07_Sea.Id || order.ObjectId2 == I00_Plastic_Bucket_Water.Id ) ) 
        {
            StoryOutput(Fill_I07_Tank_Water);
            handled = true;

        }
        else if ( order.Id == O_Drink.Id || order.Id == O_Drink_From.Id )
        {
            if( ST_Tank_Filled.Val == 0 )
            {
                StoryOutput(Drink_I07_Tank_Fail);
                handled = true;

            }
            else
            {
                StoryOutput(Drink_I07_Tank_Fail2);
                handled = true;

            }
        }
        return (handled);

    }
    public bool Handle_I07_Switch(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Turn.Id || order.Id == O_Switch_On.Id )
        {
            if( ST_Tank_Filled.Val== 0 )
            {
                StoryOutput(Start_UFO_Fail_Fuel);
            }
            else if ( Hero.IsSeated == false)
            {
                StoryOutput(Start_UFO_Fail_Seat);
            }
            else
            {
                StoryOutput(Start_UFO_Ok);
                StoryOutput(Game_Over);
                Hero.IsSeated = false;
                CG.TransferObject(Hero, L37_Game_Over);
                ShowLocation();
                GG.SetScoreToken(SC_Chapter_4_Finished);
            }

            handled = true;
        }
        else if ( order.Id == O_Press.Id || order.Id == O_Push.Id )
        {
            StoryOutput(Press_Switch_Fail);
            handled = true; 
        }
        return (handled);

    }
    public bool Handle_I08_Rope (IFOrderSummary order)
    {
        bool handled = false;

        if ( order.Id == O_Climb_Down.Id || order.Id == O_Climb.Id )
        {
            StoryOutput(Climb_I08_Rope);
            CG.TransferObject(Hero, LocRef.In, L07_Beach_Ship);
            ShowLocation();
            handled = true;
        }
        else if ((order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id) && (order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I08_Rope.Id || order.ObjectId2 == I00_Rope_End.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id))
        {
            StoryOutput(Tie_Rope_String_Fail);
            handled = true;

        }
        else if (order.Id == O_Take.Id || order.Id == O_Pull.Id )
        {
            StoryOutput(Take_I08_Rope_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I08_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I08_Mast(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id )
        {
            StoryOutput(Climb_Up_Mast_Fail);
            handled = true;
        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Examine_At.Id )
        {
            ST_Pennant_Know.Val = 1;
            I08_Mast.IsInvisibleAt = false;
        }
        else if ( order.Id == O_Break_With.Id || order.Id == O_Break.Id )
        {
            StoryOutput(Break_Mast_Fail);
            handled = true;

        }


        return (handled);

    }
    public bool Handle_I08_Sail(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Cut_With.Id && order.ObjectId2 == I00_Mussel.Id)
        {
            StoryOutput(Cut_Sail_Ok);
            CG.TransferObject(I08_Sail, I00_Zerotank2);
            CG.TransferObject(I00_Gray_Fabric_Strips, Hero);
            L08_Ship_Deck.AddDescLong(() => L08_Ship_Deck_Long2);
            GG.SetScoreToken(SC_Sail_Strips);

            handled = true;
        }
        else if (order.Id == O_Cut.Id)
        {
            if (I00_Beige_Fabric_Strips.Location.Id != I00_Zerotank.Id && I00_Mussel.Location.Id == Hero.Id)
            {
                StoryOutput(Cut_With_Mussel);
                handled = DoOrder(O_Cut_With, I08_Sail, I00_Mussel, null);
            }
            else
            {
                StoryOutput(Cut_With_Mussel_Unclear);
                handled = true;
            }
        }

        return (handled);

    }
    public bool Handle_I08_Stuff(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Search.Id )
        {
            StoryOutput(Search_I08_Stuff );
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I08_Steering_Wheel(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Turn.Id || order.Id == O_Pull.Id || order.Id == O_Push.Id)
        {
            if (ST_Stripes_Ship_Wheel.Val > 0 && ST_Stripes_Ship_Mast.Val > 0 && SC_Strips_Rope.Active == false )
            {
                StoryOutput(Turn_Wheel_Rope);
                CG.TransferObject(I00_Long_Fabric_Strips, I00_Zerotank2);
                CG.TransferObject(I00_Long_Rope, Hero);
                GG.SetScoreToken(SC_Strips_Rope);

                ST_Stripes_Ship_Wheel.Val = 0;
                ST_Stripes_Ship_Mast.Val = 0;

                handled = true;
            }
            else if (ST_Stripes_Ship_Wheel.Val > 0 && ST_Stripes_Ship_Mast.Val == 0 )
            {
                StoryOutput(Turn_Wheel_Without_Mast);
                handled = true;
            }
            else
            {
                StoryOutput(Turn_Wheel_Ok);
                handled = true;
            }
        }

        return (handled);

    }
    public bool Handle_I08_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_East, null, null, null);

        }

        return (handled);

    }
    public bool Handle_I08_Shipwreck(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Leave.Id)
        {
            handled = DoOrder(O_West, null, null, null);

        }

        return (handled);

    }
    public bool Handle_I08_Locker(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id ) 
        {
            StoryOutput(Break_Locker_Fail);
            handled = true;
        }
        else if ( order.Id == O_Search.Id )
        {
            handled = DoOrder(O_Examine_In, I08_Locker, null, null);
        }

        return (handled);

    }
    public bool Handle_I09_Water_Tub(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id )
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Water_Fail);
            handled = true;

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }
        return (handled);

    }
    public bool Handle_I09_Water_Leak(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id )
        {
            StoryOutput(Drink_Water_Fail);
            handled = true;

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }
        else if ( ( order.Id == O_Fill_In.Id || order.Id == O_Pour_In.Id ) && order.ObjectId2 == I09_Tub.Id)
        {
            StoryOutput(Fill_Water_Tub_Fail);

            handled = true;
        }
        return (handled);

    }

    public bool Handle_I09_Bilge(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Bilge_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Water_Fail);
            handled = true;

        }
        else if (( order.Id == O_Pour_At.Id || order.Id == O_Fill_In.Id) && ( order.ObjectId2 == I09_Tub.Id ) ) 
        {
            StoryOutput(Pour_Bilge_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I09_Ladder(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id || order.Id == O_Climb_Out.Id)
        {
            StoryOutput(Climb_I09_Ladder);

            CG.TransferObject(Hero, L08_Ship_Deck);
            ShowLocation();
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I09_Tub(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Plastic_Bucket_Water.Id )
        {
            handled = DoOrder(O_Fill_In, I00_Plastic_Bucket_Water, I09_Tub, null);
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            StoryOutput(Fill_I00_Tub_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I09_Water_Leak.Id)
        {
            StoryOutput(Fill_I00_Tub_Water_Leak_Fail);
            handled = true;
        }
        else if (order.Id == O_Fill_With.Id && order.ObjectId2 == I09_Water_Tub.Id)
        {
            StoryOutput(Fill_I00_Tub_Water_Tub_Fail);
            handled = true;
        }
        else if ( order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I09_Tub);
            handled = true;

        }
        else if (order.Id == O_Turn.Id || order.Id == O_Push.Id || order.Id == O_Pull.Id || order.Id == O_Move.Id || order.Id == O_Pull_To.Id )
        {
            StoryOutput(Turn_I09_Tub_Fail);
            handled = true;

        }
        else if (order.Id == O_Enter.Id )
        {
            StoryOutput(Enter_I09_Tub_Fail);
            handled = true;

        }
        else if (order.Id == O_Empty.Id)
        {
            StoryOutput(Empty_I09_Tub_Fail);
            handled = true;

        }
        else if (order.Id == O_Lift.Id)
        {
            StoryOutput(Lift_I09_Tub_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I09_Barrel(IFOrderSummary order)
    {
        bool handled = false;
         if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_I09_Barrel);
            handled = true;

        }
        else if (order.Id == O_Kick.Id)
        {
            StoryOutput(Kick_I09_Barrel);
            handled = true;

        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Examine_In.Id )
        {
            I09_Barrel.IsInvisibleIn = false;
        }
        else if ( ( order.Id == O_Tip_In.Id || order.Id == O_Pour_In.Id || order.Id == O_Fill_In.Id ) && order.ObjectId2 == I09_Tub.Id )
        {
            StoryOutput(Fill_I09_Barrel_Tub);
            handled = true;

        }


        return (handled);

    }
    public bool Handle_I09_Rum_Bottles(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Rum_Bottles_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Rum_Bottles_Fail);
            handled = true;
        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_Rum_Bottles_Fail);
            handled = true;
        }
        else if ( order.Id == O_Put_In.Id && order.ObjectId2 == I00_Thick_Book.Id )
        {
            StoryOutput(Hide_Rum_Bottles_Fail);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I09_Leak(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Plug_With.Id || order.Id == O_Put_In.Id || order.Id == O_Plug_With.Id || order.Id == O_UseW.Id )
        {
            StoryOutput(Plug_Leak_Fail );
            handled = true;
        }
        return handled;
    }

    public bool HandleObj_I09_Leak(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Fill_In.Id || order.Id == O_UseW.Id || order.Id == O_Put_In.Id || order.Id == O_Plug_With.Id || order.Id == O_Plug_In.Id) 
        {
            StoryOutput(Plug_Leak_Fail);
            handled = true;
        }
        return handled;
    }
    public bool Handle_I09_Left_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Search.Id)
        {
            if( I09_Left_Box.IsClosed == true )
            {
                handled = DoOrder(O_Open, I09_Left_Box, null, null);

                if( handled == true )
                {
                    StoryOutput(Search_I09_Left_Box);
                    handled = true;

                }
            }
        }

        return (handled);

    }
    public bool Handle_I09_Right_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Search.Id)
        {
            if (I09_Right_Box.IsClosed == true)
            {
                handled = DoOrder(O_Open, I09_Right_Box, null, null);

                if (handled == true)
                {
                    StoryOutput(Search_I09_Left_Box);
                    handled = true;

                }
            }
        }

        return (handled);

    }
    public bool Handle_I10_Wall_Panels(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id && I10_Hole.Location.Id != L10_Captains_Cabin.Id)
        {
            StoryOutput(I10_Wall_Panels.Description());
            StoryOutput(Find_Wall_Panel);
            CG.TransferObject(I10_Wall_Panel, L10_Captains_Cabin);

            I10_Wall_Panels.SynIFWordsG = new();
            I10_Wall_Panels.AddSynNamesG(N_G_Wand, N_G_Paneele, N_G_Holz);

            I10_Wall_Panels.SynIFWordsE = new();
            I10_Wall_Panels.AddSynNamesE(N_E_Paneling, N_E_Panelling, N_E_Wood);

            I10_Wall_Panels.SynIFWordsS = new();
            I10_Wall_Panels.AddSynNamesS(N_S_Panelado, N_S_Revestimiento);

            handled = true;
        }
        else if ( order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_Wall_Panels);
            handled = true;

        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_Wall_Panels_Fail);
            handled = true;

        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_Panels_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Touch.Id || order.Id == O_Move.Id || order.Id == O_Press.Id || order.Id == O_Push.Id) && I10_Hole.Location.Id != L10_Captains_Cabin.Id )
        {
            StoryOutput(Touch_Panels);
            handled = true;
        }
        else if ((order.Id == O_Touch.Id || order.Id == O_Press.Id || order.Id == O_Push.Id) && I10_Hole.Location.Id == L10_Captains_Cabin.Id)
        {
            StoryOutput(Touch_Panels2);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I10_Plaque(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Read.Id)
        {
            StoryOutput(I10_Plaque.Description());
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I10_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Enter.Id )
        {
            StoryOutput(Enter_I10_Hole_Failed);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I10_Wall_Panel(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Press.Id || order.Id == O_Push.Id || order.Id == O_Move.Id || order.Id == O_Push_Up.Id || order.Id == O_Lift.Id )
        {
            StoryOutput(Find_Hole);
            CG.TransferObject(I10_Wall_Panel, I00_Zerotank2);
            CG.TransferObject(I10_Hole, L10_Captains_Cabin);
            GG.SetScoreToken(SC_Panel_Moved);
            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_Wall_Panel);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I10_Bench(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Cut_With.Id && order.ObjectId2 == I00_Mussel.Id)
        {
            StoryOutput(Cut_Bench);
            CG.TransferObject(I10_Bench, I00_Zerotank2);
            CG.TransferObject(I10_Cut_Up_Bench, L10_Captains_Cabin);
            CG.TransferObject(I00_Treasure_Map, Hero);
            L10_Captains_Cabin.AddDescLong(() => L10_Captains_Cabin_Long2);
            GG.SetScoreToken(SC_Treasure_Map_Taken);
            handled = true;
        }
        else if (order.Id == O_Cut.Id)
        {
            if ( ( I00_Beige_Fabric_Strips.Location.Id != I00_Zerotank.Id || I00_Gray_Fabric_Strips.Location.Id != I00_Zerotank.Id  ) && I00_Mussel.Location.Id == Hero.Id)
            {
                StoryOutput(Cut_With_Mussel);
                handled = DoOrder(O_Cut_With, I10_Bench, I00_Mussel, null);
            }
            else
            {
                StoryOutput(Cut_Bench_With_Mussel_Unclear);
                ST_Try_Bench_Cut.Val = 1;
                handled = true;
            }
        }
        else if (order.Id == O_Touch.Id)
        {
            StoryOutput(Touch_I10_Bench);
            handled = true;
        }
        else if (order.Id == O_Knock_On.Id || order.Id == O_Knock.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I10_Bench);
            handled = true;
        }
        else if (order.Id == O_Push.Id)
        {
            StoryOutput(Push_I10_Bench_Fail);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_I10_Bench_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I10_Window(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_Windows_Fail);
            handled = true;
        }
        else if ( order.Id == O_Clean.Id || order.Id == O_Clean_With.Id )
        {
            StoryOutput(Clean_Windows_Fail);
            handled = true;

        }
        else if (order.Id == O_Climb_Out.Id || order.Id == O_Climb_Through.Id)
        {
            if( I10_Window.IsClosed == true )
            {
                StoryOutput(Climb_Out_Windows_Fail);

            }
            else
            {
                StoryOutput(Climb_Out_Windows_Fail2);

            }
            handled = true;

        }
        else if (order.Id == O_Open.Id )
        {
            if (order.Object1.IsClosed == true)
            {
                DoOpen(order);
                StoryOutput(See_Ledge);
                I10_Window.AddDescription(() => Examine_I10_Window2);
                CG.TransferObject(I10_Ledge, L10_Captains_Cabin);
                handled = true;

            }
        }
        else if (order.Id == O_Close.Id)
        {
            I10_Window.AddDescription(() => Examine_I10_Window);
            CG.TransferObject(I10_Ledge, I00_Zerotank3);
        }
        else if ( ( order.Id == O_Examine.Id || order.Id == O_Examine_Through.Id ) && I10_Window.IsClosed == true )
        {
            StoryOutput(I10_Window.Description());
            StoryOutput(Examine_I10_Window_Ledge);

            handled = true;

        }
        else if (order.Id == O_Examine_Through.Id )
        {
            StoryOutput(I10_Window.Description());
            StoryOutput(Examine_Open_I10_Window_Ledge);

            handled = true;

        }
        else if ((order.Id == O_Examine_Under.Id ) && I10_Window.IsClosed == true)
        {
            StoryOutput(I10_Window.Description());
            StoryOutput(Examine_Under_I10_Window);

            handled = true;

        }
        else if ((order.Id == O_Examine_Under.Id) && I10_Window.IsClosed == false)
        {
            StoryOutput(I10_Window.Description());
            DoOrder(O_Examine, I10_Ledge, null, null);

            handled = true;

        }

        return (handled);

    }
    public bool Handle_I10_Ledge(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Climb.Id || order.Id == O_Climb_On.Id || order.Id == O_Climb_Out.Id )
        {
            StoryOutput(Climb_Ledge_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I10_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_West, null, null, null);

        }

        return (handled);

    }
    public bool Handle_I11_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path_Ok);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I11_Bushwork(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Bush);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I11_Trees(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id )
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }
    public bool Handle_I12_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path_Ok);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I12_Tree(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            if (I12_Anaconda.Location.Id == L12_Jungle.Id)
            {
                StoryOutput(Climb_Up_Treehouse_Fail);
                ST_Try_Climb_Treehouse.Val = 1;
            }
            else
            {
                CG.TransferObject(Hero, LocRef.In, L24_Treehouse);
                StoryOutput(Climb_Up_Treehouse);
                GG.SetScoreToken( SC_Treehouse_Entered);
                DoLocation(null);
            }
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I12_Trees(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id) 
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ( ( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id ) || ( order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id ) ) 
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }
   public bool Handle_I12_Low_Leaf(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Pluck.Id || order.Id == O_Pick.Id )
        {
            StoryOutput(Take_Low_Leaf_Fail);
            handled = true;
        }
        else if ( order.Id == O_Light_With.Id && order.Id == I00_Lighter.Id )
        {
            StoryOutput(Light_Low_Leaf_Fail);
            handled = true;

        }
        else if (order.Id == O_Touch.Id )
        {
            StoryOutput(Touch_Low_Leaf_Ok);
            handled = true;

        }
        else if (order.Id == O_Examine_Under.Id)
        {
            StoryOutput(Examine_Under_Low_Leaf);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I12_Tree_House(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Enter.Id )
        {
            if (I12_Anaconda.Location.Id == L12_Jungle.Id)
            {
                StoryOutput(Climb_Up_Treehouse_Fail);

            }
            else
            {
                CG.TransferObject(Hero, LocRef.In, L24_Treehouse);
                StoryOutput(Climb_Up_Treehouse);
                DoLocation(null);
            }
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I12_Anaconda(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Pull.Id )
        {
            StoryOutput(Take_Anaconda_Fail);
            handled = true;
        }
        else if (order.Id == O_Kiss.Id )
        {
            StoryOutput(Kiss_Anaconda_Fail);
            handled = true;

        }
        else if (order.Id == O_Smell.Id)
        {
            StoryOutput(Smell_Anaconda);
            handled = true;

        }
        else if (order.Id == O_Talk.Id)
        {
            StoryOutput(Talk_Anaconda_Fail);
            handled = true;

        }
        else if (order.Id == O_Beat_With.Id && order.Id == I00_Bamboo_Stick.Id )
        {
            StoryOutput(Beat_Anaconda_Fail);
            handled = true;

        }
        else if ( order.Id == O_Beat_With.Id || order.Id == O_Beat.Id ) 
        {
            StoryOutput(Beat_Anaconda_Fail2);
            handled = true;

        }
        else if (order.Id == O_Push.Id || order.Id == O_Push_With.Id || order.Id == O_Move.Id || order.Id == O_Pull.Id || order.Id == O_Pull_With.Id || order.Id == O_Move_With.Id)
        {
            StoryOutput(Push_Anaconda_Fail3);
            handled = true;

        }
        else if (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Tin_Bowl.Id )
        {
            DoOrder(O_Show_To, I00_Tin_Bowl, I12_Anaconda, null);
            handled = true;

        }
        else if (order.Id == O_Show_To.Id && order.ObjectId2 == I00_Dead_Fish.Id)
        {
            DoOrder(O_Show_To, I00_Dead_Fish, I12_Anaconda, null);
            handled = true;

        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Tin_Bowl.Id)
        {
            DoOrder(O_Give_To, I00_Tin_Bowl, I12_Anaconda, null);
            handled = true;

        }
        else if (order.Id == O_Give_To.Id && order.ObjectId2 == I00_Dead_Fish.Id)
        {
            DoOrder(O_Give_To, I00_Dead_Fish, I12_Anaconda, null);
            handled = true;

        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Boa_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I12_Leaves(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Pull_With.Id || order.Id == O_Push_Aside.Id || order.Id == O_Move_With.Id || order.Id == O_Hit_With.Id || order.Id == O_Push_With.Id || order.Id == O_Beat_With.Id || order.Id == O_UseW.Id) && order.ObjectId2 == I00_Bamboo_Stick.Id)
        {
            if (ST_Leaves_Removed.Val == 0)
            {
                CG.TransferObject(I12_Anaconda, LocRef.In, L12_Jungle);
                CG.TransferObject(I12_Tree, LocRef.In, L12_Jungle);
                CG.TransferObject(I12_Tree_House, LocRef.In, L12_Jungle);
                CG.TransferObject(I12_Low_Leaf, LocRef.In, L12_Jungle);
                L12_Jungle.AddLocation(() => L12_Jungle_Short, () => L12_Jungle_Long2);
                StoryOutput(Leaves_Removed);
                GG.SetScoreToken(SC_Treehouse_Found);
                L12_Jungle.LocationProp.LocDir[9] = L24_Treehouse.Id;
                I12_Trees.SynIFWordsE = new();
                I12_Trees.SynIFWordsG = new();
                I12_Trees.SynIFWordsS = new();
                I12_Leaves.AddDescription(() => Examine_I12_Leaves2);
                I00_Bamboo_Stick.IsPullTool = false;
                I00_Bamboo_Stick.IsPullToolP2 = false;
                I00_Bamboo_Stick.IsPullToolP1 = false;
                ST_Leaves_Removed.Val = 1;
                handled = true;
            }
            else
            {
                StoryOutput(Leaves_Removed_Failed2);
                handled = true;

            }
        }
        else if (order.Id == O_Pull.Id || order.Id == O_Move.Id || order.Id == O_Push.Id) 
        {
            StoryOutput(Leaves_Removed_Failed);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id )
        {
            StoryOutput(Light_I12_Leaves_Failed);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I12_Bushes(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Search.Id || order.Id == O_Examine.Id || order.Id == O_Examine_Under.Id ) && I00_Coconut.Location.Id == I12_Bushes.Id )
        {
            I00_Coconut.IsMentionable = true;
            StoryOutput( Examine_Under_I12_Bushes );
            GG.SetScoreToken(SC_Coconut_Found);
            handled = true;
        }
        else if ( order.Id == O_Take.Id )
        {
            StoryOutput( Take_I12_Bushes_Fail );
            GG.SetScoreToken(SC_Coconut_Found);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Bush);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I13_Trees(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }
    public bool Handle_I13_Plaque(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Read.Id )
        {
            StoryOutput( I13_Plaque.Description() );
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }
    public bool Handle_I13_Bushes(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Bush);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }


    public bool Handle_I13_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path_Ok);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_II4_Stone_Statue(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Pull.Id || order.Id == O_Open.Id )
        {
            StoryOutput( Open_I14_Stone_Statue_Fail );
            handled = true;
        }
        else if (order.Id == O_Push.Id || order.Id == O_Close.Id)
        {
            StoryOutput(Close_I14_Stone_Statue_Fail);
            handled = true;
        }
        else if ( order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I14_Stone_Statue);
            handled = true;

        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I14_Stone_Statue_Fail);
            handled = true;

        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I14_Stone_Statue);
            handled = true;

        }
        else if ( order.Id == O_Examine.Id )
        {
            StoryOutput(Examine_I14_Stone_Statue);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I14_Bushes(IFOrderSummary order)
    {
        bool handled = false;
        if( ( order.Id == O_Search.Id || order.Id == O_Examine.Id || order.Id == O_Examine_Under.Id) && I00_Zombie_Arm.Location.Id == I14_Bushes.Id && I14_Bushes.IsInvisibleBelow)
        {
            GG.IFInputList.AddWaitEvent("IsArmThere");

            I14_Bushes.IsInvisibleBelow = false;

            DoOrder(O_Examine_Under, I14_Bushes, null, null);
            handled = true;

        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_Bush);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
         return handled;
    }
    public bool Handle_I14_Trees(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Tree_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        return handled;
    }
    public bool Handle_I14_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_Path_Ok);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I14_Grass(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Smoke.Id )
        {
            StoryOutput(Smoke_I14_Grass_Fail);
            handled = true;
        }
        else if ( order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Pick.Id )
        {
            StoryOutput(Pick_I14_Grass_Fail);
            handled = true;

        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_I14_Grass);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        else if( order.Id == O_Dig.Id || order.Id == O_Dig_Up.Id || order.Id == O_Dig_With.Id )
        {
            StoryOutput(Dig_I14_Clearing);
            handled = true;
        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Search.Id )
        {
            StoryOutput(Examine_I14_Grass);
            if(ST_Grass_Slippery.Val > 0 )
            {
                StoryOutput(Examine_I14_Grass_Slime);

            }
            handled = true;

        }
        else if (order.Id == O_Rake.Id || order.Id == O_Rake_With.Id)
        {
            if (ST_Grass_Slippery.Val > 0)
            {
                StoryOutput(Rake_I14_Grass_Slime_Fail);
            }
            else
            {
                StoryOutput(Rake_I14_Grass_Fail);
            }
            handled = true;

        }
        return (handled);

    }
    public bool Handle_II4_Open_Stone_Statue(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Pull.Id || order.Id == O_Open.Id)
        {
            StoryOutput(Open_I14_Open_Stone_Statue_Fail);
            handled = true;
        }
        else if (order.Id == O_Push.Id || order.Id == O_Close.Id)
        {
            StoryOutput(Close_I14_Open_Stone_Statue_Fail);
            handled = true;
        }
        else if ( order.Id == O_Enter.Id )
        {
            handled = DoOrder(O_Down, null, null, null);

        }
        else if( order.Id == O_Take.Id )
        {
            StoryOutput(Take_I14_Stone_Statue_Fail);
            handled = true;

        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I14_Stone_Statue);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I14_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_East, null, null, null);
        }
        else if (order.Id == O_Kick.Id)
        {
            StoryOutput(Kick_I06_Oak_Door_Fail);
            handled = true;

        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I14_Door);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_II4_Shed( IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Enter.Id || order.Id == O_Go.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id )
        {
            handled = DoOrder(O_East, null, null, null);
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Shed_Fail);
            handled = true;

        }


        return (handled);

    }
    public bool Handle_II4_Palms(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Palms_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_II4_Palm_Left(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Palms_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_II4_Palm_Right(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if (order.Id == O_Shake.Id)
        {
            StoryOutput(Shake_Palms_No_Reaction);
            handled = true;

        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I15_Slope(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            if (I00_Microspikes.IsDressed == true)
            {
                CG.TransferObject(Hero, LocRef.In, L16_Hill);
                StoryOutput(Climb_Up_Slope);
                DoLocation(null);
                if( SC_Climb_Slope.Active == false )
                    StoryOutput(Climb_Up_Slope2);

                GG.SetScoreToken( SC_Climb_Slope);
                handled = true;
            }
            else
            {
                StoryOutput(Climb_Up_Slope_Fail);
                ST_Climb_Slope_Try.Val = 1;
                handled = true;

            }
        }

        return (handled);

    }
    public bool Handle_I15_Dry_Leaves(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I15_Dry_Leaves_Fail);
            ST_Try_Take_Leaves.Val = 1;
            handled = true;
        }
        else if ( ( order.Id == O_Rake.Id ) && I00_Rake.Location.Id == Hero.Id )
        {
            StoryOutput( With_Rake );
            DoOrder(O_Rake_With, I15_Dry_Leaves, I00_Rake, null);
            handled = true;
        }
        else if (order.Id == O_Rake.Id)
        {
            StoryOutput(Rake_I15_Dry_Leaves_Fail);
            handled = true;
        }
        else if (order.Id == O_Count.Id)
        {
            StoryOutput(Count_I15_Leaves);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {
            StoryOutput(Search_I15_Leaves);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_I15_Leaves);
            handled = true;
        }
        else if ( ( order.Id == O_Rake_With.Id || order.Id == O_Take_With.Id ) && order.ObjectId2 == I00_Rake.Id)
        {
            if (I15_Leaf_Pile.Location.Id != I00_Zerotank.Id)
            {
                StoryOutput(Rake_I15_Dry_Leaves_Fail2);

            }
            else
            {
                StoryOutput(Rake_I15_Dry_Leaves_Ok);
                CG.TransferObject(I15_Leaf_Pile, L15_Slope);
                GG.SetScoreToken(SC_Rake_Leaves);
                L15_Slope.AddDescLong(() => L15_Slope_Long2);
                CG.TransferObject(I15_Dry_Leaves, I00_Zerotank2);
            }

            handled = true;
        }
        else if (order.Id == O_Put_In.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Dry_Leaves, null);
            handled = Handle_I00_Sack(order2);
        }
        else if (order.Id == O_Fill_In.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Dry_Leaves, null);
            handled = Handle_I00_Sack(order2);
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Dry_Leaves, null);
            handled = Handle_I00_Sack(order2);
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Dry_Leaves);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I15_Leaf_Pile(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Fill_In.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Leaf_Pile, null);
            handled = Handle_I00_Sack( order2 );
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Leaf_Pile, null);
            handled = Handle_I00_Sack(order2);
        }
        else if (order.Id == O_Put_In.Id && order.ObjectId2 == I00_Sack.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Leaf_Pile, null);
            handled = Handle_I00_Sack(order2);
        }
        else if ( ( order.Id == O_Take.Id || ( order.Id == O_Take_With.Id && order.ObjectId2 == I00_Rake.Id ) ) && I00_Sack.Location.Id == Hero.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I15_Leaf_Pile, null);
            handled = Handle_I00_Sack(order2);
        }
        else if (order.Id == O_Rake.Id )
        {
            StoryOutput(Rake_Leaf_Pile_Fail2);
            handled = true;
        }
        else if (order.Id == O_Rake_With.Id)
        {
            StoryOutput(Rake_Leaf_Pile_Fail);
            handled = true;
        }
        else if (order.Id == O_Count.Id)
        {
            StoryOutput(Count_I15_Leaves);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I15_Leaves_Fail);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Dry_Leaves);
            handled = true;

        }

        return (handled);
    }
    public bool Handle_I15_Tree(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            StoryOutput(Climb_Trees_Fail);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Tree_No_Forest_Fire);
            handled = true;

        }
        else if( order.Id == O_Examine.Id || order.Id == O_Examine_Behind.Id )
        {
            I15_Tree.IsInvisibleAt = false;
        }
        return (handled);
    }
    public bool Handle_I15_Planting_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id)
        {
            StoryOutput(Dig_I15_Planting_Hole);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I15_Rubble(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id)
        {
            StoryOutput(Dig_I15_Rubble);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I15_Hill(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id ) 
        {
            handled = DoOrder(O_Up, null, null, null);
        }

        return (handled);
    }
    public bool Handle_I16_Rubble(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id)
        {
            StoryOutput(Dig_I15_Rubble);
            handled = true;
        }

        return (handled);
    }
    public bool Handle_I16_Slope(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Down.Id)
        {
            if (I00_Microspikes.IsDressed == true)
            {
                CG.TransferObject(Hero, LocRef.In, L15_Slope);
                StoryOutput(Climb_Down_Slope);
                DoLocation(null);
                handled = true;
            }
            else
            {
                StoryOutput(Climb_Down_Slope_Fail);
                handled = true;

            }
        }

        return (handled);

    }
    public bool Handle_I16_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I16_Lookout(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Climb_On.Id)
        {
            if (I16_Burning_Leaf_Litter.Location.Id == L16_Hill.Id)
            {
                ST_Climb_Lookout_Try.Val = 1;
                StoryOutput(Climb_Up_Lookout_Fail2);
                handled = true;

            }
            else if (I00_Angry_Zombie.Location.Id != L16_Hill.Id)
            {
                ST_Climb_Lookout_Try.Val = 1;
                CG.TransferObject(Hero, LocRef.In, L20_Lookout);
                StoryOutput(Climb_Up_Lookout);
                ShowLocation();
                GG.SetScoreToken(SC_Lookout_Entered);
                handled = true;
            }
            else
            {
                ST_Climb_Lookout_Try.Val = 1;
                StoryOutput(Climb_Up_Lookout_Fail);
                handled = true;

            }
        }
        else if ( order.Id == O_Examine.Id )
        {
            I16_Mast.IsInvisibleAt = false;
            handled = DoOrder(O_Examine, I16_Mast, null, null);
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_Mast);
            if( I00_Angry_Zombie.Location.Id != I00_Zerotank2.Id )
            {
                StoryOutput(Knock_Mast2);

            }
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            if (I00_Angry_Zombie.Location.Id != I00_Zerotank2.Id)
            {
                StoryOutput(Light_Mast);
            }
            else
            {
                StoryOutput(Light_Mast2);

            }
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I16_Leaf_Litter(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Leaf_Litter_Fail);
            handled = true;
        }
        else if ( order.Id == O_Climb_On.Id || order.Id == O_Climb_Up.Id )
        {
            StoryOutput(Climb_Leaf_Litter_Fail);
            handled = true;

        }
        else if( order.Id == O_Soak_With.Id && order.ObjectId2 == I00_Hip_Flask.Id )
        {
            handled = DoOrder(O_Pour_At, I00_Hip_Flask, order.Object1, null);
        }

        return (handled);
    }
    public bool Handle_I16_Rum_Soaked_Leaf_Litter(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Rum_Leaf_Litter);
            CG.TransferObject(I16_Rum_Soaked_Leaf_Litter, I00_Zerotank);
            CG.TransferObject(I16_Burning_Leaf_Litter, L16_Hill);
            CG.TransferObject(I00_Angry_Zombie, I00_Zerotank2);
            GG.SetScoreToken(SC_Leaves_Burning);
            handled = true;
        }
        else if (order.Id == O_Climb_On.Id || order.Id == O_Climb_Up.Id)
        {
            StoryOutput(Climb_Leaf_Litter_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I16_Burning_Leaf_Litter(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Burning_Leaf_Litter_Fail);
            handled = true;

        }
        else if (order.Id == O_Extinguish_With.Id && order.ObjectId2 == I00_Plastic_Bucket_Water.Id)
        {
            DoOrder(O_Pour_At, I00_Plastic_Bucket_Water, I16_Burning_Leaf_Litter, null);
            handled = true;

        }
        else if (order.Id == O_Extinguish.Id && I00_Plastic_Bucket_Water.Location.Id == Hero.Id )
        {
            DoOrder(O_Pour_At, I00_Plastic_Bucket_Water, I16_Burning_Leaf_Litter, null);
            handled = true;

        }
        else if (order.Id == O_Climb_On.Id || order.Id == O_Climb_Up.Id)
        {
            StoryOutput(Climb_Burning_Leaf_Litter_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I16_Wet_Leaf_Litter(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Wet_Leaf_Litter_Fail);
            handled = true;
        }
        else if (order.Id == O_Smell.Id )
        {
            StoryOutput(Smell_Wet_Leaf_Litter);
            handled = true;

        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Wet_Leaf_Litter);
            handled = true;

        }
        else if (order.Id == O_Climb_On.Id || order.Id == O_Climb_Up.Id)
        {
            StoryOutput(Climb_Leaf_Litter_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I16_Mast(IFOrderSummary order)
    {
        if (order.Id != O_Examine.Id || order.Id == O_Examine_At.Id )
        {
            I16_Mast.IsInvisibleAt = false;
            return Handle_I16_Lookout(order);
        }
        else if ( order.Id == O_Examine.Id )
        {
            I16_Mast.IsInvisibleAt = false;
            return false;

        }
        else
            return false;
    }
    public bool Handle_I16_River(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I16_River_Fail);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I16_River_Fail);
            handled = true;

        }
        return handled; 
    }
    public bool Handle_I17_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I17_River(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I17_River_Ok);
            handled = true;
        }
        else if ( order.Id == O_Swim.Id )
        {
            StoryOutput(Swim_I17_River_Fail );
            handled = true;

        }
        return handled;
    }
    public bool Handle_I17_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I17_River_Ok);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I17_River_Fail);
            handled = true;

        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }
        return handled;
    }
    public bool Handle_I16_Slime(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Take.Id || order.Id == O_Touch.Id || order.Id == O_Pull.Id || order.Id == O_Push.Id || order.Id == O_Move.Id )
        {
            StoryOutput(Take_Slime_Fail);
            handled = true;
        }
        else if ( order.Id == O_Eat.Id )
        {
            StoryOutput(Eat_Slime_Fail);
            handled = true;

        }
        else if (order.Id == O_Clean.Id)
        {
            StoryOutput(Clean_Slime_Fail);
            handled = true;

        }
        return (handled);
    }
    public bool Handle_I16_Mountains(IFOrderSummary order)
    {
        bool handled = false;

        return handled;
    }
    public bool Handle_I16_Hill(IFOrderSummary order)
    {
        bool handled = false;

        return handled;
    }
    public bool Handle_I16_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_To.Id || order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_I16_Path);
            DoWest(order);
            handled = true;
        }

        return handled;
    }
    public bool Handle_I17_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed2);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I17_Waterfall(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Waterfall_Failed);
            handled = true;
        }
        else if( order.Id == O_Swim.Id && ST_Waterfall_Removed.Val == 0)
        {
            StoryOutput(Swim_Waterfall_Failed);
            handled = true;

        }
        else if (order.Id == O_Swim.Id && ST_Waterfall_Removed.Val > 0)
        {
            StoryOutput(Swim_Waterfall_Failed2);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I17_Mountain(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I17_Sluice_Gate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Pull.Id || order.Id == O_Lift.Id || order.Id == O_Open.Id || order.Id == O_Unlock.Id)
        {
            if (ST_Waterfall_Removed.Val == 0)
            {
                ST_Sluice_Gate_Try.Val = 1;
                StoryOutput(Pull_I17_Sluice_Gate_Fail);
                handled = true;

            }
            else
            {
                StoryOutput(Pull_I17_Sluice_Gate_Fail2);
                handled = true;

            }
        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Lift_With.Id || order.Id == O_Open_With.Id || order.Id == O_Pry_With.Id || order.Id == O_Unlock_With.Id || order.Id == O_Lever_With.Id) && order.ObjectId2 == I00_Crowbar.Id)
        {
            if (ST_Waterfall_Removed.Val == 0)
            {
                StoryOutput(Pull_I17_Sluice_Gate_Ok);
                Action_RemoveWaterfall();
                handled = true;

            }
            else
            {
                StoryOutput(Pull_I17_Sluice_Gate_Fail3);
                handled = true;
            }
        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Lift_With.Id || order.Id == O_Open_With.Id) && order.ObjectId2 == I00_Bamboo_Stick.Id)
        {
            StoryOutput(Pull_I17_Sluice_Gate_Bamboo_Fail);
            handled = true;
        }
        else if ((order.Id == O_Pull_With.Id || order.Id == O_Lever_With.Id || order.Id == O_Lift_With.Id || order.Id == O_Open_With.Id) && order.ObjectId2 == I00_Crowbar.Id)
        {
            if (ST_Waterfall_Removed.Val == 0)
            {
                StoryOutput(Close_I17_Sluice_Gate_Fail1);
                handled = true;
            }
            else
            {
                StoryOutput(Close_I17_Sluice_Gate_Fail2);
                handled = true;

            }
        }
        else if ( order.Id == O_Break.Id || ( order.Id == O_Break_With.Id && order.ObjectId2 == I00_Crowbar.Id ) || order.Id == O_Kick.Id || order.Id == O_Beat.Id )
        {
            StoryOutput(Break_I17_Sluice_Gate_Fail);
            handled = true;
        }
        else if ( order.Id == O_Close.Id && ST_Waterfall_Removed.Val == 0)
        {
            StoryOutput(Close_I17_Sluice_Gate_Fail);
            handled = true;

        }
        else if (order.Id == O_Close.Id && ST_Waterfall_Removed.Val > 0)
        {
            StoryOutput(Close_I17_Sluice_Gate_Fail3);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I17_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Jump_In.Id || order.Id == O_Jump.Id || order.Id == O_Enter.Id || order.Id == O_Climb_In.Id || order.Id == O_Jump_Through.Id || order.Id == O_Go_To.Id || order.Id == O_Climb_Down.Id  )
        {
            StoryOutput( Jump_I17_Hole_Failed);
            handled = true;
        }
        else if (order.Id == O_Dig.Id || order.Id == O_Dig_Up.Id)
        {
            StoryOutput(Dig_I17_Hole_Failed);
            handled = true;

        }
        else if ( order.Id == O_Climb.Id || order.Id == O_Climb_Down.Id || order.Id == O_Climb_In.Id || order.Id == O_Climb_Through.Id )
        {
            StoryOutput(Climb_I17_Hole_Failed);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I18_Gravecross_Shabby(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Read.Id)
        {
            StoryOutput(Read_I18_Gravecross_Shabby);
            if( ST_Curtz_Know.Val > 0 )
            {
                StoryOutput(Read_I18_Gravecross_Shabby_Add_Know);

            }
            else if (ST_Curtz_Know_Parrot.Val > 0)
            {
                StoryOutput(Read_I18_Gravecross_Shabby_Add_Know_Parrot);
                ST_Curtz_Know_Cross.Val = 1;
            }
            else
            {
                StoryOutput(Read_I18_Gravecross_Shabby_Add_Not_Know);

            }
            handled = true;
        }
        else if (order.Id == O_Pull.Id || order.Id == O_Pull_Out.Id || order.Id == O_Take.Id)
        {
            StoryOutput(Pull_I18_Gravecross_Shabby);
            handled = true;
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Gravecross_Fail);
            handled = true;

        }
        else if ( order.Id == O_Dig.Id )
        {
            StoryOutput(Dig_Grave_Fail);
            handled = true;

        }
        else if ( order.Id == O_Examine.Id || order.Id == O_Examine_At.Id )
        {
            I18_Gravecross_Shabby.IsInvisibleAt = false;
        }
        return (handled);

    }
    public bool Handle_I18_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I18_Graves(IFOrderSummary order)
    {
        bool handled = false;

        if( ( order.Id == O_Examine.Id || order.Id == O_Search.Id ) && ST_Read_Book.Val == 1 && I18_Gravecross_Crooked.Location.Id == I00_Zerotank.Id )
        {
            StoryOutput(Examine_I18_Graves);
            StoryOutput(Find_I18_Gravecross_Crooked);
            CG.TransferObject( I18_Gravecross_Crooked, L18_Outside_Pirates_Lair);
            ST_Read_Book.Val = 2;
            handled = true;
        }
        else if ( order.Id == O_Search.Id )
        {
            handled = DoOrder(O_Examine, I18_Graves, null, null );
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Gravecross_Fail);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I18_Gravecross_Crooked(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Read.Id || order.Id == O_Examine.Id)
        {
            StoryOutput(Examine_I18_Gravecross_Crooked);
            if (ST_Read_Crooked_Gravecross.Val == 0)
            {
                StoryOutput(Examine_I18_Gravecross_Crooked2);
                ST_Read_Crooked_Gravecross.Val = 1;
            }
            handled = true;
        }
        else if (order.Id == O_Pull.Id || order.Id == O_Pull_Out.Id || order.Id == O_Take.Id)
        {
            if (ST_Read_Crooked_Gravecross.Val == 0)
            {
                StoryOutput(Pull_I18_Gravecross_Crooked_Fail);
                handled = true;

            }
            else if ( SC_Rum_Taken.Active == true )
            {
                StoryOutput(Pull_I18_Gravecross_Crooked_Fail2);
                handled = true;

            }
            else if (ST_Read_Crooked_Gravecross.Val == 1)
            {
                ST_Read_Crooked_Gravecross.Val = 2;
                StoryOutput(Pull_I18_Gravecross_Crooked_Ok);
                CG.TransferObject(I18_Gravecross_Crooked, Hero);
                CG.TransferObject(I18_Small_Hole, L18_Outside_Pirates_Lair);
                GG.SetScoreToken(SC_Gravecross_Removed);
                handled = true;
            }
        }
        else if ((order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id) || (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id))
        {
            StoryOutput(Light_Gravecross_Fail);
            handled = true;

        }
        else if (order.Id == O_Dig.Id || order.Id == O_Dig_With.Id )
        {
            if( I18_Small_Hole.Location.Id == L18_Outside_Pirates_Lair.Id )
            {
                handled = DoOrder(O_Dig, I18_Small_Hole, null, null);
            }
            else
            {
                StoryOutput(Dig_Gravecross_Fail);
                handled = true;

            }
        }

        return (handled);

    }
    public bool Handle_I18_Bush(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Pull.Id || order.Id == O_Examine_Under.Id || order.Id == O_Remove.Id || order.Id == O_Pull_Off.Id || order.Id == O_Pluck .Id || order.Id == O_Search.Id || order.Id == O_Pick.Id || order.Id == O_Push_Aside.Id || order.Id == O_Remove.Id || order.Id == O_Pull_Out.Id )
        {
            StoryOutput(Pull_I18_Bush);
            CG.TransferObject(I18_Bush, LocRef.In, I00_Zerotank);
            CG.TransferObject(I18_Chest, LocRef.In, L18_Outside_Pirates_Lair);
            L18_Outside_Pirates_Lair.AddLocation(() => L18_Outside_Pirates_Lair_Short, () => L18_Outside_Pirates_Lair_Long2);
            GG.SetScoreToken(SC_Chest_Found);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I18_Small_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig.Id || order.Id == O_Dig_With.Id)
        {
            StoryOutput(Dig_I18_Small_Hole);
            CG.TransferObject(I18_Small_Hole, LocRef.In, I00_Zerotank);
            CG.TransferObject(I18_Big_Hole, LocRef.In, L18_Outside_Pirates_Lair);
            GG.SetScoreToken(SC_Hole_Enlarged);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I18_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoNorth(order);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I18_Chest(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Dig_Up.Id)
        {
            StoryOutput(Dig_Up_I18_Chest_Failed);


            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I18_Chest_Failed);


            handled = true;
        }
        else if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I18_Chest);


            handled = true;
        }

        return (handled);

    }
    public bool Handle_I19_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoSouth(order);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I19_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I19_Pole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Kick.Id || order.Id == O_Beat.Id )
        {
            StoryOutput(Kick_I19_Pole_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id )
        {
            StoryOutput(Take_I19_Pole_Fail);
            handled = true;
        }
        else if (order.Id == O_Climb.Id || order.Id == O_Climb_On.Id || order.Id == O_Climb_Up.Id)
        {
            StoryOutput(Climb_I19_Pole_Fail);
            handled = true;

        }
        else if (order.Id == O_Cut.Id || order.Id == O_Cut_With.Id)
        {
            StoryOutput(Cut_I19_Pole_Fail);
            handled = true;

        }
        else if ( order.Id == O_Hit_With.Id )
        {
            StoryOutput(Hit_I19_Pole_Fail);
            if( I00_Blaster_Box.Location.Id == I19_Pole.Id )
            {
                StoryOutput(Hit_I19_Pole_Fail2);

            }
            handled = true;

        }

        return (handled);

    }
    public bool HandleObj_I19_Pole(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Put_On.Id )
        {
            StoryOutput(Put_On_I19_Pole_Fail);
            handled = true;
        }

        return (handled);

    }

    public bool Handle_I19_Garden_Shed(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id && I00_Big_Zombie.Location.Id == L19_Inside_Pirates_Lair.Id && ST_Big_Zombie.Val == 0 )
        {
            if (ST_Shed_Blocked.Val == 0)
                ST_Shed_Blocked.Val = 1;
            StoryOutput(Open_I19_Garden_Shed_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Shed_Fail);
            handled = true;
        }
        else if (order.Id == O_Enter.Id )
        {
            if( I19_Garden_Shed.IsClosed == true )
            {
                StoryOutput(Enter_Shed_Fail);
            }
            else
            {
                StoryOutput(Enter_Shed_Fail2);
            }
            handled = true;
        }

        return (handled);

    }

    public bool Handle_I19_Huts(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Enter.Id)
        {
            StoryOutput(Enter_Huts_Fail);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I19_Shade_Sail(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Cut_With.Id && order.ObjectId2 == I00_Mussel.Id)
        {
            StoryOutput(Cut_I19_Shade_Sail);
            L19_Inside_Pirates_Lair.AddDescLong(() => L19_Inside_Pirates_Lair_Long2);
            CG.TransferObject(I19_Shade_Sail, I00_Zerotank2);
            CG.TransferObject(I00_Beige_Fabric_Strips, Hero);
            GG.SetScoreToken(SC_Sunsail_Strips);
            handled = true;
        }
        else if ( order.Id == O_Cut.Id )
        {
            if (I00_Gray_Fabric_Strips.Location.Id != I00_Zerotank.Id && I00_Mussel.Location.Id == Hero.Id)
            {
                StoryOutput(Cut_With_Mussel);
                handled = DoOrder(O_Cut_With, I19_Shade_Sail, I00_Mussel, null);
            }
            else
            {
                StoryOutput(Cut_With_Mussel_Unclear);
                handled = true;
            }
        }
        else if (order.Id == O_Light_With.Id && order.ObjectId2 == I00_Lighter.Id)
        {
            StoryOutput(Light_Sun_Sail_Fail);
            handled = true;
        }
        else if (order.Id == O_Pull.Id)
        {
            StoryOutput(Pull_Sun_Sail_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I20_Pirate_Flag(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput(Flag_Beyond_Reach);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I20_Rocket(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I00_Rocket_Fail);
            handled = true;
        }
        else if (order.Id == O_Fire.Id || order.Id == O_Start.Id )
        {
            StoryOutput(Fire_I00_Rocket_Fail);
            handled = true;
        }
        else if ( order.Id == O_Disable.Id )
        {

            StoryOutput(Disarm_I00_Rocket_Fail);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I20_Launching_Device(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I00_Launching_Device_Fail);
            handled = true;
        }
        else if (order.Id == O_Fire.Id || order.Id == O_Start.Id || order.Id == O_Shoot_With_At.Id || order.Id == O_Activate.Id || order.Id == O_Start.Id || order.Id == O_Use.Id || order.Id == O_Switch_On.Id )
        {
            StoryOutput(Fire_I00_Launching_Device_Fail);
            handled = true;
        }
        else if (order.Id == O_Disable.Id)
        {

            StoryOutput(Disarm_I00_Rocket_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I20_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed2);
            handled = true;
        }

        return (handled);

    }

    public bool Handle_I20_Mast(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb_Down.Id )
        {
            DoDown(order);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I20_Lookout(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Leave.Id)
        {
            DoDown(order);
            handled = true;
        }
        else if (order.Id == O_Enter.Id)
        {
            StoryOutput(Enter_I20_Lookout_Fail);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I21_Boat(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Leave.Id || order.Id == O_Climb_Out.Id || order.Id == O_Climb.Id || order.Id == O_Get_Out.Id || order.Id == O_Jump.Id || order.Id == O_Jump_Out.Id)
        {
            StoryOutput(Climb_I15_Boat);
            CG.TransferObject(Hero, LocRef.In, L03_Bay);
            DoWinchLine(L21_Boat_Shore.Id, L03_Bay.Id);
            DoLocation(null);
            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {

            StoryOutput(Break_I21_Boat);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {

            StoryOutput(Search_I03_Boat);
            handled = true;
        }
        else if (order.Id == O_Paddle.Id || order.Id == O_Unmoor.Id )
        {
            if( I00_Makeshift_Paddle.Location.Id == Hero.Id )
            {
                handled = DoOrder(O_Paddle, I00_Makeshift_Paddle, null, null);
            }
            else
            {
                StoryOutput(Paddle_Boat_Fail);

            }
            handled = true;
        }
        return (handled);

    }

    public bool Handle_I21_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Jump.Id || order.Id == O_Jump_In.Id || order.Id == O_Enter.Id || order.Id == O_Climb.Id || order.Id == O_Go.Id)
        {
            StoryOutput(Jump_I21_Water_Failed);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Paddle_To.Id)
        {
            DoOrder(O_Paddle_Solo, null, null, null);
            handled = true;

        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }



        return (handled);

    }
    public bool Handle_I21_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Paddle_To.Id )
        {
            StoryOutput(Paddle_To_There_Already);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I21_Island(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Paddle_To.Id)
        {
            StoryOutput(Paddle_To_There_Already);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I21_Horizon(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Paddle_To.Id)
        {
            StoryOutput(Paddle_I21_Horizon);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I22_Boat(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Jump.Id || order.Id == O_Jump_In.Id || order.Id == O_Climb.Id || order.Id == O_Leave.Id || order.Id == O_Climb_Out.Id || order.Id == O_Get_Out.Id)
        {
            foreach( IFObject ifo in GG.IFObjectList.Values)
            {
                if( ifo.Location != null && ifo.Location.Id == Hero.Id && ifo.Id != I00_Extended_Winch_Line_End.Id  )
                {
                    CG.TransferObject(ifo, I00_Zerotank4);
                }
            }

            // CG.TransferObject(I00_Parotti, I00_Zerotank4);
            StoryOutput(Jump_I22_Water);
            DoWinchLine(L22_Boat_Sea.Id, L31_Under_Water.Id);
            // DoGoCheck(L22_Boat_Sea.Id, L31_Under_Water.Id);
            CG.TransferObject(Hero, L31_Under_Water);
            DoLocation(null);
            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {

            StoryOutput(Break_I21_Boat);
            handled = true;
        }
        else if (order.Id == O_Search.Id)
        {

            StoryOutput(Search_I03_Boat);
            handled = true;
        }
        else if (order.Id == O_Paddle.Id)
        {
            if (I00_Makeshift_Paddle.Location.Id == Hero.Id)
            {
                handled = DoOrder(O_Paddle, I00_Makeshift_Paddle, null, null);
            }
            else
            {
                StoryOutput(Paddle_Boat_Fail);

            }
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I22_UFO(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Examine.Id )
        {
            StoryOutput(I22_UFO.Description());
            handled = true;

        }
        else if (order.Id != O_Examine.Id && order.Id != O_Note_Item.Id)
        {
            StoryOutput( Use_Ufo_Fail );
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I22_Water(IFOrderSummary order)
    {
        bool handled = false;

        if ( order.Id == O_Jump.Id || order.Id == O_Jump_In.Id || order.Id == O_Enter.Id || order.Id == O_Climb.Id || order.Id == O_Go.Id || order.Id == O_Dive.Id ) 
        {
            foreach (IFObject ifo in GG.IFObjectList.Values)
            {
                if (ifo.Location != null && ifo.Location.Id == Hero.Id && ifo.Id != I00_Extended_Winch_Line_End.Id)
                {
                    CG.TransferObject(ifo, I00_Zerotank4);
                }
            }

            StoryOutput(Jump_I22_Water);
            CG.TransferObject(Hero, L31_Under_Water);
            DoWinchLine(L22_Boat_Sea.Id, L31_Under_Water.Id);

            // Eigentlicher Transfer findet HIER statt, daher darf DoGoCheck nicht aufgerufen werden
            // DoGoCheck(L22_Boat_Sea.Id, L31_Under_Water.Id);
            DoLocation(null);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed);
            handled = true;
        }
        else if (order.Id == O_Paddle_To.Id)
        {
            DoOrder(O_Paddle_Solo, null, null, null);
            handled = true;

        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I22_Island(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Paddle_To.Id)
        {
            DoOrder(O_Paddle_Solo, null, null, null);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I22_Horizon(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Paddle_To.Id)
        {
            StoryOutput(Paddle_I21_Horizon);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I21_Bench(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Examine_Under.Id )
        {
            StoryOutput(Examine_Under_I21_Bench);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I22_Bench(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Examine_Under.Id)
        {
            StoryOutput(Examine_Under_I21_Bench);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I23_Insect_Box(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id)
        {
            ST_Examine_Insects.Val = 1;
        }

        return (handled);

    }
    public bool Handle_I23_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_West, null, null, null);
        }
        else if (order.Id == O_Kick.Id)
        {
            StoryOutput(Kick_I06_Oak_Door_Fail);
            handled = true;

        }

        return (handled);

    }

    public bool Handle_I23_Bed(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Sleep.Id || order.Id == O_Use.Id || order.Id == O_Lie_On.Id )
        {
            StoryOutput(Sleep_I23_Bed_Fail );
            handled = true;
        }
        else if ( order.Id == O_Examine_Under.Id || order.Id == O_Search.Id )
        {
            StoryOutput(Examine_Under_I23_Bed);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I23_Dr_Brown(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StartDialog(I23_Dr_Brown, Brown_Standard, Talk_Dr_Brown);
            handled = true;
        }
        else if (order.Id == O_Kiss.Id)
        {
            if (ST_Brown_Know.Val > 0)
                StoryOutput(Kiss_I23_Dr_Brown_Fail);
            else
                StoryOutput(Kiss_I23_Man_Fail);

            handled = true;
        }
        else if (order.Id == O_Beat.Id)
        {
            StoryOutput(Beat_Dr_Brown_Fail);
            handled = true;
        }
        else if (order.Id == O_Beat_With.Id && (order.ObjectId2 == I00_Bamboo_Stick.Id || order.ObjectId2 == I00_Crowbar.Id || order.ObjectId2 == I00_Rake.Id))
        {
            StoryOutput(Beat_Dr_Brown_Fail);
            handled = true;
        }
        else if (order.Id == O_Light_With.Id && (order.ObjectId2 == I00_Lighter.Id))
        {
            StoryOutput(Light_Dr_Brown_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I23_Dr_Brown, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I23_Dr_Brown, null);
            handled = true;
        }
        else if (order.Id == O_Listen.Id || order.Id == O_Listen_To.Id)
        {
            if (ST_Brown_Know.Val > 0)
                StoryOutput(Listen_Dr_Brown);
            else
                StoryOutput(Listen_Dr_Brown_Man);

            handled = true;
        }


        return (handled);

    }
    public bool HandleObj_I23_Dr_Brown(IFOrderSummary order)
    {
        bool handled = false;
        if( order.Id == O_Give_To.Id )
        {
            if( ST_Brown_Know.Val > 0 )
                StoryOutput(Give_Dr_Brown_Fail );
            else
                StoryOutput(Give_Dr_Brown_Fail_Man);

            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            if( ST_Brown_Know.Val > 0 )
                StoryOutput(Show_Dr_Brown_Fail);
            else
                StoryOutput(Show_Dr_Brown_Fail_Man);

            handled = true;
        }


        return (handled);

    }

    public bool Handle_I24_Shelf(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Search.Id )
        {
            handled = DoOrder(O_Examine, I24_Shelf, null, null);
        }
        else if ( order.Id == O_Examine_Under.Id )
        {
            StoryOutput(Examine_Under_I24_Shelf);

            handled = true;

        }

        return (handled);

    }
    public bool Handle_I24_Tools(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_I24_Tools_Fail);
            handled = true;
        }
        else if ( ( order.Id == O_Examine.Id || order.Id == O_Search.Id ) && I00_Crowbar.Location.Id == I00_Zerotank.Id)
        {
            StoryOutput(I24_Tools.Description());
            StoryOutput(Find_I00_Crowbar);
            CG.TransferObject(I00_Crowbar, LocRef.On, I24_Shelf);
            handled = true;
        }
        else if ((order.Id == O_Examine.Id || order.Id == O_Search.Id) )
        {
            StoryOutput(Find_I00_Crowbar2);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I24_Tree_House(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Leave.Id || order.Id == O_Climb.Id || order.Id == O_Climb_Down.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Down, null, null, null);
            DoDown(order2);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I24_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Leave.Id || order.Id == O_Climb_Down.Id || order.Id == O_Go_Through.Id || order.Id == O_Climb.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Down, null, null, null);
            DoDown(order2);
            handled = true;
        }
        else if ( order.Id == O_Examine_In.Id || order.Id == O_Search.Id )
        {
            StoryOutput(Examine_In_L24_Hole);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I26_Ladder(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id )
        {
            CG.TransferObject(Hero, LocRef.In, L27_Shaft);
            StoryOutput(Climb_Up_Ladder_Shaft);
            ShowLocation();
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I26_Cleaning_Cabinet(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_Cabinet_Fail);
            handled = true;
        }
        else if ( order.Id == O_Search.Id )
        {
            handled = DoOrder(O_Examine_In, I26_Cleaning_Cabinet, null, null);
        }

        return (handled);

    }
    public bool Handle_I26_Shaft(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            CG.TransferObject(Hero, LocRef.In, L27_Shaft);
            StoryOutput(Climb_Up_Ladder_Shaft);
            ShowLocation();
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I26_Table(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine_Under.Id)
        {
            StoryOutput(Examine_Under_I26_Table);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I26_Oak_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_West, null, null, null);

        }

        return (handled);

    }
    public bool Handle_I26_Stone_Door(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Open.Id && SC_Stone_Door.Active == false )
        {
            StoryOutput(Open_Stone_Door);
            GG.SetScoreToken(SC_Stone_Door);
        }
        else if ( order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_Stone_Door);

        }

        return (handled);

    }
    public bool Handle_I27_Ladder(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb_Down.Id)
        {
            CG.TransferObject(Hero, LocRef.In, L26_Lair);
            StoryOutput(Climb_Down_Ladder_Shaft);
            ShowLocation();
            handled = true;
        }
        else if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            DoUp(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I27_Shaft(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb_Down.Id)
        {
            CG.TransferObject(Hero, LocRef.In, L26_Lair);
            StoryOutput(Climb_Down_Ladder_Shaft);
            ShowLocation();
            handled = true;
        }
        else if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            DoUp(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I27_Door(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Open.Id ) && I27_Door.IsClosed == true  )
        {

            StartDialog(I27_Door, Door_Standard, Talk_Door);

            handled = true;
        }
        else if (order.Id == O_Talk.Id) /* && I27_Door.IsClosed == true */
        {

            StartDialog(I27_Door, Door_Standard, Talk_Door);

            handled = true;
        }
        else if (order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I27_Door_Fail);
            handled = true;
        }
        else if ( order.Id == O_Listen.Id || order.Id == O_Listen_To.Id )
        {
            StoryOutput(Listen_I27_Door);
            handled = true;
        }
        else if (order.Id == O_Close.Id && I27_Door.IsClosed == false)
        {
            StoryOutput(Close_I27_Door_Fail);
            handled = true;
        }
        else if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_Up, null, null, null);

        }

        return (handled);

    }
    public bool Handle_I27_Handscanner(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Touch.Id || order.Id == O_Press.Id || order.Id == O_Push.Id || order.Id == O_Use.Id)
        {

            StartDialog(I27_Door, Door_Standard, Talk_Door);


            handled = true;
        }

        return (handled);

    }
    public bool Handle_I28_Command_Chair(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Sit.Id || order.Id == O_Sit_On.Id )
        {
            StoryOutput(Sit_Command_Chair);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I28_Console(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Activate.Id || order.Id == O_Use.Id || order.Id == O_Touch.Id || order.Id == O_Switch_On.Id || order.Id == O_Turn_On.Id)
        {
            if (ST_Code_Console_Know.Val == 1)
            {
                StartDialog(I28_Console, Console_Standard, Talk_Console);
            }
            else
            {
                StoryOutput(Activate_Console_Fail1);
                I28_Console.AddDescription(() => Examine_I28_Console2);

                if (ST_Code_Console.Val == 0)
                {
                    ST_Code_Console.Val = 1;

                    if (ST_Doubloon_Examined.Val > 0)
                    {
                        StoryOutput(Doubloon_Examine);

                    }
                }
                else if (ST_Code_Console.Val == 10)
                {
                    StoryOutput(Activate_Console_Fail1_Doubloon);

                }
                else if (ST_Code_Console.Val <= 1 && ST_Doubloon_Examined.Val > 0)
                {
                    StoryOutput(Doubloon_Examine);

                }
                if (ST_New_Boxes_Grotto.Val == 0)
                {

                    ST_New_Boxes_Grotto.Val = 1;
                }
            }
            handled = true;
        }
        else if ( order.Id == O_Break.Id || order.Id == O_Break_With.Id )
        {
            StoryOutput(Break_I28_Console_Fail);
            handled = true;

        }
        return (handled);

    }
    public bool Handle_I28_Drawer(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {
            StoryOutput(Break_I28_Drawer_Fail);
            handled = true;

        }


        return (handled);

    }
    public bool Handle_I28_Radio(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Activate.Id || order.Id == O_Switch_On.Id || order.Id == O_Use.Id )
        {
            StoryOutput(Activate_I28_Radio_Fail);

            handled = true;
        }
        else if (order.Id == O_Repair.Id)
        {
            StoryOutput(Repair_I28_Radio_Fail);

            handled = true;
        }
        else if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_I28_Radio_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I28_Charging_Cable(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Connect_With.Id || order.Id == O_Put_In.Id ) && order.ObjectId2 == I00_Plastic_Skull.Id) 
        {
            IFOrderSummary order2 = CreateOrder(O_Connect_With, I00_Plastic_Skull, I28_Charging_Cable, null);
            Handle_I00_Plastic_Skull(order2);

            handled = true;
        }
        else if ( order.Id == O_Pull.Id || order.Id == O_Take.Id )
        {
            StoryOutput(Take_Cable_Fail);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I28_Door(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id)
        {
            CG.TransferObject(I28_Shaft, L28_Alien_HQ);
        }
        else if ( order.Id == O_Close.Id)
        {
            CG.TransferObject(I28_Shaft, I00_Zerotank3);

        }
        else if (order.Id == O_Go_Through.Id)
        {
            handled = DoOrder(O_Down, null, null, null);

        }


        return (handled);

    }
    public bool Handle_I30_Bed(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Sleep.Id || order.Id == O_Use.Id || order.Id == O_Lie_On.Id)
        {
            StoryOutput(Sleep_I30_Bed_Fail);

            handled = true;
        }
        else if (order.Id == O_Examine_Under.Id || order.Id == O_Search.Id)
        {
            StoryOutput(Examine_Under_I23_Bed);
            handled = true;

        }


        return (handled);

    }
    public bool Handle_I28_Passage(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Northeast, null, null, null);
            DoNortheast(order2);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I28_Photo(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id )
        {
            StoryOutput(Take_I28_Photo_Fail);

            handled = true;
        }
        else if (order.Id == O_Turn.Id)
        {
            StoryOutput(Turn_I28_Photo);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I28_Shaft(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I28_Sculpture(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Move.Id)
        {
            StoryOutput(Move_I28_Sculpture_Fail);
        }
        return (handled);

    }
    public bool Handle_I28_Painting(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Move.Id)
        {
            StoryOutput(Move_I28_Painting_Fail);
        }

        return (handled);

    }

    public bool Handle_I30_Passage(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Go.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Southwest, null, null, null);
            DoSouthwest(order2);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I31_Lock_Gate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Open.Id)
        {
            StoryOutput(Open_I31_Lock_Gate_Failed);

            handled = true;
        }
        else  if (order.Id == O_Go_Through.Id)
        {
            StoryOutput(Go_Through_I31_Lock_Gate_Failed);

            handled = true;

        }


        return (handled);

    }
    public bool Handle_I31_Button(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Press.Id || order.Id == O_Push.Id)
        {
            StoryOutput(Press_I31_Button_Failed);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I31_Tow_Hook(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Pull.Id)
        {
            StoryOutput(Pull_I31_Tow_Hook_Failed);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I31_Connected_Winch_Line(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id || order.Id == O_Pull.Id)
        {
            StoryOutput(Pull_I31_Connected_Winch_Line_Failed);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I31_Sand(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Dig.Id || order.Id == O_Search.Id || order.Id == O_Examine.Id) && I00_Mussel.Location.Id == I00_Zerotank.Id)
        {
            StoryOutput(Dig_I31_Sand_Ok);
            CG.TransferObject(I00_Mussel, Hero);
            GG.SetScoreToken(SC_Dig_Sand);
            handled = true;
        }
        else if (order.Id == O_Eat.Id)
        {
            StoryOutput(Eat_Sand_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Sand_Fail);
            handled = true;

        }

        return (handled);

    }
    public bool Handle_I31_Water(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_I31_Water_Fail);

            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I31_Ufo(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Open.Id )
        {
            StoryOutput(Open_I31_UFO_Fail);

            handled = true;

        }

        return (handled);

    }
    public bool Handle_I31_Ground(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Dig.Id || order.Id == O_Search.Id)
        {
            handled = DoOrder( O_Dig, I31_Sand, null, null );
        }

        return (handled);

    }

    public bool Handle_I32_Crevice(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_In.Id || order.Id == O_Climb_Down.Id || order.Id == O_Enter.Id || order.Id == O_Climb_Through.Id || order.Id == O_Go_Through.Id  )
        {
            StoryOutput(Climb_I32_Crevice);
            CG.TransferObject(Hero, L33_Valley_River);
            ShowLocation();
            GG.SetScoreToken(SC_Valley_Entered);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I32_Slope(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I32_Rocks(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I32_Hill(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }

    public bool Handle_I33_Wall(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I33_Rock(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Examine.Id || order.Id == O_Examine_Behind.Id )
        {
            I33_Rock.IsInvisibleBehind = false;
        }

        return (handled);

    }
    public bool Handle_I33_Riverbank(IFOrderSummary order)
    {
        bool handled = false;


        return (handled);

    }
    public bool Handle_I33_River(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Examine.Id || order.Id == O_Examine_In.Id || order.Id == O_Search.Id)
        {
            I33_River.IsInvisibleIn = false;
        }


        return (handled);

    }
    public bool Handle_I33_Water(IFOrderSummary order)
    {
        bool handled = false;
        if( order.Id == O_Examine.Id )
        {
            StoryOutput(I33_Water.Description());
            ListItems(I33_River.Id, LocRef.In, Helper.Insert(S_Item_Inventory, I33_River, Hero ), true, Helper.Insert(S_Item_Inventory_Nothing, Hero, I33_River ), Gcase.nom_indef);
            I33_River.IsInvisibleIn = false;


            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Water_Fail);
            handled = true;
        }
        else if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id )
        {
            StoryOutput(Drink_Water_Fail);
            handled = true;

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Plastic_Bucket.Id)
        {
            handled = DoOrder(O_Fill_With, I00_Plastic_Bucket, order.Object1, null);

        }
        else if (order.Id == O_Take_With.Id && order.ObjectId2 == I00_Sack.Id)
        {
            StoryOutput(Take_Water_Sack_Fail);

            handled = true;
        }

        return (handled);

    }
    public bool Handle_I34_Stoneplate(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Push.Id || order.Id == O_Pull.Id || order.Id == O_Move.Id || order.Id == O_Open.Id || order.Id == O_Press.Id || order.Id == O_Lift.Id )
        {
            if (ST_Treasure_Allowed.Val == 100)
            {
                StoryOutput(Push_Stoneplate_Fail_Done);
                handled = true;

            }
            else if (ST_Treasure_Allowed.Val == 0)
            {
                StoryOutput(Push_Stoneplate_Fail_Not_Allowed);
                ST_Try_Stoneplate.Val = 1;
                handled = true;

            }
            else if( ST_Treasure_Allowed.Val == 200 && SC_Treasure_Found.Active == false )
            {
                StoryOutput(Push_Stoneplate_Ok);
                CG.TransferObject(I34_Treasure, L34_Valley_Stoneplate);
                L34_Valley_Stoneplate.AddDescLong(() => L34_Valley_Stoneplate_Long2);
                I34_Stoneplate.AddDescription(() => Examine_I34_Stoneplate2);
                I34_Hole.AddDescription(() => Examine_I34_Hole2);
                I34_Treasure.AddDescription(() => Examine_I34_Treasure2);
                GG.SetScoreToken(SC_Treasure_Found);
                handled = true;

            }
            else
            {
                StoryOutput(Push_Stoneplate_Fail_Done);
                handled = true;

            }

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I34_Skeletons(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StartDialog(I34_Skeletons, Skeletons_Standard, Talk_Skeletons);
            handled = true;
        }
        else if ( order.Id == O_Dance_With.Id )
        {
            StoryOutput(Dance_With_Skeletons_Fail);
            handled = true;
        }
        else if (order.Id == O_Give_To.Id && order.Object2.IsTalkable == false)
        {
            DoOrder(O_Give_To, order.Object2, I34_Skeletons, null);
            handled = true;
        }
        else if (order.Id == O_Show_To.Id)
        {
            DoOrder(O_Show_To, order.Object2, I34_Skeletons, null);
            handled = true;
        }
        return handled;
    }
    public bool Handle_I34_River(IFOrderSummary order)
    {
        bool handled = false;

        return handled;
    }
    public bool Handle_I34_Table_Mountain(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Climb_Down.Id )
        {
            DoDown(order);
            handled = true;
        }

        return handled;
    }
    public bool Handle_I34_Stepped_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoDown(order);
            handled = true;
        }

        return handled;
    }
    public bool Handle_I34_Treasure(IFOrderSummary order)
    {
        bool handled = false;

        if ( ( order.Id == O_Fill_In.Id || order.Id == O_Put_In.Id || order.Id == O_Take_With.Id) && order.ObjectId2 == I00_Sack.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I34_Treasure, null);
            handled = Handle_I00_Sack(order2);
        }
        else if ((order.Id == O_Fill_In.Id || order.Id == O_Put_In.Id) )
        {
            StoryOutput(Take_Treasure_Fail3);
            handled = true;
        }
        else if (order.Id == O_Fill.Id && I00_Sack.Location.Id == Hero.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Fill_With, I00_Sack, I34_Treasure, null);
            handled = Handle_I00_Sack(order2);
        }
        else if (order.Id == O_Take.Id )
        {
            StoryOutput(Take_Treasure_Fail);
            handled = true;
        }

            return handled;
    }
    public bool Handle_I35_Gravel(IFOrderSummary order)
    {
        bool handled = false;

        return (handled);

    }
    public bool Handle_I35_Hole(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Enter.Id || order.Id == O_Climb_In.Id || order.Id == O_Climb.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id || order.Id == O_Jump_In.Id || order.Id == O_Jump.Id )
        {
            if( ( I00_Neopren_Suit.Location.Id != Hero.Id || I00_Neopren_Suit.IsDressed == false ) && (I00_Neopren_Suit_Protected.Location.Id != Hero.Id || I00_Neopren_Suit_Protected.IsDressed == false))
            {
                StoryOutput(Enter_I35_Hole_Fail_No_Protection);
                ST_Try_Hole.Val = 1;
                handled = true;
            }
            /*
            else if( I00_Neopren_Suit.Location.Id == Hero.Id && I00_Neopren_Suit.IsDressed == true )
            {
                StoryOutput(Enter_I35_Hole_Fail_No_Protection2);
                handled = true;

            }
            */
            else if ( ( I00_Neopren_Suit_Protected.Location.Id == Hero.Id && I00_Neopren_Suit_Protected.IsDressed == true)
                || (I00_Neopren_Suit.Location.Id == Hero.Id && I00_Neopren_Suit.IsDressed == true)
                )
            {
                if( I00_Jacket.Location.Id == Hero.Id && I00_Jacket.IsDressed == true && I00_Parotti.Location.Id == Hero.Id )
                {
                    if(I00_Sack_With_Treasure.Location.Id == Hero.Id)
                    {
                        StoryOutput(Enter_I35_Hole_Ok_Parrot_Treasure);

                    }
                    else
                    {
                        StoryOutput(Enter_I35_Hole_Ok_Parrot);

                    }
                }
                else
                {
                    if (I00_Sack_With_Treasure.Location.Id == Hero.Id)
                    {
                        StoryOutput(Enter_I35_Hole_Ok_Treasure);
                    }
                    else
                    {
                        StoryOutput(Enter_I35_Hole_Ok);
                    }
                }
                CG.TransferObject(Hero, L05_Stone_Path_Cave);
                GG.SetScoreToken(SC_Return_From_Valley);

                // Der Sack mit dem Schatz landet irgendwo
                if( I00_Sack_With_Treasure.Location.Id == Hero.Id )
                {
                    CG.TransferObject(I00_Sack_With_Treasure, L05_Stone_Path_Cave);

                }
                ShowLocation();
                handled = true;

            }
        }
        else if ( order.Id == O_Dig.Id )
        {
            StoryOutput(Dig_I35_Hole_Fail );
            handled = true;
        }

        return handled;
    }
    public bool Handle_I35_Geyser(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Enter.Id || order.Id == O_Climb_In.Id || order.Id == O_Climb.Id || order.Id == O_Go_To.Id || order.Id == O_Go_Through.Id)
        {
            IFOrderSummary order2 = CreateOrder(O_Climb_In, I35_Hole, null, null);
            handled = Handle_I35_Hole(order2);
        }
        else if ( order.Id == O_Touch.Id )
        {
            StoryOutput(Touch_Geyser_Failed);
            handled = true;

        }

        return handled;
    }

    public bool Handle_I36_Sea(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Drink.Id || order.Id == O_Drink_From.Id)
        {
            StoryOutput(Drink_Sea_Failed2);
            handled = true;
        }
        else if (order.Id == O_Swim.Id)
        {
            StoryOutput(Swim_I36_Sea);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I36_Railing(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id || order.Id == O_Knock.Id || order.Id == O_Touch.Id || order.Id == O_Push.Id || order.Id == O_Pull.Id || order.Id == O_Move.Id || order.Id == O_Take.Id )
        {
            StoryOutput(Examine_I36_Railing);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I36_Crank(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Turn.Id || order.Id == O_Pull.Id || order.Id == O_Push.Id)
        {
            if (ST_Rope_Ufo.Val == 1)
            {
                StoryOutput(Pull_Ufo);
                CG.TransferObject(I00_Extended_Winch_Line_End, L36_Small_Hill);
                CG.TransferObject(I31_Connected_Winch_Line, I00_Zerotank2);
                CG.TransferObject(I07_Connected_Winch_Line, I00_Zerotank2);
                CG.TransferObject(I36_Connected_Winch_Line, I00_Zerotank2);
                CG.TransferObject(I07_UFO, L07_Beach_Ship);
                CG.TransferObject(I07_Button, L07_Beach_Ship);
                CG.TransferObject(I07_Tank, L07_Beach_Ship);
                CG.TransferObject(I00_Rag, L07_Beach_Ship);
                ST_Rope_Ufo.Val = 2;
                GG.SetScoreToken(SC_UFO_Pulled);
            }
            else if (I36_Winch_Line_End.Location.Id == Hero.Id)
            {
                StoryOutput(Turn_I36_Crank2);
                CG.TransferObject(I36_Winch_Line_End, L36_Small_Hill);
                CG.TransferObject(I00_Line, I00_Zerotank2);
            }
            else if (I00_Extended_Winch_Line_End.Location.Id == Hero.Id)
            {
                StoryOutput(Turn_I36_Crank2);
                CG.TransferObject(I00_Extended_Winch_Line_End, L36_Small_Hill);
                CG.TransferObject(I00_Extended_Winch_Line, I00_Zerotank2);
            }
            else
            {
                StoryOutput(Turn_I36_Crank);
                CG.TransferObject(I00_Line, I00_Zerotank);

                if( I00_Extended_Winch_Line_End.Location.Id != I00_Zerotank.Id )
                {
                    CG.TransferObject(I00_Extended_Winch_Line_End, L36_Small_Hill);

                }
                else
                {
                    CG.TransferObject(I36_Winch_Line_End, L36_Small_Hill);

                }
            }
            handled = true;
        }
        else if ((order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id || order.Id == O_Connect_With.Id) && ( order.ObjectId2 == I00_Long_Rope.Id || order.ObjectId2 == I00_Long_Fabric_Strips.Id || order.ObjectId2 == I00_String.Id || order.ObjectId2 == I00_Gray_Fabric_Strips.Id || order.ObjectId2 == I00_Beige_Fabric_Strips.Id))
        {
            StoryOutput(Tie_Something_Crank_Fail);

            handled = true;
        }


        return (handled);

    }
    public bool Handle_I00_Line(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Line_Fail);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Tie_With.Id) && order.ObjectId2 == I00_Long_Rope.Id)
        {
            handled = DoOrder(O_Tie_With, I00_Long_Rope, I00_Line, null);
        }
        else if ((order.Id == O_Cut_With.Id ) && order.ObjectId2 == I00_Mussel.Id)
        {
            StoryOutput(Cut_Line_Fail );
            handled = true;
        }
        else if ( order.Id == O_Untie.Id || order.Id == O_Untie_From.Id )
        {
            StoryOutput(Untie_Line_Fail);
            handled = true;

        }
        else if (order.Id == O_Unwind.Id || order.Id == O_Pull.Id )
        {
            StoryOutput(Unwind_Line_Fail);
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I36_Line_Winch(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Break.Id || order.Id == O_Break_With.Id)
        {

            StoryOutput(Break_I36_Line_Winch);
            handled = true;
        }
        else if (order.Id == O_Repair.Id || order.Id == O_Repair_With.Id )
        {

            StoryOutput(Repair_I36_Line_Winch);
            handled = true;
        }
        else if ( order.Id == O_Pull.Id )
        {
            StoryOutput(Pull_I36_Line_Winch);
            handled = true;

        }
        else if (order.Id == O_Cut_With.Id || order.Id == O_Cut.Id)
        {
            StoryOutput(Cut_Line_Fail);
            handled = true;
        }
        else if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Line_Fail);
            handled = true;
        }
        else if (order.Id == O_Unwind.Id)
        {
            StoryOutput(Pull_I36_Line_Winch);
            handled = true;
        }



        return (handled);

    }
    public bool Handle_I36_Connected_Winch_Line(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Take.Id)
        {
            StoryOutput(Take_Connected_Winch_Line_Fail);
            handled = true;
        }



        return (handled);

    }
    public bool Handle_I36_Path(IFOrderSummary order)
    {
        bool handled = false;
        if (order.Id == O_Follow.Id)
        {
            StoryOutput(Follow_I36_Path);
            CG.TransferObject(Hero, L07_Beach_Ship);
            ShowLocation();
            handled = true;
        }


        return (handled);

    }
    public bool Handle_I36_Beach(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Go_To.Id )
        {
            handled = DoOrder(O_Southeast, null, null, null);
        }

        return (handled);

    }
    public bool Handle_I36_Hill(IFOrderSummary order)
    {
        bool handled = false;

        if( order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id )
        {
            StoryOutput(Climb_I36_Hill_Fail);
            handled = true;
        }
        else if ( order.Id == O_Climb_Down.Id )
        {
            DoSoutheast(order);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I36_Shipwreck(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Knock.Id || order.Id == O_Knock_On.Id || order.Id == O_Knock_At.Id)
        {
            StoryOutput(Knock_I01_Shipwreck_Fail);
            handled = true;
        }
        else if (order.Id == O_Go_To.Id)
        {
            DoSoutheast(order);
            handled = true;
        }
        return (handled);

    }
    public bool Handle_I36_Winch_Line_End(IFOrderSummary order)
    {
        bool handled = false;

        if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I00_Long_Rope.Id))
        {
            if( I36_Winch_Line_End.Location.Id == Hero.Id )
            {
                StoryOutput(Extend_Line_Hero);

            }
            else
            {
                StoryOutput(Extend_Line);

            }
            CG.TransferObject(I00_Extended_Winch_Line_End, I36_Winch_Line_End.Location);
            CG.TransferObject(I36_Winch_Line_End, I00_Zerotank2);
            CG.TransferObject(I00_Long_Rope, I00_Zerotank2);
            CG.TransferObject(I00_Line, I00_Zerotank2);
            GG.SetScoreToken(SC_Winchline_Extended);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I07_Shipwreck.Id || order.ObjectId2 == I00_Rope_End.Id))
        {
            if (ST_L07_Rope_Pulled.Val > 0)
            {
                StoryOutput(Tie_Winch_Line_End_Ship_fail);
            }
            else
            {
                StoryOutput(Tie_Winch_Line_End_Ship_fail2);

            }
            handled = true;
        }
        else if (order.Id == O_Take.Id && I36_Winch_Line_End.Location.Id == L36_Small_Hill.Id )
        {
            StoryOutput(Take_End);
            CG.TransferObject(I36_Winch_Line_End, Hero);
            I36_Winch_Line_End.ResetDescriptionLoc();
            I36_Winch_Line_End.IsBackground = false;
            handled = true;

        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id) && (order.ObjectId2 == I00_Arrow.Id || order.ObjectId2 == I00_Arrow_Cord.Id))
        {
            StoryOutput(Tie_Winch_Line_End_fail);
            handled = true;
        }
        else if ((order.Id == O_Connect_With.Id || order.Id == O_Attach_To.Id || order.Id == O_Tie_With.Id))
        {
            StoryOutput(Tie_Winch_Line_End_fail3, order.Object2);
            handled = true;
        }
        else if (order.Id == O_Pull.Id )
        {
            StoryOutput(Pull_Winch_Line_End);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id || order.Id == O_Throw.Id ) && (order.ObjectId2 == I36_Railing.Id || order.ObjectId2 == I36_Shipwreck.Id ) )
        {
            StoryOutput(Throw_Winch_Line_End_Railing_fail3, order.Object2);
            handled = true;
        }
        else if ((order.Id == O_Throw_At.Id || order.Id == O_Throw.Id) && ( order.ObjectId2 == I07_Railing.Id || order.ObjectId2 == I07_Shipwreck.Id || order.ObjectId2 == I07_Bow.Id ) )
        {
            StoryOutput(Throw_Winch_Line_End_L07_Railing_fail3, order.Object2);
            handled = true;
        }
        else if ( order.Id == O_Drop.Id && ( Hero.Location.Id == L21_Boat_Shore.Id || Hero.Location.Id == L22_Boat_Sea.Id || Hero.Location.Id == L31_Under_Water.Id))
        {
            StoryOutput(Drop_Winch_Line_End_Fail);
            handled = true;
        }

        return (handled);

    }
    public bool Handle_I38_Table_Mountain(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Climb.Id || order.Id == O_Climb_Up.Id)
        {
            DoUp(order);
            handled = true;
        }

        return handled;
    }
    public bool Handle_I38_Stepped_Path(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Follow.Id)
        {
            DoUp(order);
            handled = true;
        }

        return handled;
    }
    public bool Handle_I_Cookies(IFOrderSummary order)
    {
        bool handled = false;

 
        return (handled);
    }
    public bool Handle_I_Cookies_Post(IFOrderSummary order, bool success)
    {
        bool handled = false;

  
        return (handled);
    }
    public bool Handle_I_Bag(IFOrderSummary order)
    {
        bool handled = false;

 
        return (handled);
    }
    public bool Handle_I_FL_Door(IFOrderSummary order)
    {
        bool handled = false;

        return (handled);
    }

    public bool DoUnmoorSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (Hero.Location.Id == L21_Boat_Shore.Id)
        {
            handled = DoPaddleSoloGame(order);
        }
        else if (Hero.Location.Id == L03_Bay.Id)
        {
            handled = DoOrder(O_Climb_In, I03_Boat, null, null);
        }
        return handled;
    }
    public bool DoDiveSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (Hero.Location.Id == L22_Boat_Sea.Id)
        {
            handled = DoOrder(O_Dive, I22_Sea, null, null);
        }
        else if (Hero.Location.Id == L21_Boat_Shore.Id || Hero.Location.Id == L03_Bay.Id || Hero.Location.Id == L01_Beach.Id || Hero.Location.Id == L07_Beach_Ship.Id || Hero.Location.Id == L04_Stone_Path.Id || Hero.Location.Id == L05_Stone_Path_Cave.Id || Hero.Location.Id == L17_River.Id)
        {
            StoryOutput(Dive_Fail);
            handled = true;
        }

        return handled;
    }
    public bool DoPaddleSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        // Hat man denn ein Paddel?
        if (I00_Makeshift_Paddle.Location.Id == Hero.Id)
        {
            if (Hero.Location.Id == L21_Boat_Shore.Id)
            {
                ST_Boat_Tried.Val = 1;
                if (I00_Smartwatch.Location.Id == Hero.Id && I00_Smartwatch.IsDressed == true)
                {
                    if (ST_Ufo_Hint.Val < 2)
                    {
                        StoryOutput(Paddle_Boat_To_Sea_Fail2);
                        handled = true;
                    }
                    else if (I36_Winch_Line_End.Location.Id == Hero.Id || I36_Winch_Line_End.Location.Id == Hero.Location.Id)
                    {
                        StoryOutput(Paddle_Boat_To_Sea_Fail3);
                        handled = true;

                    }
                    else if (I07_UFO.Location.Id == L07_Beach_Ship.Id )
                    {
                        StoryOutput(Paddle_Boat_To_Sea_Fail5);
                        handled = true;

                    }
                    else
                    {
                        StoryOutput(Paddle_Boat_To_Sea);
                        CG.TransferObject(Hero, LocRef.In, L22_Boat_Sea);
                        DoWinchLine(L21_Boat_Shore.Id , L22_Boat_Sea.Id);
                        // DoGoCheck(L21_Boat_Shore.Id, L22_Boat_Sea.Id);
                        ShowLocation();
                        GG.SetScoreToken(SC_Paddle_Boat);
                        TransferAToB(L21_Boat_Shore.Id, L22_Boat_Sea.Id);
                        handled = true;
                    }
                }
                else
                {
                    if (ST_Ufo_Hint.Val < 2)
                    {
                        StoryOutput(Paddle_Boat_To_Sea_Fail);
                        handled = true;
                    }
                    else
                    {
                        StoryOutput(Paddle_Boat_To_Sea_Fail4);
                        handled = true;

                    }
                }
            }
            else if (Hero.Location.Id == L22_Boat_Sea.Id)
            {
                StoryOutput(Paddle_Boat_To_Shore);
                handled = true;
                DoWinchLine(L22_Boat_Sea.Id, L21_Boat_Shore.Id);
                // DoGoCheck(L22_Boat_Sea.Id, L21_Boat_Shore.Id );
                CG.TransferObject(Hero, LocRef.In, L21_Boat_Shore);
                TransferAToB( L22_Boat_Sea.Id, L21_Boat_Shore.Id);
                L21_Boat_Shore.LocationProp.South = L22_Boat_Sea.Id;
                ShowLocation();
            }
            else
            {
                StoryOutput(Paddle_Without_Boat_Fail);
                handled = true;

            }
        }
        else if ( ( Hero.Location.Id == L21_Boat_Shore.Id || Hero.Location.Id == L22_Boat_Sea.Id) && I00_Tennis_Rackets.Location.Id == Hero.Id )
        { 
            StoryOutput(Paddle_With_Racket_Fail);
            handled = true;
        }
        else if (Hero.Location.Id == L21_Boat_Shore.Id || Hero.Location.Id == L22_Boat_Sea.Id)
        {
            StoryOutput(Paddle_Without_Paddle_Fail);
            handled = true;
        }

        return (handled);
    }
    public bool DoTurnSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        if (ST_Poetry_Sentence2.Val > 0 && I00_Parotti.Location.Id == Hero.Id)
        {
            StoryOutput(Turn_Parrot_Comment);
            handled = true;
        }

        return handled;
    }
    public bool DoSleepSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        if (Hero.Location.Id == L30_Chamber.Id)
        {
            handled = DoOrder(O_Sleep, I30_Bed, null, null);   
        }
        else if (Hero.Location.Id == L23_Shed.Id)
        {
            handled = DoOrder(O_Sleep, I23_Bed, null, null);
        }

        return handled;
    }
    public bool DoListenSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (Hero.Location.Id == L06_Cave.Id )
        {
            handled = DoOrder(O_Listen_To , I06_Stalactites, null, null);
        }

        return handled;
    }
    public bool DoDigSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (Hero.Location.Id == L01_Beach.Id || Hero.Location.Id == L03_Bay.Id || Hero.Location.Id == L07_Beach_Ship.Id  )
        {
            StoryOutput(Dig_I01_Sand);
            handled = true;
        }
        else if ( Hero.Location.Id == L02_Dunes.Id )
        {
            handled = DoOrder(O_Dig, I02_Dunes, null, null );
        }
        else if (Hero.Location.Id == L31_Under_Water.Id)
        {
            handled = DoOrder(O_Dig, I31_Sand, null, null);
        }
        else if ( Hero.Location.Id == L14_Jungle_Clearing.Id )
        {
            StoryOutput(Dig_I14_Clearing);
            handled = true;

        }

        return handled;
    }
    public bool DoDanceSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (Hero.Location.Id == L34_Valley_Stoneplate.Id)
        {

            IFOrderSummary newOrder = CreateOrder(O_Dance_With, I34_Skeletons, null, null);

            handled = Handle_I34_Skeletons(newOrder);
        }
        else if ( Hero.Location.Id == L19_Inside_Pirates_Lair.Id && I00_Blaster_Box.Location.Id == I19_Pole.Id )
        {
            StoryOutput(Dance_Tekkno);
            handled = true;
        }
        else if (Hero.Location.Id == L24_Treehouse.Id && I00_Blaster_Box.Location.Id == I24_Shelf.Id && ST_Tekkno_Shelf_Active.Val > 0 )
        {
            StoryOutput(Dance_Tekkno);
            handled = true;

        }

        return handled;
    }
    public bool DoStompSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        if( ST_Poetry_Sentence1.Val > 0 && I00_Parotti.Location.Id == Hero.Id)
        {
            StoryOutput(Stomp_Parrot_Comment);
            handled = true;
        }

        return handled;
    }
    public bool DoBowSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        if (ST_Poetry_Sentence3.Val > 0 && I00_Parotti.Location.Id == Hero.Id)
        {
            StoryOutput(Bow_Parrot_Comment);
            handled = true;
        }
        return handled;
    }
    public bool DoClapSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if (ST_Poetry_Sentence4.Val > 0 && I00_Parotti.Location.Id == Hero.Id)
        {
            StoryOutput(Clap_Parrot_Comment);
            handled = true;
        }

        return handled;
    }
    public bool DoClapInSoloGame(IFOrderSummary order)
    {
        bool handled = false;
        if ( order.Object1.Id == I00_Hands.Id )
        {
            handled = DoOrder(O_Clap, null, null, null);
            handled = true;
        }

        return handled;
    }
    public bool DoGetOutGame(IFOrderSummary order)
    {
        bool handled = false;

        return handled;
    }
    public bool DoLeaveSoloGame(IFOrderSummary order)
    {
        bool handled = false;

        if( Hero.Location.Id == L21_Boat_Shore.Id )
        {
            IFOrderSummary order2 = CreateOrder(O_Leave, I21_Boat, null, null);
            Handle_I21_Boat(order2);
            handled = true;
        }
        else if ( Hero.Location.Id == L31_Under_Water.Id )
        {
            DoOrder(O_Surface, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L10_Captains_Cabin.Id)
        {
            DoOrder(O_West, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L23_Shed.Id)
        {
            DoOrder(O_West, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L07_Beach_Ship.Id && Hero.IsSeated == true )
        {
            DoOrder(O_Stand_Up, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L09_Ship_Below_Deck.Id)
        {
            DoOrder(O_Up, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L08_Ship_Deck.Id)
        {
            DoOrder(O_West, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L19_Inside_Pirates_Lair.Id)
        {
            DoOrder(O_South, null, null, null);
            handled = true;
        }
        else if (Hero.Location.Id == L07_Beach_Ship.Id && Hero.IsSeated == true)
        {
            DoOrder(O_Stand_Up, null, null, null);
            handled = true;
        }

        return handled;
    }
    public bool DoSurfaceGame(IFOrderSummary order)
    {
        bool handled = false;

        if( Hero.Location.Id == L31_Under_Water.Id )
        {
            DoOrder(O_Up, null, null, null);
            /*
            StoryOutput(Emerge_Water_Ok);
            CG.TransferObject(Hero, LocRef.In, L22_Boat_Sea);
            CG.TransferObject(I00_Parotti, Hero);
            ShowLocation();
            */
            handled = true;
        }

        return handled;
    }
    public bool DoHelpGame(IFOrderSummary order)
    {
        bool handled = true;

        StartDialog(null, null, Help_Dialog);

        return handled;
    }
    public bool DoManual(IFOrderSummary order)
    {
        bool handled = true;

        StartDialog(null, null, Talk_Manual);

        return handled;
    }


    public bool DoYohoGame(IFOrderSummary order)
    {
        bool handled = true;

        if (Hero.Location.Id == L39_Startpoint.Id)
        {
            CG.TransferObject(Hero, L01_Beach);
            StoryIntro();
        }
        else
        {
            StoryOutput(Yoho_Failed_Game);
        }
        return handled;
    }
    public bool DoEnterGame(IFOrderSummary order)
    {
        bool handled = true;

        if( Hero.Location.Id == L03_Bay.Id )
        {
            handled = DoOrder(O_Climb, I03_Boat, null, null);
        }
        else if (Hero.Location.Id == L32_Crevice.Id)
        {
            handled = DoOrder(O_Climb, I32_Crevice, null, null);
        }
        else if (Hero.Location.Id == L07_Beach_Ship.Id && I07_UFO.Location.Id == L07_Beach_Ship.Id )
        {
            handled = DoOrder(O_Go_Through, I07_Lock_Gate, null, null);
        }
        else
        {
            StoryOutput(Enter_Failed_Game, Hero);

            handled = true;
        }

        return handled;
    }
    public bool DoShineGame(IFOrderSummary order)
    {
        bool handled = false;

        if (I00_Flashlight.Location.Id == Hero.Id )
        {
            StoryOutput(With_Flashlight);
            handled = DoOrder(O_Shine_At, I00_Flashlight, order.Object1, null);
        }

        return handled;
    }
    public bool DoLightGame(IFOrderSummary order)
    {
        bool handled = false;

        if (I00_Flashlight.Location.Id == Hero.Id && ( order.ObjectId1 == I07_Bow.Id || order.ObjectId1 == I06_Oak_Door.Id || order.ObjectId1 == I12_Trees.Id || order.ObjectId1 == I13_Trees.Id || order.ObjectId1 == I11_Trees.Id || order.ObjectId1 == I02_Sand.Id || order.ObjectId1 == I02_Dunes.Id || order.ObjectId1 == I07_Shipwreck.Id || order.ObjectId1 == I01_Sand.Id || order.ObjectId1 == I03_Boat.Id) )
        {
            StoryOutput(With_Flashlight);
            handled = DoOrder(O_Shine_At, I00_Flashlight, order.Object1, null);
        }

        return handled;
    }
    public bool DoPrayGame(IFOrderSummary order)
    {
        bool handled = true;

        if( Hero.Location.Id == L18_Outside_Pirates_Lair.Id )
        {
            StoryOutput(Pray_Graves);

        }
        else
        {
            StoryOutput(Pray_Failed_Game);

        }

        return handled;
    }
    public bool DoSingGame(IFOrderSummary order)
    {
        bool handled = true;

        StoryOutput(Sing_Failed_Game);

        return handled;
    }
    public bool DoRememberGame(IFOrderSummary order)
    {
        bool handled = true;

        StoryOutput(Remember_Failed_Game);


        if( SC_Doubloon_Taken.Active == true )
        {
            StoryOutput(Remember_Curtz_01);

        }
        else if( ST_Curtz_Know_Parrot.Val > 0 )
        {
            StoryOutput(Remember_Curtz_02);
        }
        else if (ST_Curtz_Know_Cross.Val > 0 )
        {
            StoryOutput(Remember_Curtz_03);
        }

        if( ST_Alien_Know.Val > 0 )
        {
            StoryOutput(Remember_Alien_01);

        }
        if (ST_UFO_Know.Val > 0)
        {
            StoryOutput(Remember_UFO_01);

        }
        else if ( I01_Parachute.Location.Id == I00_Zerotank2.Id )
        {
            StoryOutput(Remember_UFO_02);

        }

        if( ST_Log_Read.Val > 0 )
        {
            StoryOutput(Remember_Madness_01);

        }

        return handled;
    }
    public bool Setup_Help(ID id)
    {
        return true;
    }

    IFDialog tIFD;
    IFDialog tIFD2;

    public bool HelpEntry( int startval, string? StartText, string? Headline, string? Clue, string? Spoiler, string? Solution, IFScore? ifs )
    {
        if (Headline != null && Clue != null )
        {

            tIFD.AddChoice(startval, StartText, startval + 1);

            tIFD2.StartChoice(startval + 1, Headline);
            tIFD2.AddChoice(startval + 10, Text_Clue, startval + 20, State.fix);
            tIFD2.AddChoice(startval + 11, Text_Spoiler, startval + 30, State.fix);
            tIFD2.AddChoice(startval + 12, Text_Solution, startval + 40, State.fix);
            tIFD2.AddChoice(startval + 13, Text_Final, HelpDial.main, State.fix);
            tIFD2.EndChoice();

            tIFD2.Add(startval + 20, Clue, startval + 1 );
            tIFD2.SetCallback(Calc_Clue);
            tIFD2.SetScoreToken(ifs);

            tIFD2.Add(startval + 30, Spoiler, startval + 1 );
            tIFD2.SetCallback(Calc_Spoiler);
            tIFD2.SetScoreToken(ifs);

            tIFD2.Add(startval + 40, Solution, startval + 1);
            tIFD2.SetCallback(Calc_Solution);
            tIFD2.SetScoreToken(ifs);

            tIFD2.End();
        }
        else if (Headline != null && Clue == null)
        {

            tIFD.AddChoice(startval, StartText, startval + 1);

            tIFD2.StartChoice(startval + 1, Headline);
            tIFD2.AddChoice(startval + 13, Text_Final2, HelpDial.main, State.fix);
            tIFD2.EndChoice();

            tIFD2.End();
        }
        else
        {
            tIFD.AddChoice(startval, StartText, HelpDial.main );

        }
        return true;
    }

    public bool HelpEntryItem(int startval, string? StartText, string? Headline, string? Clue, string? Spoiler, string? Solution, IFScore ifs)
    {
        if (Headline != null && Clue != null)
        {

            tIFD.AddChoice(startval, StartText, startval + 1);

            tIFD2.StartChoice(startval + 1, Headline);
            tIFD2.AddChoice(startval + 10, Text_Clue, startval + 20, State.fix);
            tIFD2.AddChoice(startval + 11, Text_Spoiler, startval + 30, State.fix);
            tIFD2.AddChoice(startval + 12, Text_Solution, startval + 40, State.fix);
            tIFD2.AddChoice(startval + 13, Text_Final, HelpDial.items, State.fix);
            tIFD2.EndChoice();

            tIFD2.Add(startval + 20, Clue, startval + 1);
            tIFD2.SetCallback(Calc_Clue);
            tIFD2.SetScoreToken(ifs);

            tIFD2.Add(startval + 30, Spoiler, startval + 1);
            tIFD2.SetCallback(Calc_Spoiler);
            tIFD2.SetScoreToken(ifs);

            tIFD2.Add(startval + 40, Solution, startval + 1);
            tIFD2.SetCallback(Calc_Solution);
            tIFD2.SetScoreToken(ifs);

            tIFD2.End();
        }
        else if (Headline != null && Clue == null)
        {

            tIFD.AddChoice(startval, StartText, startval + 1);

            tIFD2.StartChoice(startval + 1, Headline);
            tIFD2.AddChoice(startval + 13, Text_Final2, HelpDial.items, State.fix);
            tIFD2.EndChoice();

            tIFD2.End();
        }
        else
        {
            tIFD.AddChoice(startval, StartText, HelpDial.items);

        }
        return true;
    }

    public bool Calc_Clue(ID id)
    {
        IFScore ifs = IFDCurrent.FindIdScore(id);
        if( ifs != null && ifs.SpoilerState < Spoiler.Tipp && ifs.Active == false)
        {
            ifs.SpoilerState = Spoiler.Tipp;
        }
            

        return true;
    }
    public bool Calc_Spoiler(ID id)
    {
        IFScore ifs = IFDCurrent.FindIdScore(id);
        if (ifs != null && ifs.SpoilerState < Spoiler.Spoiler && ifs.Active == false)
        {
            ifs.SpoilerState = Spoiler.Spoiler;
        }


        return true;
    }
    public bool Calc_Solution(ID id)
    {
        IFScore ifs = IFDCurrent.FindIdScore(id);
        if (ifs != null && ifs.SpoilerState < Spoiler.Solution && ifs.Active == false)
        {
            ifs.SpoilerState = Spoiler.Solution;
        }


        return true;
    }
    public enum HelpDial
    {
        endpoint = 0,
        start = 100,
        main = 200,
        main_end = 300,
        main_fish = 400,
        main_island = 500,
        main_rope1 = 600,
        main_rope2 = 700,
        main_arrow_string = 800,
        main_arrow_string_bow = 900,
        main_bow = 1000,
        main_waterfall = 1100,
        main_hill = 1200,
        main_loc = 1300,
        main_bow_wall = 1400,
        main_anaconda = 1500,
        main_password = 1600,
        main_coconut = 1700,
        main_wall_panel = 1800,
        main_book_box = 1900,
        main_door = 2000,
        main_hat = 2100,
        main_lookout = 2200,
        main_pennant = 2300,
        main_console = 2400,
        main_tin_bowl = 2500,
        main_parotti_take = 2600,
        main_microspikes = 2700,
        main_bamboo = 2800,
        main_shed = 2900,
        main_jacket = 3000,
        main_i_jacket = 3100,
        main_i_lighter = 3200,
        main_i_plastic_skull = 3300,
        main_i_plastik_bucket = 3400,
        main_i_bucket= 3500,
        main_i_crowbar = 3600,
        main_i_hipflask = 3700,
        main_i_sack = 3800,
        main_i_sack_leaves = 3900,
        main_i_skull = 4000,
        main_i_trumpet = 4100,
        main_i_arrow = 4200,
        main_i_arrow_string = 4300,
        main_i_bow = 4400,
        main_locations = 4500,
        main_smartwatch = 4600,
        main_i_protein_bar = 4700,
        main_i_blaster = 4800,
        main_boat = 4900,
        main_ufo = 5000,
        main_fuel = 5100,
        main_way_treasure = 5200,
        main_valley = 5300,
        main_skeletons = 5400,
        main_sentence1 = 5500,
        main_sentence2 = 5600,
        main_sentence3 = 5700,
        main_sentence4 = 5800,
        main_treasure_sack = 5900,
        main_i_canister = 6000,
        main_ready = 6100,
        main_i_cling_film = 6200,
        main_i_clean_cling_film = 6300,
        main_i_tennis = 6400,
        main_i_paddle = 6500,
        main_i_mussel = 6600,
        main_i_beige_fabric = 6700,
        main_i_gray_fabric = 6800,
        main_i_long_fabric = 6900,
        main_i_long_rope = 7000,
        main_i_metal_bucket = 7100,
        main_i_string = 7200,
        main_i_winchline = 7300,
        main_i_xwinchline = 7400,
        main_i_rag = 7500,
        main_i_driftbottle = 7600,
        main_i_flashlight = 7700,
        main_i_treasure = 7800,
        main_i_algae = 7900,
        main_i_book = 8000,
        main_i_map = 8100,
        main_i_neopren = 8200,
        main_i_neopren_protected = 8300,
        main_grave = 8400,
        main_thick_book = 8500,
        items = 8600,
        items_start = 8700,
        items_end = 8800,

    }
    public bool Help_Dialog(IFDialog ifd, bool flag)
    {
        tIFD = ifd;
        tIFD2 = new( (ID)0, (ID)0, null, true);

        ifd.entryIx = (int)ParottiDial.start;

        ifd.CurrentId = (ID)(int)(HelpDial.start);
        ifd.Add(HelpDial.start, Dial_Help_Start, HelpDial.main);
        ifd.SetCallback(Setup_Help);

        ifd.StartChoice(HelpDial.main, Dial_Help_Start);

        // Phasen 

        if (Hero.Location.Id == L37_Game_Over.Id )
        {
            HelpEntry((int)HelpDial.main_island, Help_Game_Over, null, null, null, null, null);

        }
        // Ektoplasma erhalten, aber noch nicht abgeflogen
        else if ( I00_Canister.Location.Id != I00_Zerotank.Id)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Ready_For_Takeoff, null, null, null, null, null);

        }
        // Die Schatzerlaubnis erhalten, aber diesen noch nicht gegen das Ektoplasma eingetauscht
        else if ( ST_Treasure_Allowed.Val == 200 && I00_Canister.Location.Id == I00_Zerotank.Id )
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Ectoplasm, null, null, null, null, null);

        }
        // Mit den Skeletten gesprochen, aber noch nicht die Schatzerlaubnis
        else if ( SC_Chat_Skeletons.Active == true && ST_Treasure_Allowed.Val < 200)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Treasure_Access, Help_Island_Treasure_Access_Headline, Help_Island_Treasure_Access_Clue, Help_Island_Treasure_Access_Spoiler, Help_Island_Treasure_Access_Solution, null);


            HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc01_Parachute_Clue, Help_Loc01_Parachute_Spoiler, Help_Loc01_Parachute_Solution, null);

        }
        // Den Zugang zum Tal gefunden, aber noch keinen Gedichts-Auftrag bekommen
        else if ( L11_Jungle.LocationProp.North != (ID)0 && SC_Chat_Skeletons.Active == false && ST_Fuel_Empty.Val >= 3)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Poetry, null, null, null, null, null);

        }
        // Vom Schatz erfahren, aber noch nicht den Weg ins geheime Tal gefunden
        else if ( ST_Fuel_Empty.Val >= 3 && L11_Jungle.LocationProp.North == (ID)0 )
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Treasure, null, null, null, null, null);

        }
        // Vom leeren Tank erfahren, aber noch keinen Auftrag für den Schatz
        else if ( ST_Fuel_Empty.Val > 0 && ST_Fuel_Empty.Val < 3)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_UFO_Fuel, null, null, null, null, null);

        }
        // UFO an Land, aber noch nicht festgestellt, dass man tanken muss
        else if ( I07_UFO.Location.Id == L07_Beach_Ship.Id && ST_Fuel_Empty.Val == 0 )
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_UFO_Fuel_Empty, null, null, null, null, null);

        }
        // Ich hab das UFO schon gesehen, es aber noch nicht an Land gezogen
        else if (L31_Under_Water.LocationProp.Visited == true && I07_UFO.Location.Id != L07_Beach_Ship.Id)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_UFO_Shore, null, null, null, null, null);

        }
        // Ich kenne die Koordinaten, habe aber das UFO noch nicht entdeckt
        else if (ST_Ufo_Hint.Val > 0 && L31_Under_Water.LocationProp.Visited == false)
        {
            if( I00_Smartwatch.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_island, Help_Island_UFO, null, null, null, null, null);

            }
            else
            {
                HelpEntry((int)HelpDial.main_island, Help_Island_UFO2, null, null, null, null, null);

            }

        }
        // Ich weiß den Code, aber ich kenne noch nicht die Koordinaten
        else if (ST_Code_Console_Know.Val > 0 && ST_Ufo_Hint.Val == 0)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Coordinates, null, null, null, null, null);

        }
        // Geheimer Code für die Konsole
        else if (ST_Code_Console.Val > 0 && ST_Code_Console_Know.Val == 0)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Console, null, null, null, null, null);

        }
        // Obstacle: Impulsgeber
        else if (ST_Pulser_Know.Val >= 3 && I27_Door.IsClosed == true)
        {
            if( I00_Pulser.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_island, Help_Island_Pulser2, null, null, null, null, null);

            }
            else
            {
                HelpEntry((int)HelpDial.main_island, Help_Island_Pulser, null, null, null, null, null);

            }

        }
        // Obstacle: Passwort
        else if (ST_Door_Password_Try.Val > 0 && ST_Door_Password.Val < 2)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Password, null, null, null, null, null);

        }
        // Obstacle: Schiff
        else if (ST_Try_L07_Rope_Pulled.Val > 0 && SC_Ship_Entered.Active == false)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Ship, null, null, null, null, null);
        }
        // Obstacle: Höhlenerkundung
        else if (ST_Waterfall_Removed.Val > 0 && ST_Door_Password_Try.Val == 0)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Cave_Exploration, null, null, null, null, null);
        }
        // Obstacle: Wasserfall 
        else if (ST_Waterfall_Try.Val > 0 && ST_Waterfall_Removed.Val == 0)
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Waterfall, null, null, null, null, null);
        }
        // Startphase
        else
        {
            HelpEntry((int)HelpDial.main_island, Help_Island_Start, null, null, null, null, null);

        }


        // Location-Hilfe
        if (Hero.Location.Id == L01_Beach.Id)
        {
            if (I01_Parachute.Location.Id == L01_Beach.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc01_Parachute_Clue, Help_Loc01_Parachute_Spoiler, Help_Loc01_Parachute_Solution, null);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L02_Dunes.Id)
        {
            if (I00_Bamboo_Stick.Location.Id == L02_Dunes.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc02_Bamboo_Clue, Help_Loc02_Bamboo_Spoiler, Help_Loc02_Bamboo_Solution, SC_Bamboo_Stick);

            }
            else if (ST_Watch_Dunes.Val == 1)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc02_Dune_Clue, Help_Loc02_Dune_Spoiler, Help_Loc02_Dune_Solution, SC_Watch_Found);
            }

            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L03_Bay.Id)
        {
            if (I00_Dead_Fish.Location.Id == I03_Seaweed.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc03_Dead_Fish_Clue, Help_Loc03_Dead_Fish_Spoiler, Help_Loc03_Dead_Fish_Solution, SC_Fish_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L04_Stone_Path.Id)
        {
            if (ST_Waterfall_Try.Val == 0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc04_Waterfall_Clue, Help_Loc04_Waterfall_Spoiler, Help_Loc04_Waterfall_Solution, SC_Waterfall_Redirected);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L05_Stone_Path_Cave.Id)
        {
            if (I00_Book.Location.Id == I05_Book_Box.Id && I05_Book_Box.IsClosed == true && I00_Crowbar.Location.Id == I00_Zerotank.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc05_Bookbox_Clue, Help_Loc05_Bookbox_Spoiler, Help_Loc05_Bookbox_Solution, SC_Open_Box);

            }
            else if (I00_Book.Location.Id == I05_Book_Box.Id && I05_Book_Box.IsClosed == true)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc05_Bookbox_Clue, Help_Loc05_Bookbox_Spoiler, Help_Loc05_Bookbox_Solution3, SC_Open_Box);

            }
            else if (I00_Book.Location.Id == I05_Book_Box.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc05_Bookbox_Clue2, Help_Loc05_Bookbox_Spoiler2, Help_Loc05_Bookbox_Solution2, SC_Open_Box);

            }
            else if( I05_Green_Box.Location.Id != I00_Zerotank.Id  && I05_Green_Box.IsClosed == true )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc05_Greenbox_Clue, Help_Loc05_Greenbox_Spoiler, Help_Loc05_Greenbox_Solution, SC_Open_Box);

            }
            else if ( I05_Red_Box.Location.Id != I00_Zerotank.Id && I05_Red_Box.IsClosed == true )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc05_Redbox_Clue, Help_Loc05_Redbox_Spoiler, Help_Loc05_Redbox_Solution, SC_Racket_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }

        else if (Hero.Location.Id == L06_Cave.Id)
        {
            if (SC_String_untied.Active == false)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc06_String_Clue, Help_Loc06_String_Spoiler, Help_Loc06_String_Solution, SC_String_untied);
            }
            // An die Tür geklopft
            else if ( ST_Door_Password_Try.Val == 0 && I00_Dynamic_Ghostpirate.Location.Id != L06_Cave.Location.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc06_Door_Clue, Help_Loc06_Door_Spoiler, Help_Loc06_Door_Solution, SC_Password_Used);

            }
            // Das Windloch ist noch nicht verstopft
            else if ( I06_Big_Windhole.Location.Id == L06_Cave.Id && I00_Rag.Location.Id != I00_Zerotank.Id )
            {
                if(ST_Listen_Big_Windhole.Val == 0)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc06_Windhole_Clue, Help_Loc06_Windhole_Spoiler, Help_Loc06_Windhole_Solution, SC_Found_Sentence3);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc06_Windhole_Clue2, Help_Loc06_Windhole_Spoiler2, Help_Loc06_Windhole_Solution, SC_Found_Sentence3);

                }
            }

            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L07_Beach_Ship.Id)
        {
            if (SC_Rope_End_Pulled.Active == false || SC_Rope_End_Shot.Active == false)
            {
                if (I00_Arrow_Cord.Location.Id == Hero.Id && I00_Bow.Location.Id == Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Rope_End_Clue4, Help_Loc07_Rope_End_Spoiler4, Help_Loc07_Rope_End_Solution4, SC_Rope_End_Shot);

                }
                else if (I00_Arrow_Cord.Location.Id == Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Rope_End_Clue3, Help_Loc07_Rope_End_Spoiler3, Help_Loc07_Rope_End_Solution3, SC_Rope_End_Shot);

                }
                else if (I00_Arrow_Cord.Location.Id == L07_Beach_Ship.Id && ST_L07_Rope_Pulled.Val == 1)
                {
                    
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Rope_End_Clue5, Help_Loc07_Rope_End_Spoiler5, Help_Loc07_Rope_End_Solution5, SC_Rope_End_Shot);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Rope_End_Clue2, Help_Loc07_Rope_End_Spoiler2, Help_Loc07_Rope_End_Solution2, SC_Arrow_String);

                }
            }
            else if (SC_Rope_End_Shot.Active == true && SC_Rope_End_Pulled.Active == false)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Rope_End_Clue, Help_Loc07_Rope_End_Spoiler, Help_Loc07_Rope_End_Solution, SC_Rope_End_Pulled);

            }
            // UFO vor Ort, aber noch nicht geöffnet
            else if (I07_UFO.Location.Id == L07_Beach_Ship.Id && I07_UFO.IsClosed == true)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Ufo_Clue, Help_Loc07_Ufo_Spoiler, Help_Loc07_Ufo_Solution, SC_UFO_Opened);

            }
            // UFO vor Ort, geöffnet, aber noch nicht festgestellt, dass der Fuel alle ist
            else if (I07_UFO.Location.Id == L07_Beach_Ship.Id && I07_UFO.IsClosed == false && ST_Fuel_Empty.Val == 0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Display_Clue, Help_Loc07_Display_Spoiler, Help_Loc07_Display_Solution, null );

            }
            // UFO vor Ort, geöffnet, und die Taschenlampe liegt noch unter dem Sitz
            else if (I07_UFO.Location.Id == L07_Beach_Ship.Id && I07_UFO.IsClosed == false && I00_Flashlight.Location.Id == I07_Seat.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Flashlight_Clue, Help_Loc07_Flashlight_Spoiler, Help_Loc07_Flashlight_Solution, SC_Flashlight_Taken);

            }
            // Taschenlampe dabei und weg durch Dschungel noch nicht gefunden --> Schiffsrumpf anleuchten
            else if (I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North == (ID)0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc07_Bow_Clue, Help_Loc07_Bow_Spoiler, Help_Loc07_Bow_Solution, SC_Bush_Path_Found);
            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L08_Ship_Deck.Id)
        {
            if (ST_Pennant_Know.Val == 0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc08_Pennant_Clue, Help_Loc08_Pennant_Spoiler, Help_Loc08_Pennant_Solution, SC_Pennant_Received);

            }
            else if (I00_Sack.Location.Id == I08_Locker.Id && I08_Locker.IsClosed == true)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc08_Locker_Clue, Help_Loc08_Locker_Spoiler, Help_Loc08_Locker_Solution, SC_Sack_Taken);

            }
            else if (I08_Sail.Location.Id == L08_Ship_Deck.Id && I00_Mussel.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc08_Sail_Clue, Help_Loc08_Sail_Spoiler, Help_Loc08_Sail_Solution, SC_Sail_Strips );

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }

        }
        else if (Hero.Location.Id == L09_Ship_Below_Deck.Id)
        {
            // Kiste mit dickem Buch
            if( SC_Book_Opened.Active == false )
            {
                if (I09_Right_Box.IsClosed == true)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc09_Rightbox_Clue, Help_Loc09_Rightbox_Spoiler, Help_Loc09_Rightbox_Solution, SC_Book_Opened);
                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc09_Book_Clue, Help_Loc09_Book_Spoiler, Help_Loc09_Book_Solution, SC_Book_Opened);

                }
            }
            else if ( I00_Cling_Film.Location.Id == I00_Wrapped_Fruit_Mush.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc09_Film_Clue, Help_Loc09_Film_Spoiler, Help_Loc09_Film_Solution, SC_Clinge_Taken );

            }
            else if (I00_Drift_Bottle.Location.Id == I09_Tub.Id && ST_Tub_Filled.Val == 0)
            {
                if( I00_Plastic_Bucket.Location.Id != Hero.Id && I00_Plastic_Bucket_Water.Location.Id != Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc09_Tub_Clue, Help_Loc09_Tub_Spoiler, Help_Loc09_Tub_Solution2, SC_Drift_Bottle_Taken);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc09_Tub_Clue, Help_Loc09_Tub_Spoiler, Help_Loc09_Tub_Solution, SC_Drift_Bottle_Taken);

                }

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L10_Captains_Cabin.Id)
        {
            // Diary
            if (I00_Diary.Location.Id == I10_Hole.Id)
            {
                if (I10_Wall_Panel.Location.Id == I00_Zerotank.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc10_Panel_Clue, Help_Loc10_Panel_Spoiler, Help_Loc10_Panel_Solution, SC_Panel_Moved);

                }
                else if (I10_Wall_Panel.Location.Id != I00_Zerotank2.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc10_Panel_Clue2, Help_Loc10_Panel_Spoiler2, Help_Loc10_Panel_Solution2, SC_Panel_Moved);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc10_Panel_Clue3, Help_Loc10_Panel_Spoiler3, Help_Loc10_Panel_Solution3, SC_Diary_Taken);

                }
            }
            else if (I00_Protein_Bar.Location.Id == I10_Ledge.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc10_Protein_Clue, Help_Loc10_Protein_Spoiler, Help_Loc10_Protein_Solution, SC_Protein_Bar_Taken);
            }
            // Bench noch nicht zerschnitten?
            else if ( I00_Flashlight.Location.Id == Hero.Id && I10_Bench.Location.Id == L10_Captains_Cabin.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc10_Bench_Clue, Help_Loc10_Bench_Spoiler, Help_Loc10_Bench_Solution, SC_Treasure_Map_Taken);
            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L11_Jungle.Id)
        {
            if( I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North == (ID) 0 )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc11_Tree_Clue, Help_Loc11_Tree_Spoiler, Help_Loc11_Tree_Solution, SC_Bush_Path_Found );

            }
            // gehen nach ne, nw und s
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_LocJungle_Clue, Help_LocJungle_Spoiler, Help_LocJungle_Solution, null);

            }
        }
        else if (Hero.Location.Id == L12_Jungle.Id)
        {
            // Blätter verschoben
            if ( ST_Leaves_Removed.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc12_Leaves_Clue, Help_Loc12_Leaves_Spoiler, Help_Loc12_Leaves_Solution, SC_Treehouse_Found);

            }
            // Kokosnuss gefunden
            else if ( I00_Coconut.Location.Id == I12_Bushes.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc12_Coconut_Clue, Help_Loc12_Coconut_Spoiler, Help_Loc12_Coconut_Solution, SC_Coconut_Taken);

            }
            else if(SC_Snake_scared_away.Active == true && L24_Treehouse.LocationProp.Visited == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc12_Climb_Clue, Help_Loc12_Climb_Spoiler, Help_Loc12_Climb_Solution, SC_Treehouse_Entered);

            }
            else if (I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North == (ID)0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc11_Tree_Clue, Help_Loc11_Tree_Spoiler, Help_Loc11_Tree_Solution, SC_Bush_Path_Found);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L13_Jungle.Id)
        {
            if (I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North == (ID)0)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc11_Tree_Clue, Help_Loc11_Tree_Spoiler, Help_Loc11_Tree_Solution, SC_Bush_Path_Found);

            }
            // gehen nach ne, nw und s
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_LocJungle_Clue, Help_LocJungle_Spoiler, Help_LocJungle_Solution, null);

            }
        }
        else if (Hero.Location.Id == L14_Jungle_Clearing.Id)
        {
            if (I00_String.Location.Id == Hero.Id && I00_Smartwatch.Location.Id == I00_Zerotank3.Id && SC_Watch_Zombie.Active == true)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc14_String_Clue, Help_Loc14_String_Spoiler, Help_Loc14_String_Solution, SC_Attach_String_Palms );

            }
            else if (I00_Metal_Bucket_Slime.Location.Id == Hero.Id && I00_Smartwatch.Location.Id == I00_Big_Zombie.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc14_Metal_Bucket_Clue, Help_Loc14_Metal_Bucket_Spoiler, Help_Loc14_Metal_Bucket_Solution, SC_Pour_Goo_Grass);

            }
            else if (I00_Zombie_Arm.Location.Id == I14_Bushes.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc14_Bush_Clue, Help_Loc14_Bush_Spoiler, Help_Loc14_Bush_Solution, SC_Arm_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L15_Slope.Id)
        {
            // Birke
            if( I00_Golden_Trumpet.Location.Id == I15_Tree.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc15_Tree_Clue, Help_Loc15_Tree_Spoiler, Help_Loc15_Tree_Solution, SC_Trumpet_Taken);

            }
            // Laub
            else if ( I15_Leaf_Pile.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc15_Leaves_Clue, Help_Loc15_Leaves_Spoiler, Help_Loc15_Leaves_Solution, SC_Rake_Leaves);

            }
            // Laub da, aber nicht wegtransportiert
            else if (I15_Leaf_Pile.Location.Id != I00_Zerotank.Id)
            {
                if( I00_Sack.Location.Id == Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc15_Leaves_Sack_Clue, Help_Loc15_Leaves_Sack_Spoiler, Help_Loc15_Leaves_Sack_Solution, SC_Rake_Leaves);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc15_Leaves_Sack_Clue, Help_Loc15_Leaves_Sack_Spoiler2, Help_Loc15_Leaves_Sack_Solution2, SC_Rake_Leaves);

                }

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L16_Hill.Id)
        {
            // Mast: Pfeil
            if (I00_Arrow.Location.Id == I16_Mast.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc16_Arrow_Clue, Help_Loc16_Arrow_Spoiler, Help_Loc16_Arrow_Solution, SC_Arrow_Note_Pulled);
            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L17_River.Id)
        {
            HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
        }
        else if (Hero.Location.Id == L18_Outside_Pirates_Lair.Id)
        {
            // Hut finden
            if( I00_Hat.Location.Id == I18_Gravecross_Shabby.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc18_Hat_Clue, Help_Loc18_Hat_Spoiler, Help_Loc18_Hat_Solution, SC_Hat_Taken);

            }
            // Kiste finden
            else if( I18_Chest.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc18_Chest_Clue, Help_Loc18_Chest_Spoiler, Help_Loc18_Chest_Solution, SC_Chest_Found);

            }
            // Grabkreuz finden
            else if ( I18_Gravecross_Crooked.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc18_Gravecross_Clue, Help_Loc18_Gravecross_Spoiler, Help_Loc18_Gravecross_Solution, null);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L19_Inside_Pirates_Lair.Id)
        {
            // Brüllwürfel
            if (I00_Blaster_Box.Location.Id == I19_Pole.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc19_Blaster_Pole_Clue, Help_Loc19_Blaster_Pole_Spoiler, Help_Loc19_Blaster_Pole_Solution, SC_Blaster_Thrown);
            }
            // Schuppen versuchen zu öffnen
            else if ( ST_Shed_Blocked.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc19_Shed_Clue, Help_Loc19_Shed_Spoiler, Help_Loc19_Shed_Solution, SC_Rake_Taken);

            }
            else if ( I00_Mussel.Location.Id == Hero.Id && I19_Shade_Sail.Location.Id == L19_Inside_Pirates_Lair.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc19_Sunsail_Clue, Help_Loc19_Sunsail_Spoiler, Help_Loc19_Sunsail_Solution, SC_Sunsail_Strips);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if (Hero.Location.Id == L20_Lookout.Id)
        {
            HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
        }
        else if (Hero.Location.Id == L21_Boat_Shore.Id)
        {
              if (I00_Makeshift_Paddle.Location.Id == Hero.Id && L22_Boat_Sea.LocationProp.Visited == false)
            {
                if( ST_Ufo_Hint.Val >= 2 && I00_Smartwatch.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc21_Paddle_Clue, Help_Loc21_Paddle_Spoiler, Help_Loc21_Paddle_Solution, SC_Paddle_Boat);

                }
                else if( ST_Ufo_Hint.Val >= 2 && I00_Smartwatch.Location.Id != Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc21_Paddle_Clue2, Help_Loc21_Paddle_Spoiler2, Help_Loc21_Paddle_Solution2, SC_Paddle_Boat);

                }
                else 
                {
                    HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc21_Paddle_Clue3, Help_Loc21_Paddle_Spoiler3, Help_Loc21_Paddle_Solution3, SC_Paddle_Boat);

                }

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
            }
        }
        else if ( Hero.Location.Id == L22_Boat_Sea.Id )
        {
            if( L31_Under_Water.LocationProp.Visited == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc22_Jump_Clue, Help_Loc22_Jump_Spoiler, Help_Loc22_Jump_Solution, null);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L23_Shed.Id)
        {
            // Napf finden
            if( I00_Tin_Bowl.Location.Id == L23_Shed.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc23_Bowl_Clue, Help_Loc23_Bowl_Spoiler, Help_Loc23_Bowl_Solution, SC_Can_Taken);

            }
            // Bogen finden
            else if ( I00_Bow.Location.Id == L23_Shed.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc23_Bow_Clue, Help_Loc23_Bow_Spoiler, Help_Loc23_Bow_Solution, SC_Bow_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L24_Treehouse.Id)
        {
            // Brecheisen finden
            if( I00_Crowbar.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc24_Crowbar_Clue, Help_Loc24_Crowbar_Spoiler, Help_Loc24_Crowbar_Solution, SC_Crowbar_Taken);

            }
            // Mit Papageien reden
            else if ( SC_Parrot_Info.Active == false)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc24_Parrot_Clue, Help_Loc24_Parrot_Spoiler, Help_Loc24_Parrot_Solution, SC_Parrot_Info);

            }

            // Smartwatch finden
            else if ( I00_Smartwatch.Location.Id == I00_Monkey.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc24_Watch_Clue, Help_Loc24_Watch_Spoiler, Help_Loc24_Watch_Solution, SC_Watch_Thrown);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L26_Lair.Id)
        {
            // Eimer finden
            if( I00_Plastic_Bucket.Location.Id == I26_Cleaning_Cabinet.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc26_Bucket_Clue, Help_Loc26_Bucket_Spoiler, Help_Loc26_Bucket_Solution, SC_Bucket_Taken);


            }

            // Steintür
            else if ( I26_Stone_Door.IsClosed == true )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc26_Stonedoor_Clue, Help_Loc26_Stonedoor_Spoiler, Help_Loc26_Stonedoor_Solution, SC_Stone_Door);


            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L27_Shaft.Id)
        {
            // Tür
            if( I27_Door.IsClosed)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc27_Door_Clue, Help_Loc27_Door_Spoiler, Help_Loc27_Door_Solution, SC_Door_Open );

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L28_Alien_HQ.Id)
        {
            // Dublone gefunden
            if( SC_Doubloon_Taken.Active == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc28_Doubloon_Clue, Help_Loc28_Doubloon_Spoiler, Help_Loc28_Doubloon_Solution, SC_Doubloon_Taken);

            }

            // Konsole aktivieren
            else if( ST_Code_Console.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc28_Console_Clue, Help_Loc28_Console_Spoiler, Help_Loc28_Console_Solution, SC_Code_Entered );

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L30_Chamber.Id)
        {
            HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);
        }
        else if (Hero.Location.Id == L31_Under_Water.Id)
        {
            if (I00_Mussel.Location.Id == I00_Zerotank.Id)
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc31_Mussel_Clue, Help_Loc31_Mussel_Spoiler, Help_Loc31_Mussel_Solution, SC_Dig_Sand);
            }
            else if ( I00_Extended_Winch_Line_End.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc31_Line_Clue, Help_Loc31_Line_Spoiler, Help_Loc31_Line_Solution, SC_UFO_Attached);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if ( Hero.Location.Id == L32_Crevice.Id )
        {
            if( L33_Valley_River.LocationProp.Visited == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc32_Crevice_Clue, Help_Loc32_Crevice_Spoiler, Help_Loc32_Crevice_Solution, SC_Valley_Entered);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if( Hero.Location.Id == L33_Valley_River.Id )
        {
            if( I00_Neopren_Suit.Location.Id == I33_Rock.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc33_Neopren_Clue, Help_Loc33_Neopren_Spoiler, Help_Loc33_Neopren_Solution, SC_Suit_Taken);

            }
            else if ( I00_Algae.Location.Id == I33_River.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc33_Algae_Clue, Help_Loc33_Algae_Spoiler, Help_Loc33_Algae_Solution, SC_Algae_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L34_Valley_Stoneplate.Id)
        {
            if( SC_Chat_Skeletons.Active == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc34_Skeletons_Clue, Help_Loc34_Skeletons_Spoiler, Help_Loc34_Skeletons_Solution, SC_Chat_Skeletons);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, null, null, null, null, null);

            }
        }
        else if (Hero.Location.Id == L35_Valley_Geyser.Id)
        {
            if( SC_Return_From_Valley.Active == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc35_Geyser_Clue, Help_Loc35_Geyser_Spoiler, Help_Loc35_Geyser_Solution, SC_Return_From_Valley);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }
        else if (Hero.Location.Id == L36_Small_Hill.Id)
        {
            if( I00_Extended_Winch_Line.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc36_Extend_Clue, Help_Loc36_Extend_Spoiler, Help_Loc36_Extend_Solution, SC_Winchline_Extended);

            }
            else if(I00_Extended_Winch_Line.Location.Id == I00_Zerotank.Id && SC_UFO_Pulled.Active == false )
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline, Help_Loc36_UFO_Clue, Help_Loc36_UFO_Spoiler, Help_Loc36_UFO_Solution, SC_UFO_Pulled);

            }
            else
            {
                HelpEntry((int)HelpDial.main_loc, Help_Loc_Start, Help_Loc_Headline_Fail, Help_Loc_Clue, Help_Loc_Spoiler, Help_Loc_Solution, null);

            }
        }

        // Fisch in Dose
        if ( ST_Try_Take_Fish.Val == 1)
        {
            if( I00_Tin_Bowl.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_fish, Help_Fish_Start, Help_Fish_Headline, Help_Fish_Clue2, Help_Fish_Spoiler2, Help_Fish_Solution3, SC_Fish_Taken);
            }
        
            else if(ST_Brown_Bow_Know.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_fish, Help_Fish_Start, Help_Fish_Headline, Help_Fish_Clue, Help_Fish_Spoiler2, Help_Fish_Solution2, SC_Fish_Taken);

            }
            else
            { 
                HelpEntry((int)HelpDial.main_fish, Help_Fish_Start, Help_Fish_Headline, Help_Fish_Clue, Help_Fish_Spoiler, Help_Fish_Solution, SC_Fish_Taken);
            }
        }

        // Tauende mit Pfeil beschossen und mit der Schnur heruntergezogen
        if (ST_Try_L07_Rope_Pulled.Val == 1 && ST_L07_Rope_Pulled.Val == 0 )
        {
            HelpEntry((int)HelpDial.main_rope1, Help_Rope_Start, Help_Rope_Headline, Help_Rope_Clue, Help_Rope_Spoiler, Help_Rope_Solution, SC_Rope_End_Shot);
        }
        if (ST_Try_L07_Rope_Pulled.Val == 1 && ST_L07_Rope_Pulled.Val == 1 )
        {
            HelpEntry((int)HelpDial.main_rope2, Help_Rope2_Start, Help_Rope2_Headline, Help_Rope2_Clue, Help_Rope2_Spoiler, Help_Rope2_Solution, SC_Ship_Entered);
        }
        if (ST_Try_L07_Rope_Pulled.Val == 1 && ST_L07_Rope_Pulled.Val == 2 && SC_Ship_Entered.Active == false)
        {
            HelpEntry((int)HelpDial.main_rope1, Help_Rope3_Start, null, null, null, null, null );
        }
        if( SC_Rope_End_Shot.Active == false && SC_Rope_End_Shot.SpoilerState >= Spoiler.Spoiler && SC_Arrow_String.Active == false && I00_Bow.Location.Id == I23_Wall.Id )
        {
            HelpEntry((int)HelpDial.main_arrow_string_bow, Help_ASB_Start, Help_ASB_Headline, Help_ASB_Clue, Help_ASB_Spoiler, Help_ASB_Solution, SC_Arrow_String);

        }
        if (SC_Rope_End_Shot.Active == false && SC_Rope_End_Shot.SpoilerState >= Spoiler.Spoiler && SC_Arrow_String.Active == true && I00_Bow.Location.Id == I23_Wall.Id)
        {
            HelpEntry((int)HelpDial.main_bow, Help_Bow_Start, Help_Bow_Headline, Help_Bow_Clue, Help_Bow_Spoiler, Help_Bow_Solution, SC_Bow_Taken);

        }
        if (SC_Rope_End_Shot.Active == false && SC_Rope_End_Shot.SpoilerState >= Spoiler.Spoiler && SC_Arrow_String.Active == false && I00_Bow.Location.Id != I23_Wall.Id)
        {
            HelpEntry((int)HelpDial.main_arrow_string, Help_AS_Start, Help_AS_Headline, Help_AS_Clue, Help_AS_Spoiler, Help_AS_Solution, SC_Arrow_String);

        }


        // Wasserfall blockiert
        if( ST_Waterfall_Try.Val == 1 && ST_Waterfall_Removed.Val == 0 )
        {
            if(I00_Crowbar.Location.Id != I00_Zerotank.Id && false && ST_Mountain_Visited.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler2, Help_Waterfall_Solution3, SC_Waterfall_Redirected);

            }
            else if (I00_Crowbar.Location.Id == I00_Zerotank.Id && ST_Sluice_Gate_Try.Val == 1 )
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue2, Help_Waterfall_Spoiler3, Help_Waterfall_Solution4, SC_Waterfall_Redirected);

            }
            else if (I00_Crowbar.Location.Id == I00_Zerotank.Id  && ST_Mountain_Visited.Val == 1 )
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler, Help_Waterfall_Solution2, SC_Waterfall_Redirected);

            }
            else if (I00_Crowbar.Location.Id == I00_Zerotank.Id && ST_Mountain_Visited.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler2, Help_Waterfall_Solution6, SC_Waterfall_Redirected);

            }
            else if (I00_Crowbar.Location.Id != I00_Zerotank.Id &&  ST_Mountain_Visited.Val == 1)
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler, Help_Waterfall_Solution, SC_Waterfall_Redirected);

            }
            else if (I00_Crowbar.Location.Id != I00_Zerotank.Id && ST_Mountain_Visited.Val == 0)
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler5, Help_Waterfall_Solution5, SC_Waterfall_Redirected);

            }
            else
            {
                HelpEntry((int)HelpDial.main_waterfall, Help_Waterfall_Start, Help_Waterfall_Headline, Help_Waterfall_Clue, Help_Waterfall_Spoiler, Help_Waterfall_Solution, SC_Waterfall_Redirected);
            }

        }

        // Hang hochgeklettert
        if (ST_Climb_Slope_Try.Val == 1 && SC_Climb_Slope.Active == false )
        {
            // Noch nicht mal die Kiste entdeckt?
            if( I18_Chest.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_hill, Help_Hill_Start, Help_Hill_Headline, Help_Hill_Clue, Help_Hill_Spoiler3, Help_Hill_Solution3, SC_Climb_Slope);

            }
            // Grödel noch nicht gefunden
            else if (I00_Microspikes.Location.Id != Hero.Id)
            {
                HelpEntry((int)HelpDial.main_hill, Help_Hill_Start, Help_Hill_Headline, Help_Hill_Clue, Help_Hill_Spoiler2, Help_Hill_Solution2, SC_Climb_Slope);

            }
            // ... eigentlich alles da.
            else
            {
                HelpEntry((int)HelpDial.main_hill, Help_Hill_Start, Help_Hill_Headline, Help_Hill_Clue, Help_Hill_Spoiler, Help_Hill_Solution, SC_Climb_Slope);

            }
        }

        // Bogen nehmen
        if(ST_Try_Take_Bow.Val == 1 && SC_Bow_Taken.Active == false )
        {
            if (ST_Brown_Bow_Know.Val > 0 && I00_Book.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue3, Help_Bow_Wall_Spoiler3, Help_Bow_Wall_Solution3, SC_Bow_Taken);
            }
            else if (ST_Try_Take_Bow.Val > 0 && I00_Book.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue4, Help_Bow_Wall_Spoiler4, Help_Bow_Wall_Solution3, SC_Bow_Taken);
            }
            else if (ST_Brown_Bow_Know.Val > 0)
            {
                HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue2, Help_Bow_Wall_Spoiler2, Help_Bow_Wall_Solution2, SC_Bow_Taken);
            }
            else if (I00_Book.Location.Id == I00_Zerotank2.Id && SC_Bow_Taken.Active == false )
            {
                HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue5, Help_Bow_Wall_Spoiler5, Help_Bow_Wall_Solution4, SC_Bow_Taken);
            }
            else
            {
                if( I00_Book.Location.Id != Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue, Help_Bow_Wall_Spoiler, Help_Bow_Wall_Solution, SC_Bow_Taken);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_bow_wall, Help_Bow_Wall_Start, Help_Bow_Wall_Headline, Help_Bow_Wall_Clue, Help_Bow_Wall_Spoiler, Help_Bow_Wall_Solution, SC_Bow_Taken);

                }

            }
        }

        // Zum Baumhaus hochklettern
        if (I12_Anaconda.Location.Id == L12_Jungle.Id)
        {
            if( I00_Tin_Bowl.Location.Id == L23_Shed.Id)
            {
                HelpEntry((int)HelpDial.main_anaconda, Help_Anaconda_Start, Help_Anaconda_Headline, Help_Anaconda_Clue, Help_Anaconda_Spoiler, Help_Anaconda_Solution3, SC_Treehouse_Entered);
            }
            else if ( I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id)
            {
                HelpEntry((int)HelpDial.main_anaconda, Help_Anaconda_Start, Help_Anaconda_Headline, Help_Anaconda_Clue, Help_Anaconda_Spoiler, Help_Anaconda_Solution2, SC_Treehouse_Entered);
            }
            else
            {
                HelpEntry((int)HelpDial.main_anaconda, Help_Anaconda_Start, Help_Anaconda_Headline, Help_Anaconda_Clue, Help_Anaconda_Spoiler, Help_Anaconda_Solution, SC_Treehouse_Entered);
            }
        }

        // Jacke nicht bekommen
        if( ST_Merch_Mania.Val > 0 && I00_Jacket.Location.Id == I00_Small_Zombie.Id )
        {
            // Noch nicht lösbar, weil der Schädel noch nicht angeschwemmt wurde
            if( I05_Green_Box.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_jacket, Help_Jacket_Start, Help_Jacket_Headline, Help_Jacket_Clue, Help_Jacket_Spoiler, Help_Jacket_Solution, SC_Jacket_Received);

            }
            // liegt in der Kiste und muss nur genommen werden
            else if( I00_Plastic_Skull.Location.Id == I05_Green_Box.Id )
            {
                HelpEntry((int)HelpDial.main_jacket, Help_Jacket_Start, Help_Jacket_Headline, Help_Jacket_Clue2, Help_Jacket_Spoiler2, Help_Jacket_Solution2, SC_Jacket_Received);


            }
            // Dabei, aber noch nicht aufgeladen
            else if ( ST_Skull_Loaded.Val == 0)
            {
                HelpEntry((int)HelpDial.main_jacket, Help_Jacket_Start, Help_Jacket_Headline, Help_Jacket_Clue2, Help_Jacket_Spoiler2, Help_Jacket_Solution4, SC_Jacket_Received);


            }
            // Hat man dabei und muss nur abgegeben werden
            else
            {
                HelpEntry((int)HelpDial.main_jacket, Help_Jacket_Start, Help_Jacket_Headline, Help_Jacket_Clue3, Help_Jacket_Spoiler3, Help_Jacket_Solution3, SC_Jacket_Received);

            }
        }

        // Passwort für die Tür

        if( ST_Door_Password.Val == 1)
        {
            HelpEntry((int)HelpDial.main_password, Help_Password_Use, null, null, null, null, null);

        }
        else if (ST_Door_Password_Try.Val > 0 && ST_Door_Password.Val == 0)
        {
            if( ST_Parrot_Talk.Val == 0 )
            {
                HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue5, Help_Password_Spoiler5, Help_Password_Solution5, SC_Password_Used);

            }
            else if( ST_Parrot_Talk.Val == 1 )
            {
                if (I00_Diary.Location.Id == I10_Hole.Id)
                {
                    if (L10_Captains_Cabin.LocationProp.Visited == true)
                    {
                        HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue4, Help_Password_Spoiler4, Help_Password_Solution4, SC_Password_Used);
                    }
                    else
                    {
                        HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue4, Help_Password_Spoiler4, Help_Password_Solution6, SC_Password_Used);

                    }
                }
                else
                {
                    HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue4, Help_Password_Spoiler4a, Help_Password_Solution4a, SC_Password_Used);

                }
            }
            else if (ST_Word1.Val == 0 && I00_Coconut.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue3, Help_Password_Spoiler3, Help_Password_Solution3, SC_Password_Used);

            }
            else if (ST_Word2.Val == 0 && I00_Golden_Trumpet.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue2, Help_Password_Spoiler2, Help_Password_Solution2, SC_Password_Used);

            }
            // Alles vorhanden, nur noch nicht angewendet
            else
            {
                HelpEntry((int)HelpDial.main_password, Help_Password_Start, Help_Password_Headline, Help_Password_Clue, Help_Password_Spoiler, Help_Password_Solution, SC_Password_Used);
            }
        }

        // Die Smartwatch des Affen angeschmachtet, der Affe hat sie aber noch nicht rausgerückt
        if( ST_Watch_Desire.Val > 0 && I00_Smartwatch.Location.Id == I00_Monkey.Id )
        {
            // case 1: Tekkno Musik läuft, Riegel ist verabreicht --> los gehts!
            if( ST_Tekkno_Shelf_Active.Val == 1 && SC_Protein_Bar_Given.Active == true )
            {
                HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue, Help_Smartwatch_Spoiler, Help_Smartwatch_Solution, SC_Watch_Thrown);

            }
            // case 2: Tekkno läuft, aber noch kein Proteinriegel
            else if (ST_Tekkno_Shelf_Active.Val == 1 && SC_Protein_Bar_Given.Active == false )
            {
                if( I00_Protein_Bar.Location.Id == I10_Ledge.Id && L10_Captains_Cabin.LocationProp.Visited == true )
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler2, Help_Smartwatch_Solution2, SC_Watch_Thrown);

                }
                else if (I00_Protein_Bar.Location.Id == I10_Ledge.Id && L10_Captains_Cabin.LocationProp.Visited == false )
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler2, Help_Smartwatch_Solution3, SC_Watch_Thrown);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler, Help_Smartwatch_Solution4, SC_Watch_Thrown);

                }
            }
            // case 3: Tekkno läuft nicht, aber Proteinriegel
            else if (ST_Tekkno_Shelf_Active.Val == 0 && SC_Protein_Bar_Given.Active == true)
            {
                if( I00_Blaster_Box.Location.Id == I19_Pole.Id && L19_Inside_Pirates_Lair.LocationProp.Visited == true )
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler2, Help_Smartwatch_Solution5, SC_Watch_Thrown);

                }
                else if (I00_Blaster_Box.Location.Id == I19_Pole.Id && L19_Inside_Pirates_Lair.LocationProp.Visited == false )
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler2, Help_Smartwatch_Solution6, SC_Watch_Thrown);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue2, Help_Smartwatch_Spoiler, Help_Smartwatch_Solution7, SC_Watch_Thrown);

                }
            }
            // case 4: Sowohl Tekkno als auch Proteinriegel fehlen
            else
            {
                HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start, Help_Smartwatch_Headline, Help_Smartwatch_Clue, Help_Smartwatch_Spoiler2, Help_Smartwatch_Solution8, SC_Watch_Thrown);

            }
        }
        // Watch liegt vergraben in den Dünen
        else if (ST_Watch_Desire.Val > 0 && I00_Smartwatch.Location.Id == I00_Zerotank3.Id && ST_Watch_Dunes.Val == 1 )
        {
            HelpEntry((int)HelpDial.main_smartwatch, Help_Smartwatch_Start9, Help_Smartwatch_Headline9, Help_Smartwatch_Clue9, Help_Smartwatch_Spoiler9, Help_Smartwatch_Solution9, SC_Watch_Found);

        }

        // Zerkratztes Wandpanel in der Kapitänskajüte entdeckt, es aber nicht weggeschoben
        if ( I10_Wall_Panel.Location.Id == L10_Captains_Cabin.Id )
        {
            HelpEntry((int)HelpDial.main_wall_panel, Help_Wall_Panel_Start, Help_Wall_Panel_Headline, Help_Wall_Panel_Clue, Help_Wall_Panel_Spoiler, Help_Wall_Panel_Solution, SC_Panel_Moved);

        }

        // Metallei wird benötigt, aber wurde noch nicht benutzt
        if(ST_Pulser_Know.Val > 0 && ST_Round_Door_Dialog.Val > 0 && I27_Door.IsClosed == true )
        {
            
            if ( ST_Pulser_Know.Val == 13 )
            {
                HelpEntry((int)HelpDial.main_door, Help_Door_Start, Help_Door_Headline, Help_Door_Clue, Help_Door_Spoiler2, Help_Door_Solution2, SC_Door_Open);

            }
            else if (ST_Climb_Lookout_Try.Val > 0)
            {
                HelpEntry((int)HelpDial.main_door, Help_Door_Start, Help_Door_Headline, Help_Door_Clue, Help_Door_Spoiler3, Help_Door_Solution3, SC_Door_Open);

            }
            else
            {
                HelpEntry((int)HelpDial.main_door, Help_Door_Start, Help_Door_Headline, Help_Door_Clue, Help_Door_Spoiler, Help_Door_Solution, SC_Door_Open);
            }

        }

        // Metallei wird benötigt, aber wurde noch nicht benutzt
        if (ST_Shed_Blocked.Val > 0 && I19_Garden_Shed.IsClosed == true && I00_Rake.Location.Id == I19_Garden_Shed.Id )
        {
            if (I00_Big_Zombie.Location.Id != L19_Inside_Pirates_Lair.Id )
            {
                HelpEntry((int)HelpDial.main_shed, Help_Shed_Start, Help_Shed_Headline, Help_Shed_Clue, Help_Shed_Spoiler2, Help_Shed_Solution, SC_Rake_Taken);

            }
            else if (I00_Big_Zombie.Location.Id == L19_Inside_Pirates_Lair.Id && I00_Smartwatch.Location.Id == I00_Monkey.Id )
            {
                HelpEntry((int)HelpDial.main_shed, Help_Shed_Start, Help_Shed_Headline, Help_Shed_Clue2, Help_Shed_Spoiler2, Help_Shed_Solution2, SC_Rake_Taken);

            }
            else
            {
                HelpEntry((int)HelpDial.main_shed, Help_Shed_Start, Help_Shed_Headline, Help_Shed_Clue2, Help_Shed_Spoiler2, Help_Shed_Solution3, SC_Rake_Taken);
            }

        }


        if (L16_Hill.LocationProp.Visited == true && SC_Lookout_Entered.Active == false)
        {
            if (I16_Wet_Leaf_Litter.Location.Id == L16_Hill.Id)
            {
                HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue12, Help_Lookout_Spoiler12, Help_Lookout_Solution12, SC_Lookout_Entered);
            }
            else if (I16_Burning_Leaf_Litter.Location.Id == L16_Hill.Id)
            {
                if (I00_Plastic_Bucket_Water.Location.Id == Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue10, Help_Lookout_Spoiler11, Help_Lookout_Solution11, SC_Leaf_Extinguished);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue10, Help_Lookout_Spoiler10, Help_Lookout_Solution10, SC_Leaf_Extinguished);
                }
            }
            else if (I16_Rum_Soaked_Leaf_Litter.Location.Id == L16_Hill.Id)
            {
                if (I00_Lighter.Location.Id == Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue8, Help_Lookout_Spoiler9, Help_Lookout_Solution9, SC_Leaves_Burning);
                }
                else
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue8, Help_Lookout_Spoiler8, Help_Lookout_Solution8, SC_Leaves_Burning);
                }
            }
            else if (I16_Leaf_Litter.Location.Id == L16_Hill.Id)
            {
                if( I00_Hip_Flask.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue6a, Help_Lookout_Spoiler6a, Help_Lookout_Solution6a, SC_Leaves_Burning);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue6, Help_Lookout_Spoiler6, Help_Lookout_Solution6, SC_Leaves_Burning);

                }
            }
            else if ( ( ST_Pulser_Know.Val == 2 || ST_Pulser_Know.Val == 13) && I00_Sack_With_Foliage.Location.Id == Hero.Id && I00_Lighter.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue, Help_Lookout_Spoiler5, Help_Lookout_Solution5, SC_Lookout_Entered);
            }
            else if ((ST_Pulser_Know.Val == 2 || ST_Pulser_Know.Val == 13) && I00_Sack.Location.Id == Hero.Id && I16_Leaf_Litter.Location.Id == I00_Zerotank.Id && I00_Rake.Location.Id == Hero.Id && I00_Lighter.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue2, Help_Lookout_Spoiler4, Help_Lookout_Solution4, SC_Lookout_Entered);
            }
            else if ((ST_Pulser_Know.Val == 2 || ST_Pulser_Know.Val == 13) && I00_Sack.Location.Id == Hero.Id && I16_Leaf_Litter.Location.Id == I00_Zerotank.Id)
            {
                HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue2, Help_Lookout_Spoiler3, Help_Lookout_Solution3, SC_Lookout_Entered);
            }
            else if ( ST_Pulser_Know.Val == 2 || ST_Pulser_Know.Val == 13)
            {
                if(I00_Sack_With_Foliage.Location.Id != Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue2, Help_Lookout_Spoiler2, Help_Lookout_Solution2, SC_Lookout_Entered);

                }
                else
                {
                    HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue, Help_Lookout_Spoiler2, Help_Lookout_Solution2, SC_Lookout_Entered);

                }
            }
            else
            {
                HelpEntry((int)HelpDial.main_lookout, Help_Lookout_Start, Help_Lookout_Headline, Help_Lookout_Clue, Help_Lookout_Spoiler, Help_Lookout_Solution, SC_Lookout_Entered);
            }
        }


        // Code wird benötigt
        if ( ST_Code_Console_Know.Val > 0 && SC_Code_Entered.Active == false )
        {
            HelpEntry((int)HelpDial.main_console, Help_I_Console_Start, null, null, null, null, null );
        }
        if ( ST_Code_Console.Val > 0 && ST_Code_Console_Know.Val == 0 )
        {
            // Man hat den Wimpel schon, aber noch nicht gelesen
            if (I00_Pennant.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_pennant, Help_I_Pennant_Start, Help_I_Pennant_Headline, Help_I_Pennant_Clue5, Help_I_Pennant_Spoiler5, Help_I_Pennant_Solution5, SC_Code_Received);

            }
            // Man hat den Papagei und weiß vom Geburtstag
            else if ( I00_Parotti.Location.Id == Hero.Id && ST_Code_Console.Val > 1)
            {
                HelpEntry((int)HelpDial.main_pennant, Help_I_Pennant_Start, Help_I_Pennant_Headline, Help_I_Pennant_Clue4, Help_I_Pennant_Spoiler4, Help_I_Pennant_Solution4, SC_Code_Received);

            }
            // Man hat den Papagei, aber weiß nichts vom Geburtstag
            else if (I00_Parotti.Location.Id == Hero.Id && ST_Code_Console.Val <= 1)
            {
                HelpEntry((int)HelpDial.main_pennant, Help_I_Pennant_Start, Help_I_Pennant_Headline, Help_I_Pennant_Clue3, Help_I_Pennant_Spoiler3, Help_I_Pennant_Solution3, SC_Code_Received);

            }
            // Man weiß zumindest von Geburtstag
            else if ( ST_Code_Console.Val > 1 )
            {
                HelpEntry((int)HelpDial.main_pennant, Help_I_Pennant_Start, Help_I_Pennant_Headline, Help_I_Pennant_Clue2, Help_I_Pennant_Spoiler2, Help_I_Pennant_Solution2, SC_Code_Received);

            }
            else
            {
                HelpEntry((int)HelpDial.main_pennant, Help_I_Pennant_Start, Help_I_Pennant_Headline, Help_I_Pennant_Clue, Help_I_Pennant_Spoiler, Help_I_Pennant_Solution, SC_Doubloon_Taken);

            }
        }

        // wie kann man den Papageien auf die Schulter bekommen?
        if( SC_Parotti_Friends.Active == false && ST_Parotti_Try_Take.Val > 0 )
        {
            if( I00_Hat.Location.Id == Hero.Id && I00_Jacket.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue, Help_I_Parotti_Take_Spoiler4, Help_I_Parotti_Take_Solution4, SC_Parotti_Friends);

            }
            else if (I00_Hat.Location.Id == Hero.Id && I00_Jacket.Location.Id != Hero.Id)
            {
                HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue2, Help_I_Parotti_Take_Spoiler2, Help_I_Parotti_Take_Solution2, SC_Parotti_Friends);

            }
            else if (I00_Hat.Location.Id != Hero.Id && I00_Jacket.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue2, Help_I_Parotti_Take_Spoiler3, Help_I_Parotti_Take_Solution3, SC_Parotti_Friends);

            }
            else
            {
                if (L19_Inside_Pirates_Lair.GetLocation().Visited == true && L18_Outside_Pirates_Lair.GetLocation().Visited == true && I00_Jacket.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue3, Help_I_Parotti_Take_Spoiler, Help_I_Parotti_Take_Solution, SC_Parotti_Friends);

                }
                else if (L19_Inside_Pirates_Lair.GetLocation().Visited == true && L18_Outside_Pirates_Lair.GetLocation().Visited == true)
                {
                    HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue3, Help_I_Parotti_Take_Spoiler, Help_I_Parotti_Take_Solution7, SC_Parotti_Friends);

                }
                else if (L19_Inside_Pirates_Lair.GetLocation().Visited == false  && L18_Outside_Pirates_Lair.GetLocation().Visited == true)
                {
                    HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue3, Help_I_Parotti_Take_Spoiler, Help_I_Parotti_Take_Solution5, SC_Parotti_Friends);

                }
                else if (L19_Inside_Pirates_Lair.GetLocation().Visited == false && L18_Outside_Pirates_Lair.GetLocation().Visited == false )
                {
                    HelpEntry((int)HelpDial.main_parotti_take, Help_I_Parotti_Take_Start, Help_I_Parotti_Take_Headline, Help_I_Parotti_Take_Clue3, Help_I_Parotti_Take_Spoiler, Help_I_Parotti_Take_Solution6, SC_Parotti_Friends);

                }


            }
        }
        // Boot benutzen
        if(L21_Boat_Shore.LocationProp.Visited == true && L22_Boat_Sea.LocationProp.Visited == false )
        {
            // Das Paddle ist vorhanden
            if( I00_Makeshift_Paddle.Location.Id != I00_Zerotank.Id )
            {
                // ... auch die Koordinaten sind bekannt
                if( ST_Ufo_Hint.Val == 2 )
                {
                    // ... die Uhr ist ordnungsgemäß angezogen: Dann muss man eigentlich nur noch losrudern
                    if( I00_Smartwatch.Location.Id == Hero.Id && I00_Smartwatch.IsDressed)
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue, Help_Boat_Spoiler, Help_Boat_Solution, SC_Paddle_Boat );

                    }
                    // ... die Uhr müsste noch angezogen werden, dann kann's losgehen
                    else if(I00_Smartwatch.Location.Id == Hero.Id && I00_Smartwatch.IsDressed == false )
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue, Help_Boat_Spoiler2, Help_Boat_Solution2, SC_Paddle_Boat);

                    }
                    // ... die Uhr hängt dem Zombie am Arm
                    else if( I00_Smartwatch.Location.Id == I00_Big_Zombie.Id )
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue3, Help_Boat_Spoiler3, Help_Boat_Solution3, SC_Paddle_Boat);
                    }
                    // ... die Uhr hängt dem Zombie am Arm (aber der Arm hängt nicht mehr am Zombie)
                    else if (I00_Smartwatch.Location.Id == I00_Zombie_Arm.Id)
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue3, Help_Boat_Spoiler3, Help_Boat_Solution4, SC_Paddle_Boat);

                    }
                    // ... die Uhr liegt irgendwo, ist aber zugänglich
                    else
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue3, Help_Boat_Spoiler3, Help_Boat_Solution5, SC_Paddle_Boat);

                    }
                }
                // ... hier aber nicht
                else
                {
                    if( L28_Alien_HQ.LocationProp.Visited == true )
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue6, Help_Boat_Spoiler6, Help_Boat_Solution6, SC_Paddle_Boat);
                    }
                    else
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue6, Help_Boat_Spoiler6a, Help_Boat_Solution6, SC_Paddle_Boat);

                    }

                }
            }
            // auf das Fehlen des Paddels wird hingewiesen
            else
            {
                // ... immerhin hat man alle Zutaten, um selbst ein Paddel zu bauen
                if( I00_Tennis_Rackets.Location.Id == Hero.Id && I00_Cling_Film.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue7, Help_Boat_Spoiler7, Help_Boat_Solution7, SC_Paddle_Built);

                }
                // ... hier fehlt das Tennis-Racket
                else if( I00_Tennis_Rackets.Location.Id != Hero.Id)
                {
                    if( I05_Red_Box.Location.Id == L05_Stone_Path_Cave.Id )
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue8, Help_Boat_Spoiler8, Help_Boat_Solution8, SC_Paddle_Built);


                    }
                    else
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue12, Help_Boat_Spoiler12, Help_Boat_Solution12, SC_Paddle_Built);

                    }

                }
                // ... hier die Folie
                else
                {
                    if (I00_Clean_Cling_Film.Location.Id == Hero.Id)
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue8, Help_Boat_Spoiler9, Help_Boat_Solution9, SC_Paddle_Built);
                    }
                    else if (I00_Cling_Film.Location.Id == Hero.Id)
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue8, Help_Boat_Spoiler9, Help_Boat_Solution10, SC_Paddle_Built);

                    }
                    else
                    {
                        HelpEntry((int)HelpDial.main_boat, Help_Boat_Start, Help_Boat_Headline, Help_Boat_Clue8, Help_Boat_Spoiler9, Help_Boat_Solution11, SC_Paddle_Built);

                    }
                }
            }
        }

        // UFO an Land ziehen
        if (L31_Under_Water.LocationProp.Visited && I07_UFO.Location.Id != L07_Beach_Ship.Id )
        {
            // Winch Line noch nicht verlängert?
            if( I00_Extended_Winch_Line.Location.Id == I00_Zerotank.Id )
            {
                // Sonnensegel noch nicht zerschnitten?
                if( I00_Beige_Fabric_Strips.Location.Id == I00_Zerotank.Id )
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue, Help_UFO_Spoiler, Help_UFO_Solution, SC_Sunsail_Strips);

                }
                // Segel noch nicht zerschnitten
                else if ( I00_Gray_Fabric_Strips.Location.Id == I00_Zerotank.Id )
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue, Help_UFO_Spoiler2, Help_UFO_Solution2, SC_Sail_Strips);

                }
                // Seile noch nicht verknotet
                else if ( I00_Beige_Fabric_Strips.Location.Id != I00_Zerotank.Id && I00_Gray_Fabric_Strips.Location.Id != I00_Zerotank.Id && I00_Long_Fabric_Strips.Location.Id == I00_Zerotank.Id )
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue, Help_UFO_Spoiler3, Help_UFO_Solution3, SC_Strips_Tied);

                }
                // Seil noch nicht gedreht
                else if ( I00_Long_Fabric_Strips.Location.Id != I00_Zerotank.Id && I00_Long_Rope.Location.Id == I00_Zerotank.Id )
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue4, Help_UFO_Spoiler4, Help_UFO_Solution4, SC_Strips_Rope);

                }
                // Seil schon mit Windenleine verknotet
                else if ( I00_Extended_Winch_Line_End.Location.Id != I00_Zerotank.Id && SC_UFO_Attached.Active == false )
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue6, Help_UFO_Spoiler6, Help_UFO_Solution6, SC_Winchline_Extended);

                }
                // Seil gedreht
                else if ( I00_Long_Rope.Location.Id != I00_Zerotank.Id)
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue4, Help_UFO_Spoiler5, Help_UFO_Solution5, SC_Winchline_Extended);

                }
                // Hier bleibt nur der Fall übrig: Man hat noch nichts zum Verknoten
                else
                {
                    HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue8, Help_UFO_Spoiler8, Help_UFO_Solution8, SC_Winchline_Extended);

                }
            }
            // Ufo wurde noch nicht verknotet
            else if (SC_UFO_Attached.Active == false )
            {
                HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue6, Help_UFO_Spoiler6, Help_UFO_Solution6, SC_UFO_Attached);

            }
            // Hier hat man ein UFO, das vertäut ist. Da gibts nicht mehr viel rumzuraten
            else
            {
                HelpEntry((int)HelpDial.main_ufo, Help_UFO_Start, Help_UFO_Headline, Help_UFO_Clue7, Help_UFO_Spoiler7, Help_UFO_Solution7, SC_UFO_Pulled);

            }
        }

        // Es fehlt noch Treibstoff
        if(ST_Fuel_Empty.Val == 1 )
        {
            HelpEntry((int)HelpDial.main_fuel, Help_Fuel_Start, Help_Fuel_Headline, Help_Fuel_Clue, Help_Fuel_Spoiler, Help_Fuel_Solution, null);

        }

        // Wie finde ich den Weg zum Schatz?
        if( ST_Fuel_Empty.Val == 3 && L32_Crevice.LocationProp.Visited == false )
        {
            // Ich habe den Weg gefunden und die Karte: Kann eigentlich losgehen
            if( L11_Jungle.LocationProp.North != (ID) 0 && I00_Treasure_Map.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue, Help_Way_Treasure_Spoiler, Help_Way_Treasure_Solution, SC_Crevice_Found);

            }
            // Der Weg durchs Gebüsch ist noch nicht gefunden
            else if (L11_Jungle.LocationProp.North == (ID)0)
            {
                // Man hat die Taschenlampe schon dabei
                if( I00_Flashlight.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue2, Help_Way_Treasure_Spoiler2, Help_Way_Treasure_Solution2, SC_Crevice_Found);
                }
                // Einem fehlt die Taschenlampe
                else
                {
                    HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue3, Help_Way_Treasure_Spoiler3, Help_Way_Treasure_Solution3, SC_Flashlight_Taken);
                }
            }
            // Karte nicht dabei
            else if(I00_Treasure_Map.Location.Id  != Hero.Id )
            {
                // ... aber man kann sie mit der Muschel ausschneiden
                if( I00_Treasure_Map.Location.Id == I00_Zerotank.Id && I00_Mussel.Location.Id == Hero.Id )
                {
                    HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue4, Help_Way_Treasure_Spoiler4, Help_Way_Treasure_Solution4, SC_Treasure_Map_Taken);

                }
                // ... aber einem fehlt die Muschel, um die Schatzkarte heraus zu schneiden
                else if (I00_Treasure_Map.Location.Id == I00_Zerotank.Id && I00_Mussel.Location.Id != Hero.Id)
                {
                    HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue4, Help_Way_Treasure_Spoiler5, Help_Way_Treasure_Solution5, SC_Dig_Sand);


                }
                // ... aber wo steckt das Mistding?
                else
                {
                    HelpEntry((int)HelpDial.main_way_treasure, Help_Way_Treasure_Start, Help_Way_Treasure_Headline, Help_Way_Treasure_Clue4, Help_Way_Treasure_Spoiler6, Help_Way_Treasure_Solution6, SC_Crevice_Found);

                }
            }
            // Weiter Möglichkeiten gibts ned
        }

        // Wie komme ich aus dem Tal wieder heraus?
        if( L33_Valley_River.LocationProp.Visited == true && SC_Return_From_Valley.Active == false )
        {
            // Der Geysir ist noch gar nicht entdeckt
            if( L35_Valley_Geyser.LocationProp.Visited == false )
            {
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue, Help_Valley_Spoiler, Help_Valley_Solution, SC_Return_From_Valley );

            }
            // Oho, ich habe schon den fertigen Neopren-Anzug dabei
            else if( I00_Neopren_Suit_Protected.Location.Id == Hero.Id )
            {                
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue2, Help_Valley_Spoiler2, Help_Valley_Solution2, SC_Return_From_Valley);

            }
            else if (I00_Neopren_Suit.Location.Id == Hero.Id)
            {
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue2, Help_Valley_Spoiler2, Help_Valley_Solution2a, SC_Return_From_Valley);

            }
            // Ich habe den unfertigen Neopren-Anzug dabei, aber immerhin die passenden Algen dazu
            else if ( I00_Neopren_Suit.Location.Id == Hero.Id && I00_Algae.Location.Id == Hero.Id )
            {
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue3, Help_Valley_Spoiler3, Help_Valley_Solution3, SC_Suit_Algae );

            }
            // Ich habe den unfertigen Neopren-Anzug dabei, aber noch keine Algen
            else if (I00_Neopren_Suit.Location.Id == Hero.Id && I00_Algae.Location.Id != Hero.Id)
            {
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue4, Help_Valley_Spoiler4, Help_Valley_Solution4, SC_Suit_Algae);

            }
            // Mir fehlt auch noch der Neopren-Anzug
            else
            {
                HelpEntry((int)HelpDial.main_valley, Help_Valley_Start, Help_Valley_Headline, Help_Valley_Clue5, Help_Valley_Spoiler5, Help_Valley_Solution5, SC_Suit_Taken );

            }
        }

        // Mit den Skeletten gesprochen, aber noch nicht als würdig erwiesen
        if (SC_Chat_Skeletons.Active == true && SC_Treasure_Found.Active == false )
        {
            // Ich habe bereits die Erlaubnis, den Schatz zu bergen
            if (ST_Treasure_Allowed.Val == 200)
            {
                HelpEntry((int)HelpDial.main_skeletons, Help_Skeletons_Start, Help_Skeletons_Headline, Help_Skeletons_Clue, Help_Skeletons_Spoiler, Help_Skeletons_Solution, SC_Treasure_Found);
            }
            // Alle Sätze da, aber noch nicht aufgeführt
            else if ( ST_Poetry_Sentence1.Val > 0 && ST_Poetry_Sentence2.Val > 0 && ST_Poetry_Sentence3.Val > 0 && ST_Poetry_Sentence4.Val > 0)
            {
                HelpEntry((int)HelpDial.main_skeletons, Help_Skeletons_Start, Help_Skeletons_Headline, Help_Skeletons_Clue2, Help_Skeletons_Spoiler2, Help_Skeletons_Solution2, SC_Treasure_Found);

            }
            else
            {
                // Oak Door
                if( ST_Poetry_Sentence1.Val == 0 )
                {
                    // Taschenlampe dabei?
                    if( I00_Flashlight.Location.Id == Hero.Id )
                    {
                        HelpEntry((int)HelpDial.main_sentence1, Help_Sentence1_Start, Help_Sentence1_Headline, Help_Sentence1_Clue, Help_Sentence1_Spoiler, Help_Sentence1_Solution, SC_Found_Sentence1);

                    }
                    // ... nicht dabei
                    else
                    {
                        HelpEntry((int)HelpDial.main_sentence1, Help_Sentence1_Start, Help_Sentence1_Headline, Help_Sentence1_Clue2, Help_Sentence1_Spoiler2, Help_Sentence1_Solution2, SC_Found_Sentence1);

                    }
                }
                // Driftglass
                if (ST_Poetry_Sentence2.Val == 0)
                {
                    // Flasche schon geborgen?
                    if( I00_Drift_Bottle.Location.Id == Hero.Id )
                    {
                        HelpEntry((int)HelpDial.main_sentence2, Help_Sentence2_Start, Help_Sentence2_Headline, Help_Sentence2_Clue, Help_Sentence2_Spoiler, Help_Sentence2_Solution, SC_Found_Sentence2);

                    }
                    // Flasche bergbar?
                    else if (ST_Tub_Filled.Val > 0 )
                    {
                        HelpEntry((int)HelpDial.main_sentence2, Help_Sentence2_Start, Help_Sentence2_Headline, Help_Sentence2_Clue2, Help_Sentence2_Spoiler2, Help_Sentence2_Solution2, SC_Found_Sentence2);

                    }
                    // Immerhin ein Eimer mit Wasser dabei
                    else if ( I00_Plastic_Bucket_Water.Location.Id == Hero.Id )
                    {
                        HelpEntry((int)HelpDial.main_sentence2, Help_Sentence2_Start, Help_Sentence2_Headline, Help_Sentence2_Clue3, Help_Sentence2_Spoiler3, Help_Sentence2_Solution3, SC_Found_Sentence2);

                    }
                    // Immerhin den leeren Wassereimer dabei
                    else if ( I00_Plastic_Bucket.Location.Id == Hero.Id )
                    {
                        HelpEntry((int)HelpDial.main_sentence2, Help_Sentence2_Start, Help_Sentence2_Headline, Help_Sentence2_Clue3, Help_Sentence2_Spoiler3, Help_Sentence2_Solution4, SC_Found_Sentence2);

                    }
                    // Auch der Eimer muss noch besorgt werden
                    else
                    {
                        HelpEntry((int)HelpDial.main_sentence2, Help_Sentence2_Start, Help_Sentence2_Headline, Help_Sentence2_Clue3, Help_Sentence2_Spoiler3, Help_Sentence2_Solution5, SC_Found_Sentence2);

                    }
                }
                // Stalagtites
                if (ST_Poetry_Sentence3.Val == 0)
                {
                    // Loch schon verstopft? Dann reicht hören.
                    if( I06_Small_Windhole.Location.Id  == L06_Cave.Id)
                    {
                        HelpEntry((int)HelpDial.main_sentence3, Help_Sentence3_Start, Help_Sentence3_Headline, Help_Sentence3_Clue, Help_Sentence3_Spoiler, Help_Sentence3_Solution, SC_Found_Sentence3);

                    }
                    // Immerhin schon mal den Lappen dabei
                    else if ( I00_Rag.Location.Id == Hero.Id )
                    {
                        HelpEntry((int)HelpDial.main_sentence3, Help_Sentence3_Start, Help_Sentence3_Headline, Help_Sentence3_Clue2, Help_Sentence3_Spoiler2, Help_Sentence3_Solution2, SC_Found_Sentence3);

                    }
                    // Immerhin schon mal gelauscht am Stalagtiten
                    else if( ST_Listen_Big_Windhole.Val > 0 )
                    {
                        HelpEntry((int)HelpDial.main_sentence3, Help_Sentence3_Start, Help_Sentence3_Headline, Help_Sentence3_Clue3, Help_Sentence3_Spoiler3, Help_Sentence3_Solution3, SC_Found_Sentence3);

                    }
                    // Hier wird man nur in die Höhlen gelotst
                    else
                    {
                        HelpEntry((int)HelpDial.main_sentence3, Help_Sentence3_Start, Help_Sentence3_Headline, Help_Sentence3_Clue4, Help_Sentence3_Spoiler4, Help_Sentence3_Solution4, SC_Found_Sentence3);

                    }
                }
                // Parrot
                if (ST_Poetry_Sentence4.Val == 0)
                {
                    // Alle anderen Sätze sind vorhanden? Dann los!
                    if( ST_Poetry_Sentence1.Val > 0 && ST_Poetry_Sentence2.Val > 0 && ST_Poetry_Sentence3.Val > 0 )
                    {
                        HelpEntry((int)HelpDial.main_sentence4, Help_Sentence4_Start, Help_Sentence4_Headline, Help_Sentence4_Clue, Help_Sentence4_Spoiler, Help_Sentence4_Solution, SC_Found_Sentence4);

                    }
                    // Es fehlen noch Sätze? Dann zuerst diese besorgen
                    else
                    {
                        HelpEntry((int)HelpDial.main_sentence4, Help_Sentence4_Start, Help_Sentence4_Headline, Help_Sentence4_Clue2, Help_Sentence4_Spoiler2, Help_Sentence4_Solution2, SC_Found_Sentence4);

                    }
                }
            }
        }

        // Der Schatz muss zu den Geisterpiraten!
        if(SC_Treasure_Found.Active == true && I00_Canister.Location.Id == I00_Zerotank.Id )
        {
            // Hab ich den Sack mit dem Schatz noch nicht dabei?
            if( I00_Sack_With_Treasure.Location.Id == I00_Zerotank.Id )
            {
                HelpEntry((int)HelpDial.main_treasure_sack, Help_Treasure_Sack_Start, Help_Treasure_Sack_Headline, Help_Treasure_Sack_Clue, Help_Treasure_Sack_Spoiler, Help_Treasure_Sack_Solution, SC_Treasure_Taken);

            }
            // ... oder doch?
            else
            {
                HelpEntry((int)HelpDial.main_treasure_sack, Help_Treasure_Sack_Start, Help_Treasure_Sack_Headline, Help_Treasure_Sack_Clue2, Help_Treasure_Sack_Spoiler2, Help_Treasure_Sack_Solution2, SC_Canister_Taken);

            }
        }

        // Ufo befüllt, aber noch nicht losgeflogen
        if(SC_UFO_Fueled.Active == true && Hero.Location.Id != L37_Game_Over.Id )
        {
            HelpEntry((int)HelpDial.main_ready, Help_Ready_Start, Help_Ready_Headline, Help_Ready_Clue, Help_Ready_Spoiler, Help_Ready_Solution, SC_Chapter_4_Finished );
        }

        // Buch gelesen, aber Grab noch nicht gefunden
        if( ST_Read_Book.Val > 0 && I18_Gravecross_Crooked.Location.Id == I00_Zerotank.Id )
        {
            HelpEntry((int)HelpDial.main_thick_book, Help_Thick_Book_Start, Help_Thick_Book_Headline, Help_Thick_Book_Clue, Help_Thick_Book_Spoiler, Help_Thick_Book_Solution, SC_Gravecross_Removed);
        }
        // Grab vom Pater gefunden, aber den Flachmann noch nicht
        if(I18_Gravecross_Crooked.Location.Id != I00_Zerotank.Id && I00_Hip_Flask.Location.Id == I18_Big_Hole.Id )
        {
            HelpEntry((int)HelpDial.main_grave, Help_Grave_Start, Help_Grave_Headline, Help_Grave_Clue, Help_Grave_Spoiler, Help_Grave_Solution, SC_Rum_Taken);

        }

        int aVisited = 0;
        int aAccessible = 0;

        foreach (IFObject ifo in CG.ObjectList.Values)
        {
            if (ifo.IsLocation)
            {
                if (ifo.GetLocation().Accessible)
                    aAccessible++;
                if (ifo.GetLocation().Visited)
                    aVisited++;

            }
        }

        if (aAccessible - aVisited > 3)
        {
            HelpEntry((int)HelpDial.main_locations, Help_I_Locations4_Start, null, null, null, null, null);

        }
        else if (aAccessible - aVisited > 1)
        {
            HelpEntry((int)HelpDial.main_locations, Help_I_Locations2_Start, null, null, null, null, null);

        }
        else if (aAccessible - aVisited == 1)
        {
            HelpEntry((int)HelpDial.main_locations, Help_I_Locations1_Start, null, null, null, null, null);

        }

        ifd.AddChoice(HelpDial.items_start, Dial_Help_Items, HelpDial.items, State.fix);
        ifd.AddChoice(HelpDial.main_end, Dial_Help_End, HelpDial.endpoint);
        ifd.EndChoice();
        ifd.StartChoice(HelpDial.items, Dial_Help_Items );

        int ctItems = 0;
        // Item-Hilfe

        // Bambusstab
        if ( I00_Bamboo_Stick.Location.Id == Hero.Id && I12_Tree_House.Location.Id != L12_Jungle.Id)
        {
            HelpEntryItem((int)HelpDial.main_bamboo, Help_I_Bamboo_Start, Help_I_Bamboo_Headline, Help_I_Bamboo_Clue, Help_I_Bamboo_Spoiler, Help_I_Bamboo_Solution, SC_Treehouse_Found);

            ctItems++;
        }
        // Kokosnuss
        if (I00_Coconut.Location.Id == Hero.Id && ST_Word1.Val == 0 )
        {
            if( ST_Parrot_Talk.Val == 0 )
            {
                HelpEntryItem((int)HelpDial.main_coconut, Help_I_Coconut_Start, Help_I_Coconut_Headline, Help_I_Coconut_Clue, Help_I_Coconut_Spoiler, Help_I_Coconut_Solution, SC_Password_Found);

            }

   
            else
            {
                HelpEntryItem((int)HelpDial.main_coconut, Help_I_Coconut_Start, Help_I_Coconut_Headline, Help_I_Coconut_Clue, Help_I_Coconut_Spoiler2, Help_I_Coconut_Solution2, SC_Password_Found);

            }
            ctItems++;
        }

        // Goldene Trompete
        if (I00_Golden_Trumpet.Location.Id == Hero.Id && ST_Word2.Val == 0)
        {
            if (ST_Parrot_Talk.Val == 0)
            {
                HelpEntryItem((int)HelpDial.main_i_trumpet, Help_I_Trumpet_Start, Help_I_Trumpet_Headline, Help_I_Trumpet_Clue, Help_I_Trumpet_Spoiler, Help_I_Trumpet_Solution, SC_Password_Found);

            }


            else
            {
                HelpEntryItem((int)HelpDial.main_i_trumpet, Help_I_Trumpet_Start, Help_I_Trumpet_Headline, Help_I_Trumpet_Clue, Help_I_Trumpet_Spoiler2, Help_I_Trumpet_Solution2, SC_Password_Found);

            }
            ctItems++;
        }

        // Protein-Riegel
        if (I00_Protein_Bar.Location.Id == Hero.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_protein_bar, Help_I_Protein_Start, Help_I_Protein_Headline, Help_I_Protein_Clue, Help_I_Protein_Spoiler, Help_I_Protein_Solution, SC_Protein_Bar_Given );
            ctItems++;
        }

        // Brüllwürfel
        if (I00_Blaster_Box.Location.Id == Hero.Id)
        {
            if( L24_Treehouse.LocationProp.Visited == true )
            {
                HelpEntryItem((int)HelpDial.main_i_blaster, Help_I_Blaster_Start, Help_I_Blaster_Headline, Help_I_Blaster_Clue, Help_I_Blaster_Spoiler, Help_I_Blaster_Solution, SC_Blaster_Placed);

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_blaster, Help_I_Blaster_Start, Help_I_Blaster_Headline, Help_I_Blaster_Clue2, Help_I_Blaster_Spoiler, Help_I_Blaster_Solution2, SC_Blaster_Placed);

            }
            ctItems++;
        }

        // Hut
        if (I00_Hat.Location.Id == Hero.Id && SC_Parotti_Friends.Active == false && I00_Hat.IsDressed == false )
        {
            if( ST_Parrot_Talk.Val == 0)
            {
                HelpEntryItem((int)HelpDial.main_hat, Help_I_Hat_Start, Help_I_Hat_Headline, Help_I_Hat_Clue, Help_I_Hat_Spoiler, Help_I_Hat_Solution2, SC_Pirate_Look);
            }
            else
            {
                HelpEntryItem((int)HelpDial.main_hat, Help_I_Hat_Start, Help_I_Hat_Headline, Help_I_Hat_Clue, Help_I_Hat_Spoiler, Help_I_Hat_Solution, SC_Pirate_Look);

            }
            ctItems++;
        }
        // Schale
        if (I00_Tin_Bowl.Location.Id == Hero.Id )
        {
            if ( I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id  && I12_Anaconda.Location.Id == L12_Jungle.Id)
            {
                HelpEntryItem((int)HelpDial.main_tin_bowl, Help_I_Tin_Bowl_Start2, Help_I_Tin_Bowl_Headline2, Help_I_Tin_Bowl_Clue2, Help_I_Tin_Bowl_Spoiler2, Help_I_Tin_Bowl_Solution2, SC_Snake_scared_away
                    );
            }
            else if (I00_Dead_Fish.Location.Id == I00_Tin_Bowl.Id && I12_Anaconda.Location.Id == L12_Jungle.Id)
            {
                HelpEntryItem((int)HelpDial.main_tin_bowl, Help_I_Tin_Bowl_Start2, Help_I_Tin_Bowl_Headline2, Help_I_Tin_Bowl_Clue3, Help_I_Tin_Bowl_Spoiler3, Help_I_Tin_Bowl_Solution3, SC_Snake_scared_away
                    );
            }
            else
            {
                HelpEntryItem((int)HelpDial.main_tin_bowl, Help_I_Tin_Bowl_Start, Help_I_Tin_Bowl_Headline, Help_I_Tin_Bowl_Clue, Help_I_Tin_Bowl_Spoiler, Help_I_Tin_Bowl_Solution, SC_Fish_Taken
                    );

            }
            ctItems++;
        }
        // Grödel
        if (I00_Microspikes.Location.Id == Hero.Id && SC_Climb_Slope.Active == false )
        {
            if( ST_Climb_Slope_Try.Val > 0 )
            {
                HelpEntryItem((int)HelpDial.main_microspikes, Help_I_Microspikes_Start, Help_I_Microspikes_Headline, Help_I_Microspikes_Clue2, Help_I_Microspikes_Spoiler2, Help_I_Microspikes_Solution2, SC_Climb_Slope );

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_microspikes, Help_I_Microspikes_Start, Help_I_Microspikes_Headline, Help_I_Microspikes_Clue, Help_I_Microspikes_Spoiler, Help_I_Microspikes_Solution, SC_Climb_Slope  );

            }
            ctItems++;
        }
        // Jacke
        if ( I00_Jacket.Location.Id == Hero.Id && SC_Parotti_Friends.Active == false && I00_Jacket.IsDressed == false)
        {
            HelpEntryItem((int)HelpDial.main_i_jacket, Help_I_Jacket_Start, Help_I_Jacket_Headline, Help_I_Jacket_Clue, Help_I_Jacket_Spoiler, Help_I_Jacket_Solution, SC_Parotti_Friends);

            ctItems++;
        }

        // Lighter
        if ( I00_Lighter.Location.Id == Hero.Id && I16_Burning_Leaf_Litter.Location.Id == I00_Zerotank.Id )
        {
            if( I16_Leaf_Litter.Location.Id == I00_Zerotank.Id)
            {
                if( L16_Hill.LocationProp.Visited == true )
                {
                    HelpEntryItem((int)HelpDial.main_i_lighter, Help_I_Lighter_Start, Help_I_Lighter_Headline, Help_I_Lighter_Clue, Help_I_Lighter_Spoiler, Help_I_Lighter_Solution2, SC_Leaves_Burning);

                }
                else
                {
                    HelpEntryItem((int)HelpDial.main_i_lighter, Help_I_Lighter_Start, Help_I_Lighter_Headline, Help_I_Lighter_Clue, Help_I_Lighter_Spoiler3, Help_I_Lighter_Solution3, SC_Leaves_Burning);

                }

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_lighter, Help_I_Lighter_Start, Help_I_Lighter_Headline, Help_I_Lighter_Clue, Help_I_Lighter_Spoiler, Help_I_Lighter_Solution, SC_Leaves_Burning);

            }
            ctItems++;
        }

        // Plastikschädel
        if (I00_Plastic_Skull.Location.Id == Hero.Id )
        {
            if( ST_Skull_Loaded.Val == 0 )
            {
                HelpEntryItem((int)HelpDial.main_i_skull, Help_I_Skull_Start, Help_I_Skull_Headline, Help_I_Skull_Clue, Help_I_Skull_Spoiler, Help_I_Skull_Solution, SC_Skull_Loaded);

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_skull, Help_I_Skull_Start, Help_I_Skull_Headline, Help_I_Skull_Clue2, Help_I_Skull_Spoiler2, Help_I_Skull_Solution2, SC_Jacket_Received);

            }
            ctItems++;
        }
        // Plastic Bucket
        if (I00_Plastic_Bucket.Location.Id == Hero.Id && I00_Plastic_Bucket_Water.Location.Id == I00_Zerotank.Id && ST_Tub_Filled.Val == 0 )
        {
            HelpEntryItem((int)HelpDial.main_i_bucket, Help_I_Bucket_Start, Help_I_Bucket_Headline, Help_I_Bucket_Clue, Help_I_Bucket_Spoiler, Help_I_Bucket_Solution, SC_Bucket_Filled);
            ctItems++;
        }
        // Sack
        if (I00_Sack.Location.Id == Hero.Id && I15_Leaf_Pile.Location.Id != I00_Zerotank2.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_sack, Help_I_Sack_Start, Help_I_Sack_Headline, Help_I_Sack_Clue, Help_I_Sack_Spoiler, Help_I_Sack_Solution, SC_Sack_Leaves);
            ctItems++;
        }
        // Sack mit Laub
        if (I00_Sack_With_Foliage.Location.Id == Hero.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_sack_leaves, Help_I_Sack_Leaves_Start, Help_I_Sack_Leaves_Headline, Help_I_Sack_Leaves_Clue, Help_I_Sack_Leaves_Spoiler, Help_I_Sack_Leaves_Solution, SC_Leaves_Mast );
            ctItems++;
        }
        // Hip Flask
        if (I00_Hip_Flask.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_hipflask, Help_I_Hipflask_Start, Help_I_Hipflask_Headline, Help_I_Hipflask_Clue, Help_I_Hipflask_Spoiler, Help_I_Hipflask_Solution, SC_Rum_Leaves );
            ctItems++;
        }
        // Crowbar
        if (I00_Crowbar.Location.Id == Hero.Id && ST_Waterfall_Removed.Val == 0)
        {
            if (L17_River.LocationProp.Visited == false)
            {
                HelpEntryItem((int)HelpDial.main_i_crowbar, Help_I_Crowbar_Start, Help_I_Crowbar_Headline, Help_I_Crowbar_Clue, Help_I_Crowbar_Spoiler, Help_I_Crowbar_Solution, SC_Waterfall_Redirected);
            }
            else 
            {
                HelpEntryItem((int)HelpDial.main_i_crowbar, Help_I_Crowbar_Start, Help_I_Crowbar_Headline, Help_I_Crowbar_Clue, Help_I_Crowbar_Spoiler, Help_I_Crowbar_Solution2, SC_Waterfall_Redirected);
            }
            ctItems++;
        }
        // Arrow
        if (I00_Arrow.Location.Id == Hero.Id )
        {
            if( I00_String.Location.Id == Hero.Id && I00_Bow.Location.Id == Hero.Id )
            {
                HelpEntryItem((int)HelpDial.main_i_arrow, Help_I_Arrow_Start, Help_I_Arrow_Headline, Help_I_Arrow_Clue, Help_I_Arrow_Spoiler, Help_I_Arrow_Solution3, SC_Arrow_String);

            }
            else if (I00_String.Location.Id == Hero.Id && I00_Bow.Location.Id != Hero.Id)
            {
                HelpEntryItem((int)HelpDial.main_i_arrow, Help_I_Arrow_Start, Help_I_Arrow_Headline, Help_I_Arrow_Clue2, Help_I_Arrow_Spoiler2, Help_I_Arrow_Solution2, SC_Arrow_String);

            }
            else if (I00_String.Location.Id != Hero.Id && I00_Bow.Location.Id == Hero.Id)
            {
                HelpEntryItem((int)HelpDial.main_i_arrow, Help_I_Arrow_Start, Help_I_Arrow_Headline, Help_I_Arrow_Clue2, Help_I_Arrow_Spoiler, Help_I_Arrow_Solution, SC_Arrow_String);

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_arrow, Help_I_Arrow_Start, Help_I_Arrow_Headline, Help_I_Arrow_Clue2, Help_I_Arrow_Spoiler2, Help_I_Arrow_Solution, SC_Arrow_String);

            }
            ctItems++;
        }
        // Arrow string
        if (I00_Arrow_Cord.Location.Id == Hero.Id)
        {
            if( I00_Bow.Location.Id == Hero.Id )
            {
                HelpEntryItem((int)HelpDial.main_i_arrow_string, Help_I_Arrow_String_Start, Help_I_Arrow_String_Headline, Help_I_Arrow_String_Clue, Help_I_Arrow_String_Spoiler, Help_I_Arrow_String_Solution, SC_Rope_End_Shot );

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_arrow_string, Help_I_Arrow_String_Start, Help_I_Arrow_String_Headline, Help_I_Arrow_String_Clue2, Help_I_Arrow_String_Spoiler2, Help_I_Arrow_String_Solution2, SC_Rope_End_Shot);

            }
            ctItems++;
        }
        // Bogen
        if (I00_Bow.Location.Id == Hero.Id && SC_Rope_End_Shot.Active == false )
        {
            if (I00_Arrow_Cord.Location.Id == Hero.Id)
            {
                HelpEntryItem((int)HelpDial.main_i_bow, Help_I_Bow_Start, Help_I_Bow_Headline, Help_I_Bow_Clue, Help_I_Bow_Spoiler, Help_I_Bow_Solution, SC_Rope_End_Shot);

            }
            else if (I00_Arrow.Location.Id == Hero.Id)
            {
                HelpEntryItem((int)HelpDial.main_i_bow, Help_I_Bow_Start, Help_I_Bow_Headline, Help_I_Bow_Clue, Help_I_Bow_Spoiler2, Help_I_Bow_Solution3, SC_Rope_End_Shot);

            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_bow, Help_I_Bow_Start, Help_I_Bow_Headline, Help_I_Bow_Clue2, Help_I_Bow_Spoiler2, Help_I_Bow_Solution2, SC_Rope_End_Shot);

            }
            ctItems++;
        }
        // Canister with Ectoplasm
        if ( I00_Canister.Location.Id == Hero.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_canister, Help_I_Canister_Start, Help_I_Canister_Headline, Help_I_Canister_Clue, Help_I_Canister_Spoiler, Help_I_Canister_Solution, SC_Canister_Taken);

            ctItems++;
        }

        // Dreckige Folie
        if (I00_Cling_Film.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_cling_film, Help_I_Cling_Film_Start, Help_I_Cling_Film_Headline, Help_I_Cling_Film_Clue, Help_I_Cling_Film_Spoiler, Help_I_Cling_Film_Solution, SC_Clinge_Cleaned);

            ctItems++;
        }

        // saubere Folie
        if (I00_Clean_Cling_Film.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_clean_cling_film, Help_I_Clean_Cling_Film_Start, Help_I_Clean_Cling_Film_Headline, Help_I_Clean_Cling_Film_Clue, Help_I_Clean_Cling_Film_Spoiler, Help_I_Clean_Cling_Film_Solution, SC_Paddle_Built);

            ctItems++;
        }

        // Tennisschläger
        if (I00_Tennis_Rackets.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_tennis, Help_I_Tennis_Start, Help_I_Tennis_Headline, Help_I_Tennis_Clue, Help_I_Tennis_Spoiler, Help_I_Tennis_Solution, SC_Paddle_Built);

            ctItems++;
        }

        // Paddle
        if (I00_Makeshift_Paddle.Location.Id == Hero.Id && L22_Boat_Sea.LocationProp.Visited == false)
        {
            HelpEntryItem((int)HelpDial.main_i_paddle, Help_I_Paddle_Start, Help_I_Paddle_Headline, Help_I_Paddle_Clue, Help_I_Paddle_Spoiler, Help_I_Paddle_Solution, SC_Paddle_Boat);

            ctItems++;
        }

        // Muschel
        if (I00_Mussel.Location.Id == Hero.Id && I08_Sail.Location.Id == L08_Ship_Deck.Id && I19_Shade_Sail.Location.Id == L19_Inside_Pirates_Lair.Id && I10_Bench.Location.Id == L10_Captains_Cabin.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_mussel, Help_I_Mussel_Start, Help_I_Mussel_Headline, Help_I_Mussel_Clue, Help_I_Mussel_Spoiler, Help_I_Mussel_Solution, SC_Treasure_Map_Taken);

            ctItems++;
        }
        // beiger Streifen
        if (I00_Beige_Fabric_Strips.Location.Id == Hero.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_beige_fabric, Help_I_Beige_Fabric_Start, Help_I_Beige_Fabric_Headline, Help_I_Beige_Fabric_Clue, Help_I_Beige_Fabric_Spoiler, Help_I_Beige_Fabric_Solution, SC_Strips_Tied);

            ctItems++;
        }
        // grauer Streifen
        if (I00_Gray_Fabric_Strips.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_gray_fabric, Help_I_Gray_Fabric_Start, Help_I_Gray_Fabric_Headline, Help_I_Gray_Fabric_Clue, Help_I_Gray_Fabric_Spoiler, Help_I_Gray_Fabric_Solution, SC_Strips_Tied);

            ctItems++;
        }
        // langer Streifen
        if (I00_Long_Fabric_Strips.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_long_fabric, Help_I_Long_Fabric_Start, Help_I_Long_Fabric_Headline, Help_I_Long_Fabric_Clue, Help_I_Long_Fabric_Spoiler, Help_I_Long_Fabric_Solution, SC_Strips_Rope);

            ctItems++;
        }
        // langes Seil
        if (I00_Long_Rope.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_long_rope, Help_I_Long_Rope_Start, Help_I_Long_Rope_Headline, Help_I_Long_Rope_Clue, Help_I_Long_Rope_Spoiler, Help_I_Long_Rope_Solution, SC_Winchline_Extended);

            ctItems++;
        }
        // Metalleimer mit Körperteilen
        if (I00_Metal_Bucket_Slime.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_metal_bucket, Help_I_Metal_Bucket_Start, Help_I_Metal_Bucket_Headline, Help_I_Metal_Bucket_Clue, Help_I_Metal_Bucket_Spoiler, Help_I_Metal_Bucket_Solution, SC_Pour_Goo_Grass);

            ctItems++;
        }

        // Schnur
        if ( I00_String.Location.Id == Hero.Id )
        {
            if( I00_Arrow_Cord.Location.Id == I00_Zerotank.Id )
            {
                HelpEntryItem((int)HelpDial.main_i_string, Help_I_String_Start, Help_I_String_Headline, Help_I_String_Clue, Help_I_String_Spoiler, Help_I_String_Solution, SC_Arrow_String);

            }
            else if( ST_Ufo_Hint.Val >= 2 &&  SC_Attach_String_Palms.Active == false )
            {
                HelpEntryItem((int)HelpDial.main_i_string, Help_I_String_Start, Help_I_String_Headline, Help_I_String_Clue2, Help_I_String_Spoiler2, Help_I_String_Solution2, SC_Attach_String_Palms);

            }
            ctItems++;
        }
        // Windenleine
        if (I36_Winch_Line_End.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_winchline, Help_I_Winchline_Start, Help_I_Winchline_Headline, Help_I_Winchline_Clue, Help_I_Winchline_Spoiler, Help_I_Winchline_Solution, SC_Winchline_Extended);

            ctItems++;
        }
        // verlängerte Windenleine
        if (I00_Extended_Winch_Line_End.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_xwinchline, Help_I_XWinchline_Start, Help_I_XWinchline_Headline, Help_I_XWinchline_Clue, Help_I_XWinchline_Spoiler, Help_I_XWinchline_Solution, SC_UFO_Attached);

            ctItems++;
        }
        // Lappen
        if (I00_Rag.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_rag, Help_I_Rag_Start, Help_I_Rag_Headline, Help_I_Rag_Clue, Help_I_Rag_Spoiler, Help_I_Rag_Solution, SC_Hole_Reduced);

            ctItems++;
        }
        // Flaschenpost
        if (I00_Drift_Bottle.Location.Id == Hero.Id && ST_Poetry_Sentence2.Val == 0)
        {
            HelpEntryItem((int)HelpDial.main_i_driftbottle, Help_I_Driftbottle_Start, Help_I_Driftbottle_Headline, Help_I_Driftbottle_Clue, Help_I_Driftbottle_Spoiler, Help_I_Driftbottle_Solution, SC_Found_Sentence2);

            ctItems++;
        }

        // Taschenlampe
        if (I00_Flashlight.Location.Id == Hero.Id && L11_Jungle.LocationProp.North == (ID) 0 && SC_Found_Sentence1.Active == false )
        {
            HelpEntryItem((int)HelpDial.main_i_flashlight, Help_I_Flashlight_Start, Help_I_Flashlight_Headline, Help_I_Flashlight_Clue, Help_I_Flashlight_Spoiler, Help_I_Flashlight_Solution, SC_Bush_Path_Found);

            ctItems++;
        }
        // Sack mit Schatz
        if (I00_Sack_With_Treasure.Location.Id == Hero.Id )
        {
            HelpEntryItem((int)HelpDial.main_i_treasure, Help_I_Treasure_Start, Help_I_Treasure_Headline, Help_I_Treasure_Clue, Help_I_Treasure_Spoiler, Help_I_Treasure_Solution, SC_Canister_Taken);

            ctItems++;
        }

        // Buch, gelb
        if (I00_Book.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_book, Help_I_Book_Start, Help_I_Book_Headline, Help_I_Book_Clue, Help_I_Book_Spoiler, Help_I_Book_Solution, SC_Bow_Taken);

            ctItems++;
        }
        // Schatzkarte
        if (I00_Treasure_Map.Location.Id == Hero.Id && SC_Crevice_Found.Active == false)
        {
            if(ST_Fuel_Empty.Val < 3 )
            {
                HelpEntryItem((int)HelpDial.main_i_map, Help_I_Map_Start, Help_I_Map_Headline, Help_I_Map_Clue4, Help_I_Map_Spoiler4, Help_I_Map_Solution4, null);

            }
            else if(L11_Jungle.LocationProp.North == (ID)0 )
            {
                if( I00_Flashlight.Location.Id == Hero.Id )
                {
                    HelpEntryItem((int)HelpDial.main_i_map, Help_I_Map_Start, Help_I_Map_Headline, Help_I_Map_Clue, Help_I_Map_Spoiler, Help_I_Map_Solution, SC_Crevice_Found);

                }
                else
                {
                    HelpEntryItem((int)HelpDial.main_i_map, Help_I_Map_Start, Help_I_Map_Headline, Help_I_Map_Clue, Help_I_Map_Spoiler, Help_I_Map_Solution3, SC_Crevice_Found);

                }
                
            }
            else
            {
                HelpEntryItem((int)HelpDial.main_i_map, Help_I_Map_Start, Help_I_Map_Headline, Help_I_Map_Clue2, Help_I_Map_Spoiler2, Help_I_Map_Solution2, SC_Crevice_Found);

            }

            ctItems++;
        }
        // Neopren-Anzug
        if (I00_Neopren_Suit.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_neopren, Help_I_Neopren_Start, Help_I_Neopren_Headline, Help_I_Neopren_Clue, Help_I_Neopren_Spoiler, Help_I_Neopren_Solution, SC_Suit_Algae);

            ctItems++;
        }

        // Algen
        if (I00_Algae.Location.Id == Hero.Id)
        {
            HelpEntryItem((int)HelpDial.main_i_algae, Help_I_Algae_Start, Help_I_Algae_Headline, Help_I_Algae_Clue, Help_I_Algae_Spoiler, Help_I_Algae_Solution, SC_Suit_Algae);

            ctItems++;
        }
        // Neopren-Anzug eingeschmiert
        if (I00_Neopren_Suit_Protected.Location.Id == Hero.Id && SC_Return_From_Valley.Active == false )
        {
            HelpEntryItem((int)HelpDial.main_i_neopren_protected, Help_I_Neopren_Protected_Start, Help_I_Neopren_Protected_Headline, Help_I_Neopren_Protected_Clue, Help_I_Neopren_Protected_Spoiler, Help_I_Neopren_Protected_Solution, SC_Return_From_Valley);

            ctItems++;
        }

        ifd.AddChoice(HelpDial.items_end, Dial_Help_Item_Back, HelpDial.main, State.fix);
        ifd.EndChoice();


        foreach ( IFDialogEntry ifde in tIFD2.DialogEntries)
        {
            ifd.DialogEntries.Add(ifde);
        }
        foreach (IFDialogChoice ifdc in tIFD2.DialogChoices)
        {
            ifd.DialogChoices.Add(ifdc);
        }
        if (ctItems == 0)
        {
            ifd.FindIdEntry((ID)(int)(HelpDial.items_start))?.SetActive(Active.Off);
        }
 
        return true;
    }

    public bool DoItemCompleter( IFOrderSummary order )
    {
        bool handled = false;

        if (order.Id == O_Light.Id && I00_Lighter.Location.Id == Hero.Id && order.ObjectId1 != I00_Blaster_Box.Id )
        {
            StoryOutput(With_Lighter);
            DoOrder(O_Light_With, order.Object1, I00_Lighter, null);
            handled = true;
        }
        return handled;
    }


    public bool DoScoreGame( IFOrderSummary order)
    {
        int val = GlobalSpecs.CurrentGame!.TotalScore()!;

#if IFGP
        StoryOutput(String.Format(Score_Info_IFGP, val, GlobalSpecs.CurrentGame!.MaximumScore()));
#else
        StoryOutput(String.Format(Score_Info, val, GlobalSpecs.CurrentGame!.MaximumScore()));
#endif

        if (GG.CurrentChapter == CH_01.Id)
            StoryOutput(Current_Chapter + ": 1. " + Chapter_01);
        else if (GG.CurrentChapter == CH_02.Id)
            StoryOutput(Current_Chapter + ": 2. " + Chapter_02);
        else if (GG.CurrentChapter == CH_03.Id)
            StoryOutput(Current_Chapter + ": 3. " + Chapter_03);
        else if (GG.CurrentChapter == CH_02.Id)
            StoryOutput(Current_Chapter + ": 4. " + Chapter_04);


        int aHints = 0;
        int aSpoiler = 0;
        int aSolution = 0;

        for (int ix = 0; ix < GG.IFScore.Count; ix++)
        {
            if (GG.IFScore[ix].SpoilerState == Spoiler.Tipp)
            {
                aHints++;
            }
            if (GG.IFScore[ix].SpoilerState == Spoiler.Spoiler)
            {
                aSpoiler++;
            }
            if (GG.IFScore[ix].SpoilerState == Spoiler.Solution)
            {
                aSolution++;
            }
        }

        if (aHints == 0 && aSpoiler == 0 && aSolution == 0)
        {
            StoryOutput(Score_Spoiler0);

        }
        else
        {
            string s2 = Score_Spoiler1_1;

            if( aHints == 1)
            {
                s2 += Score_Spoiler1_2a; 
            }
            else
            {
                s2 += Score_Spoiler1_2;

            }
            if (aSpoiler == 1)
            {
                s2 += Score_Spoiler1_3a;
            }
            else
            {
                s2 += Score_Spoiler1_3;

            }
            if (aSolution == 1)
            {
                s2 += Score_Spoiler1_4a;
            }
            else
            {
                s2 += Score_Spoiler1_4;

            }

            string s = String.Format(s2, aHints, aSpoiler, aSolution);
            StoryOutput(s);

        }

        StoryOutput(Score_Info2);

#if IFGP
        StoryOutput(Score_Rank0);
        if (val > 100)
        {
            string s = Score_Rank1;
            if (val < 250)
                s = "<b>" + s + "</b>";
            StoryOutput(s);

        }
        if (val > 250)
        {
            string s = Score_Rank2;
            if (val < 400)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 400)
        {
            string s = Score_Rank3;
            if (val < 500)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 550)
        {
            string s = Score_Rank4;
            if (val < 700)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 700)
        {
            string s = Score_Rank5;
            if (val < 850)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 850)
        {
            string s = Score_Rank6;
            if (val < 1000)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 1000)
        {
            string s = Score_Rank7;
            if (val < 1150)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 1150)
        {
            string s = Score_Rank8;
            if (val < 1300)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if( val > 1300)
        {
            string s = Score_Rank9;
                s = "<b>" + s + "</b>";
            StoryOutput(s);

        }
#else
        StoryOutput(Score_Rank0);
        if (val > 300)
        {
            string s = Score_Rank1;
            if (val < 600)
                s = "<b>" + s + "</b>";
            StoryOutput(s);

        }
        if (val > 600)
        {
            string s = Score_Rank2;
            if (val < 1000)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 1000)
        {
            string s = Score_Rank3;
            if (val < 1300)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 1300)
        {
            string s = Score_Rank4;
            if (val < 1600)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 1600)
        {
            string s = Score_Rank5;
            if (val < 2000)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 2000)
        {
            string s = Score_Rank6;
            if (val < 2400)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 2400)
        {
            string s = Score_Rank7;
            if (val < 2700)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 2700)
        {
            string s = Score_Rank8;
            if (val < 3000)
                s = "<b>" + s + "</b>";
            StoryOutput(s);
        }
        if (val > 3000)
        {
            string s = Score_Rank9;
            s = "<b>" + s + "</b>";
            StoryOutput(s);

        }
#endif
        return true;

    }
}