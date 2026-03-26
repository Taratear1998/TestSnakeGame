using UnityEngine;

namespace Script
{
    public static class SaveController
    {
        public static void LoadHighScore()
        {
            ConstantData.CurrentHighScore = PlayerPrefs.GetInt(Global.SaveHighScoreKey, 0);
        }
        
        public static void SaveHighScore()
        {
            PlayerPrefs.SetInt(Global.SaveHighScoreKey,ConstantData.CurrentHighScore);
            
            PlayerPrefs.Save();
        }
    }
}