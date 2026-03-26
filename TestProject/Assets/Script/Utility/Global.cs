using System.Collections.Generic;
using UnityEngine;

namespace Script
{
    public static class Global
    {
        public const int DistancePerGrid = 45;
        public const int BoardSize = 16;

        public const int DefaultMoveSpeed = 2;
        public const float MoveSpeedPerIndex = 0.5f;
        
        public const string SaveHighScoreKey = "SaveHighScore";
        
        public static Dictionary<DirectionEnum,KeyCode[]> InputDictionary = new Dictionary<DirectionEnum, KeyCode[]>
        {
            {DirectionEnum.Up,new [] {KeyCode.UpArrow,KeyCode.W}},
            {DirectionEnum.Down,new [] {KeyCode.DownArrow,KeyCode.S}},
            {DirectionEnum.Left,new [] {KeyCode.LeftArrow,KeyCode.A}},
            {DirectionEnum.Right,new [] {KeyCode.RightArrow,KeyCode.D}}
        };
        
        public static Dictionary<UITextEnum, string[]> LocalizeTextDictionary = new Dictionary<UITextEnum, string[]>
        {
            {UITextEnum.Language,new []{"Enlish","ไทย"}},
            {UITextEnum.Start,new []{"Start","เริ่ม"}},
            {UITextEnum.HighScore,new []{"HigheScore: ","คะแนนสูงสุด: "}},
            {UITextEnum.CurrentScore,new []{"CurrentScore: ","คะแนนปัจจุบัน: "}},
            {UITextEnum.SpeedControl,new []{"Speed Control","ควบคุมความเร็ว"}},
            {UITextEnum.Continue,new []{"Continue","ไปต่อ"}},
            {UITextEnum.Menu,new []{"Menu","เมนู"}}
        };
    }
}