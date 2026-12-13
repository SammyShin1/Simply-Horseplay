using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public GameManager game;
    public WalletManager wallet;

    [Header("Always visible")]
    public TMP_Text cashText;
    public TMP_Text messageText;

    [Header("Betting")]
    public GameObject betPanel;
    public TMP_Text betText;
    public Button minusButton;
    public Button plusButton;
    public Button startRaceButton;

    [Header("Shop")]
    public GameObject shopPanel;
    public Button[] offerButtons;
    public Button continueButton;

    [Header("Stable")]
    public HorseAugmentations playerHorse;
    public HorseAugmentations stableHorse;

    [Header("Cameras")]
    public GameObject standsCamera;
    public GameObject stableCamera;

    void Awake()
    {
        for(int i = 0; i < offerButtons.Length; i++)
        {
            int index = i;
            offerButtons[i].onClick.AddListener(() => game.BuyOffer(index));
        }

        minusButton.onClick.AddListener(() => game.ChangeWager(-1));
        plusButton.onClick.AddListener(() => game.ChangeWager(1));
        startRaceButton.onClick.AddListener(game.StartRace);
        continueButton.onClick.AddListener(game.FinishShopping);

        HidePanels();
    }

    void OnEnable()
    {
        wallet.OnCashChanged += ShowCash;
    }

    void OnDisable()
    {
        wallet.OnCashChanged -= ShowCash;
    }

    void Start()
    {
        ShowCash(wallet.cash);
    }

    void ShowCash(int cash)
    {
        cashText.text = "Cash: $" + cash;
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
    }

    public void HidePanels()
    {
        betPanel.SetActive(false);
        shopPanel.SetActive(false);

        stableCamera.SetActive(false);
        standsCamera.SetActive(true);
    }

    public void ShowBetting()
    {
        HidePanels();
        betPanel.SetActive(true);
    }

    public void ShowBet(int wager, int payout)
    {
        betText.text = "Bet: $" + wager + "\nWin: $" + payout;
    }

    void UpdateStable()
    {
        SyncStableHorse();
    }

    public void SyncStableHorse()
    {
        if(playerHorse != null && stableHorse != null)
        {
            stableHorse.CopyFrom(playerHorse);
        }
    }

    public void ShowShop(List<Augmentation> offers)
    {
        HidePanels();
        shopPanel.SetActive(true);
        standsCamera.SetActive(false);
        stableCamera.SetActive(true);

        UpdateStable();

        for(int i = 0; i < offerButtons.Length; i++)
        {
            bool hasOffer = i < offers.Count;
            offerButtons[i].gameObject.SetActive(hasOffer);

            if(hasOffer)
            {
                TMP_Text label = offerButtons[i].GetComponentInChildren<TMP_Text>();
                string name = string.IsNullOrWhiteSpace(offers[i].displayname)
                    ? offers[i].name
                    : offers[i].displayname;
                label.text = name + " — $" + offers[i].cost + "\n" + offers[i].GetHint();
            }
        }
    }
}
