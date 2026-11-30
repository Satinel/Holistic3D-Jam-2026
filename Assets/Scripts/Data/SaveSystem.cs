using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    [SerializeField] NewGamePlusSO _newGamePlusSO;
    [SerializeField] LoadoutSO _loadoutSO;
    [SerializeField] bool _loadOnAwake;

    public static readonly string NEW_GAME_PLUS = "NewGame+",
    SAVED_LOADOUT = "SavedLoadout",
    SLOT0 = "Slot0",
    SLOT1 = "Slot1",
    SLOT2 = "Slot2",
    SLOT3 = "Slot3",
    SLOT4 = "Slot4",
    SLOT5 = "Slot5",
    SLOT6 = "Slot6",
    SLOT7 = "Slot7",
    SLOT8 = "Slot8",
    SLOT9 = "Slot9";

    void Awake()
    {
        if(_loadOnAwake)
        {
            LoadData(); // Note : This must be done in Awake() so that Inventory has the correct information for its Start()
        }
        LevelManager.OnSceneChangeStarted += SaveData;
    }

    void OnDestroy()
    {
        LevelManager.OnSceneChangeStarted -= SaveData;
    }

    void LoadData()
    {
        if(PlayerPrefs.GetInt(NEW_GAME_PLUS, 0) > 0)
        {
            _newGamePlusSO.SetNewGamePlus();
        }

        if(PlayerPrefs.GetInt(SAVED_LOADOUT, 0) > 0)
        {
            _loadoutSO.SetSlotValue(0, PlayerPrefs.GetInt(SLOT0, -1));
            _loadoutSO.SetSlotValue(1, PlayerPrefs.GetInt(SLOT1, -1));
            _loadoutSO.SetSlotValue(2, PlayerPrefs.GetInt(SLOT2, -1));
            _loadoutSO.SetSlotValue(3, PlayerPrefs.GetInt(SLOT3, -1));
            _loadoutSO.SetSlotValue(4, PlayerPrefs.GetInt(SLOT4, -1));
            _loadoutSO.SetSlotValue(5, PlayerPrefs.GetInt(SLOT5, -1));
            _loadoutSO.SetSlotValue(6, PlayerPrefs.GetInt(SLOT6, -1));
            _loadoutSO.SetSlotValue(7, PlayerPrefs.GetInt(SLOT7, -1));
            _loadoutSO.SetSlotValue(8, PlayerPrefs.GetInt(SLOT8, -1));
            _loadoutSO.SetSlotValue(9, PlayerPrefs.GetInt(SLOT9, -1));
        }
    }

    void SaveData()
    {
        int newGamePlus = _newGamePlusSO.IsNewGamePlus ? 1 : 0;
        PlayerPrefs.SetInt(SAVED_LOADOUT, newGamePlus);

        int savedLoadout = _loadoutSO.HasSavedData ? 1 : 0;
        PlayerPrefs.SetInt(SAVED_LOADOUT, savedLoadout);

        if(savedLoadout > 0)
        {
            PlayerPrefs.SetInt(SLOT0, _loadoutSO.GetSlotValue(0));
            PlayerPrefs.SetInt(SLOT1, _loadoutSO.GetSlotValue(1));
            PlayerPrefs.SetInt(SLOT2, _loadoutSO.GetSlotValue(2));
            PlayerPrefs.SetInt(SLOT3, _loadoutSO.GetSlotValue(3));
            PlayerPrefs.SetInt(SLOT4, _loadoutSO.GetSlotValue(4));
            PlayerPrefs.SetInt(SLOT5, _loadoutSO.GetSlotValue(5));
            PlayerPrefs.SetInt(SLOT6, _loadoutSO.GetSlotValue(6));
            PlayerPrefs.SetInt(SLOT7, _loadoutSO.GetSlotValue(7));
            PlayerPrefs.SetInt(SLOT8, _loadoutSO.GetSlotValue(8));
            PlayerPrefs.SetInt(SLOT9, _loadoutSO.GetSlotValue(9));
        }
    }
}
