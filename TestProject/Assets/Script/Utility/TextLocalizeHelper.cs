using System;
using UnityEngine;
using UnityEngine.UI;

namespace Script
{
    public class TextLocalizeHelper : MonoBehaviour
    {
        [SerializeField] private UITextEnum uiTextEnum;
        private Text _text;
        
        private void Awake()
        {
            _text = GetComponent<Text>();
            
            ConstantData.ChangeText += HandleChangeText;
            
            HandleChangeText();
        }

        private void HandleChangeText()
        {
            _text.text = Global.LocalizeTextDictionary[uiTextEnum][ConstantData.LanguageIndex];
        }
    }
}