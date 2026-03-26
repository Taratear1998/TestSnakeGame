using UnityEngine;
using UnityEngine.UI;

namespace Script
{
    public class GameplayStateController : MonoBehaviour, IGameState
    {
        [SerializeField] private GameplayController gameplayController;
        
        [SerializeField] private GameObject uiGroupGameObject;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text currentScoreText;

        private GameStateController _gameStateController;

        public void Setup(GameStateController gameStateController)
        {
            _gameStateController = gameStateController;
        }
        
        private void Awake()
        {
            continueButton.onClick.AddListener(()=>_gameStateController.OnChangeGameState(GameStateEnum.GameOverState));
            ConstantData.ChangeText += UpdateText;
            
            gameplayController.Setup(this);
            
            uiGroupGameObject.SetActive(false);
            
            continueButton.gameObject.SetActive(false);
        }

        public void Init()
        {
            uiGroupGameObject.SetActive(true);
            UpdateText();
            
            SetupGameplay();
        }

        private void SetupGameplay()
        {
            gameplayController.SetupGameplay();
        }

        public void OnFinishGameplay()
        {
            continueButton.gameObject.SetActive(true);
        }

        public void UpdateScore()
        {
            UpdateText();
        }

        private void UpdateText()
        {
            currentScoreText.text =  Global.LocalizeTextDictionary[UITextEnum.CurrentScore][ConstantData.LanguageIndex] + ConstantData.CurrentScore;
        }
        
        public void Teardown()
        {
            uiGroupGameObject.SetActive(false);
            continueButton.gameObject.SetActive(false);
            
            gameplayController.ClearScene();
        }
    }
}