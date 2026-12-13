using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public RaceManager race;
    public MysteryMan mysteryMan;
    public RivalAugmenter rivals;
    public WalletManager wallet;
    public HorseRacer playerHorse;
    public GameUI ui;

    public int day = 1;
    public int betStep = 50;
    public int payoutMultiplier = 3;

    enum Phase { Betting, Racing, Shopping }
    Phase phase;

    int wager = 0;
    List<Augmentation> offers = new List<Augmentation>();

    void OnEnable()
    {
        race.OnRaceFinished += HandleRaceFinished;
    }

    void OnDisable()
    {
        race.OnRaceFinished -= HandleRaceFinished;
    }

    void Start()
    {
        ConfigureRivals();
        BeginBetting();
    }

    void ConfigureRivals()
    {
        if(rivals == null || race == null || playerHorse == null)
        {
            return;
        }

        if(rivals.rivals.Count > 0)
        {
            return;
        }

        foreach(HorseRacer horse in race.horses)
        {
            if(horse == null || horse == playerHorse)
            {
                continue;
            }

            HorseAugmentations horseAugmentations = horse.GetComponent<HorseAugmentations>();
            if(horseAugmentations != null)
            {
                rivals.rivals.Add(horseAugmentations);
            }
        }
    }

    void BeginBetting()
    {
        phase = Phase.Betting;
        wager = 0;

        race.ResetRace();

        ui.ShowBetting();
        ui.ShowBet(wager, wager * payoutMultiplier);
        ui.ShowMessage("Day " + day + ": Place your bets!");
    }

    public void ChangeWager(int direction)
    {
        if(phase != Phase.Betting)
        {
            return;
        }

        wager = Mathf.Clamp(wager + direction * betStep, 0, wallet.cash);
        ui.ShowBet(wager, wager * payoutMultiplier);
    }

    public void StartRace()
    {
        if(phase != Phase.Betting)
        {
            return;
        }

        if(!wallet.Spend(wager))
        {
            ui.ShowMessage("You can't afford that bet.");
            return;
        }

        phase = Phase.Racing;
        ui.HidePanels();
        ui.ShowMessage("And they're off!");
        race.StartRace();
    }

    void HandleRaceFinished(List<HorseRacer> order)
    {
        if(phase != Phase.Racing)
        {
            return;
        }

        HorseRacer winner = order[0];
        string result = winner.name + " wins!";

        if(wager > 0)
        {
            if(winner == playerHorse)
            {
                int payout = wager * payoutMultiplier;
                wallet.Add(payout);
                result += " You collect $" + payout + ".";
            }
            else
            {
                result += " You lost $" + wager + ".";
            }
        }

        phase = Phase.Shopping;
        offers = mysteryMan.RollOffers();

        ui.ShowShop(offers);
        ui.ShowMessage(result + " The shady man appears...");
    }

    public void BuyOffer(int index)
    {
        if(phase != Phase.Shopping || index < 0 || index >= offers.Count)
        {
            return;
        }

        Augmentation chosen = offers[index];
        HorseAugmentations horseAugmentations = ui != null && ui.playerHorse != null
            ? ui.playerHorse
            : playerHorse != null ? playerHorse.GetComponent<HorseAugmentations>() : null;
        if(horseAugmentations == null)
        {
            if(ui != null)
            {
                ui.ShowMessage("The player horse is missing its augmentation component.");
            }
            return;
        }

        if(!wallet.Spend(chosen.cost))
        {
            ui.ShowMessage("You can't afford that.");
            return;
        }

        horseAugmentations.Install(chosen);
        offers.RemoveAt(index);

        ui.ShowMessage("Bought " + chosen.displayname + " for " + playerHorse.name + ".");
        ui.ShowShop(offers);
    }

    public void FinishShopping()
    {
        if(phase != Phase.Shopping)
        {
            return;
        }

        day++;

        rivals.RollForRivals();
        BeginBetting();
    }
}
