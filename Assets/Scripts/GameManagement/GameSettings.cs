using System;
using UnityEngine;

namespace GameManagement
{
    public static class GameSettings 
    {
        private const string k_sensitivityKey = "settings.sensitivity";
        private const string k_volumeKey = "settings.volume";
        public static event Action onChanged;
        public static float Sensitivity
        {
            get => PlayerPrefs.GetFloat(k_sensitivityKey, 1f);
            set { PlayerPrefs.SetFloat(k_sensitivityKey, value); 
                onChanged?.Invoke(); }
        }
        public static float Volume
        {
            get => PlayerPrefs.GetFloat(k_volumeKey, 1f);
            set { PlayerPrefs.SetFloat(k_volumeKey, value); 
                onChanged?.Invoke(); }
        }

        public static void Save() => PlayerPrefs.Save();
    }
}