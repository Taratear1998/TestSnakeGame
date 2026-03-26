using System;

namespace Script
{
    public static class ConstantData
    {
        public static GameStateEnum CurrentGameState;

        public static int CurrentHighScore;
        public static int CurrentScore;
        
        public static int MoveSpeedIndex = 0;
        
        public static float MoveSpeed = Global.DefaultMoveSpeed;

        public static int LanguageIndex = 0;
        
        public static Action ChangeText;
    }
}