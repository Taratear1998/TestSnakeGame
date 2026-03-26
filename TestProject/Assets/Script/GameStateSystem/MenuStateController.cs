using UnityEngine;
using UnityEngine.UI;

namespace Script
{
    public class MenuStateController : MonoBehaviour, IGameState
    {
        [SerializeField] private GameObject uiGroupGameObject;
        [SerializeField] private Button startButton;
        [SerializeField] private Text highScoreText;
        [SerializeField] private Button languageButton;
        
        private GameStateController _gameStateController;

        public void Setup(GameStateController gameStateController)
        {
            _gameStateController = gameStateController;
        }
        
        private void Awake()
        {
            startButton.onClick.AddListener(()=>_gameStateController.OnChangeGameState(GameStateEnum.GameplayState));
            languageButton.onClick.AddListener(OnChangeLanguage);
            ConstantData.ChangeText += UpdateText;
            
            uiGroupGameObject.SetActive(false);
        }

        private void OnChangeLanguage()
        {
            ConstantData.LanguageIndex++;
            if (ConstantData.LanguageIndex > 1)
                ConstantData.LanguageIndex = 0;
            
            ConstantData.ChangeText?.Invoke();
        }

        public void Init()
        {
            uiGroupGameObject.SetActive(true);
            
            UpdateText();
        }

        private void UpdateText()
        {
            highScoreText.text = Global.LocalizeTextDictionary[UITextEnum.HighScore][ConstantData.LanguageIndex] + ConstantData.CurrentHighScore;
        }

        public void Teardown()
        {
            uiGroupGameObject.SetActive(false);
        }
    }
}