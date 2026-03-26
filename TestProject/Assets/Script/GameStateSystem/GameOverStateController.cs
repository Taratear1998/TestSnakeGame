using UnityEngine;
using UnityEngine.UI;

namespace Script
{
    public class GameOverStateController : MonoBehaviour, IGameState
    {
        [SerializeField] private GameObject uiGroupGameObject;
        [SerializeField] private Button menuButton;
        
        [SerializeField] private Text currentScoreText;
        [SerializeField] private Text highScoreText;
        
        private GameStateController _gameStateController;

        public void Setup(GameStateController gameStateController)
        {
            _gameStateController = gameStateController;
        }
        
        private void Awake()
        {
            menuButton.onClick.AddListener(()=>_gameStateController.OnChangeGameState(GameStateEnum.MenuState));
            ConstantData.ChangeText += UpdateText;
            
            uiGroupGameObject.SetActive(false);
        }

        public void Init()
        {
            uiGroupGameObject.SetActive(true);
            
            UpdateText();
        }
        
        private void UpdateText()
        {
            currentScoreText.text =  Global.LocalizeTextDictionary[UITextEnum.CurrentScore][ConstantData.LanguageIndex] + ConstantData.CurrentScore;
            highScoreText.text = Global.LocalizeTextDictionary[UITextEnum.HighScore][ConstantData.LanguageIndex] + ConstantData.CurrentHighScore;
        }
        
        private void ClearVariable()
        {
            ConstantData.CurrentScore = 0;
        }
        
        public void Teardown()
        {
            uiGroupGameObject.SetActive(false);
            ClearVariable();
        }
    }
}