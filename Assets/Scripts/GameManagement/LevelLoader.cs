using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameManagement
{
    public class LevelLoader : MonoBehaviour
    {
        private SceneManager m_sceneManager = new();
        
        public void LoadNextLevel(string levelToLoad)
        {
            GC.Collect();
            SceneManager.LoadSceneAsync(levelToLoad);
        }
    }
}