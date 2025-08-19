using System.Collections.Generic;
using System.IO;
using Menu.SkinShop;
using UnityEngine;

namespace Services.SaveLoadSystem
{
    public class DataService : IDataService
    {
        private PlayerData _playerData;
        private readonly string _playerSaveFilePath;
        private IDataService _dataServiceImplementation;

        public int GameCurrency
        {
            get => _playerData.GameCurrency;
            set { _playerData.GameCurrency = value; Save(); }
        }

        public List<PurchaseState> Purchases
        {
            get => _playerData.Purchases;
        }

        public void UpdatePurchaseData(int index, PurchaseState value)
        {
            _playerData.Purchases[index] = value;
            Save();
        }

        public DataService()
        {
            _playerSaveFilePath = Application.persistentDataPath + "/PlayerData.json";
            Debug.Log(_playerSaveFilePath);
            LoadPlayerData();
        }

        private void LoadPlayerData()
        {
            if (!File.Exists(_playerSaveFilePath))
            {
                _playerData = new PlayerData(2000, new List<PurchaseState>()
                {
                    PurchaseState.Selected,
                    PurchaseState.NotBought,
                    PurchaseState.NotBought,
                    PurchaseState.NotBought,
                });
                Save();
            }
            else
            {
                string loadPlayerData = File.ReadAllText(_playerSaveFilePath);
                _playerData = JsonUtility.FromJson<PlayerData>(loadPlayerData);
            }
        }

        private void Save()
        {
            string playerData = JsonUtility.ToJson(_playerData);
            File.WriteAllText(_playerSaveFilePath, playerData);
        }

        private void DeletePlayerSaveFile()
        {
            if (File.Exists(_playerSaveFilePath))
            {
                File.Delete(_playerSaveFilePath);

                Debug.Log("Save file deleted!");
            }
            else
            {
                Debug.Log("There is nothing to delete!");
            }
        }
    }
}