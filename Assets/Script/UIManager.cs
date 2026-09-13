using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections; 

public class UIManager : MonoBehaviour
{
    [Header("PANEL UTAMA")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _tutorialPanel;
    [SerializeField] private GameObject _gameplayPanel; 
    [SerializeField] private GameObject _pausePanel;    
    [SerializeField] private GameObject _feedbackPanel; 
    [SerializeField] private GameObject _endPanel;      

    [Header("TOMBOL MENU UTAMA")]
    [SerializeField] private Button _playBtn;
    [SerializeField] private Button _settingsBtn;
    [SerializeField] private Button _tutorialBtn;
    [SerializeField] private Button _quitBtn;
    [SerializeField] private Button _closeTutorialBtn;
    [SerializeField] private Button _closeSettingsBtn; 

    [Header("TOMBOL GAMEPLAY & PAUSE")]
    [SerializeField] private Button _pauseButton;       
    [SerializeField] private Button _resumeButton;      
    [SerializeField] private Button _pauseRestartBtn;   
    [SerializeField] private Button _pauseSettingsBtn;  
    [SerializeField] private Button _pauseToMenuBtn;    

    [Header("ELEMENT GAMEPLAY")]
    [SerializeField] private TextMeshProUGUI _stageInfoText;
    [SerializeField] private Button _leftButton;
    [SerializeField] private Button _rightButton;
    [SerializeField] private Image _leftImg;
    [SerializeField] private Image _rightImg;
    [SerializeField] private Button _nextButton;
    
    [SerializeField] private MikoMovement _mikoController;

    [Header("PANEL TAMAT (END)")]
    [SerializeField] private Button _endRestartBtn;     
    [SerializeField] private Button _backToMenuBtn;     
    [SerializeField] private TextMeshProUGUI _endTitleText; 
    [SerializeField] private TextMeshProUGUI _endScoreText;

    [Header("TEKS INFO")]
    [SerializeField] private TextMeshProUGUI _feedbackText;
    [SerializeField] private TextMeshProUGUI _resultTitle; 

    [Header("AUDIO")]
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioClip _correctSfx;
    [SerializeField] private AudioClip _wrongSfx;

    private FoodData _currentLeftData;
    private FoodData _currentRightData;
    private GameManager _gm;

    private void Awake()
    {
        _gm = FindObjectOfType<GameManager>();

        // WIRING MENU UTAMA
        _playBtn.onClick.AddListener(StartGame);
        _settingsBtn.onClick.AddListener(() => _settingsPanel.SetActive(true));
        _closeSettingsBtn.onClick.AddListener(() => _settingsPanel.SetActive(false));
        _tutorialBtn.onClick.AddListener(() => _tutorialPanel.SetActive(true));
        _closeTutorialBtn.onClick.AddListener(() => _tutorialPanel.SetActive(false));
        _quitBtn.onClick.AddListener(() => Application.Quit());

        // WIRING PAUSE SYSTEM
        _pauseButton.onClick.AddListener(PauseGame);
        _resumeButton.onClick.AddListener(ResumeGame);
        
        _pauseRestartBtn.onClick.AddListener(() => {
            Time.timeScale = 1f; 
            _pausePanel.SetActive(false);
            _pauseButton.gameObject.SetActive(true);
            _mikoController.ResetPosition(); 
            _feedbackPanel.SetActive(false);
            _gm.StartGameSequence(); 
        });

        _pauseToMenuBtn.onClick.AddListener(() => {
            Time.timeScale = 1f;
            _gm.ReloadScene();
        });

        _pauseSettingsBtn.onClick.AddListener(() => _settingsPanel.SetActive(true));

        // WIRING END PANEL
        _backToMenuBtn.onClick.AddListener(() => {
             Time.timeScale = 1f;
            _gm.ReloadScene();
        });
        
        _endRestartBtn.onClick.AddListener(() => {
            Time.timeScale = 1f;
            _endPanel.SetActive(false);
            _gameplayPanel.SetActive(true);
            _pauseButton.gameObject.SetActive(true);
            _mikoController.ResetPosition();
            _gm.StartGameSequence();
        });

        // WIRING GAMEPLAY
        _leftButton.onClick.AddListener(() => OnChoiceMade(_currentLeftData));
        _rightButton.onClick.AddListener(() => OnChoiceMade(_currentRightData));
        _nextButton.onClick.AddListener(OnNextClicked);
    }

    private void Start() 
    {
        Time.timeScale = 1f; 
        ShowMainMenu();
    }

    private void OnEnable() => GameEvents.OnGameFinished += ShowEndScreen;
    private void OnDisable() => GameEvents.OnGameFinished -= ShowEndScreen;

    public void ShowMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _settingsPanel.SetActive(false);
        _tutorialPanel.SetActive(false);
        _gameplayPanel.SetActive(false);
        _endPanel.SetActive(false);
        _feedbackPanel.SetActive(false);
        _pausePanel.SetActive(false);
    }

    private void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        _gameplayPanel.SetActive(true);
        _pauseButton.gameObject.SetActive(true);
        _gm.StartGameSequence();
    }

    private void PauseGame()
    {
        _pausePanel.SetActive(true);
        _pauseButton.gameObject.SetActive(false);
        Time.timeScale = 0f; 
    }

    private void ResumeGame()
    {
        _pausePanel.SetActive(false);
        _settingsPanel.SetActive(false); 
        _pauseButton.gameObject.SetActive(true);
        Time.timeScale = 1f; 
    }

    // --- FUNGSI UPDATE STAGE (BARU) ---
    public void UpdateStageUI(int current, int total)
    {
        // Contoh Tampilan: "STAGE: 1 / 10"
        if (_stageInfoText != null)
            _stageInfoText.text = $"STAGE: {current} / {total}";
    }

    public void SetupButtons(FoodData left, FoodData right)
    {
        _currentLeftData = left;
        _currentRightData = right;
        _leftImg.sprite = left.Icon;
        _rightImg.sprite = right.Icon;
        _leftButton.interactable = true;
        _rightButton.interactable = true;
    }

    private void OnChoiceMade(FoodData choice)
    {
        _leftButton.interactable = false;
        _rightButton.interactable = false;
        
        RectTransform targetBtn;
        if (choice == _currentLeftData)
            targetBtn = _leftButton.GetComponent<RectTransform>();
        else
            targetBtn = _rightButton.GetComponent<RectTransform>();

        _mikoController.WalkToTarget(targetBtn, () => 
        {
            bool isCorrect = choice.IsHealthy;
            GameEvents.OnFoodSelected?.Invoke(isCorrect, choice.FeedbackText);

            if (_sfxSource) _sfxSource.PlayOneShot(isCorrect ? _correctSfx : _wrongSfx);

            _feedbackText.text = choice.FeedbackText;
            _resultTitle.text = isCorrect ? "HEBAT! BENAR!" : "YAH... SALAH";
            _resultTitle.color = isCorrect ? Color.green : Color.red;

            StartCoroutine(AnimatePanelOpen());
        });
    }

    private IEnumerator AnimatePanelOpen()
    {
        _feedbackPanel.SetActive(true);
        _feedbackPanel.transform.localScale = Vector3.zero; 
        float timer = 0f;
        while (timer < 0.4f)
        {
            timer += Time.deltaTime;
            float t = timer / 0.4f;
            float scale = Mathf.Sin(t * Mathf.PI * (0.5f + 1.5f * t)) * 1.05f; 
            if (scale > 1.1f) scale = 1.0f; 
            _feedbackPanel.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        _feedbackPanel.transform.localScale = Vector3.one;
    }

    private void OnNextClicked()
    {
        _feedbackPanel.SetActive(false);
        _mikoController.ResetPosition();
        GameEvents.OnNextQuestionRequest?.Invoke();
    }

    // --- LOGIKA ENDING KESEHATAN (UPDATED) ---
    private void ShowEndScreen(bool isWin, int score)
    {
        _endPanel.SetActive(true);
        _gameplayPanel.SetActive(false);
        _feedbackPanel.SetActive(false);
        _pausePanel.SetActive(false); 
        _pauseButton.gameObject.SetActive(false);

        _endScoreText.text = $"Kesehatan Miko: {score * 10}%"; 

        if (isWin) 
        {
            // MENANG (Sehat)
            _endTitleText.text = "MIKO SEHAT & KUAT!";
            _endTitleText.color = Color.green;
            _endScoreText.text += "\n\nWah, terima kasih! Berkat pilihan makananmu, Miko jadi lincah dan siap bertualang lagi!";
        } 
        else 
        {
            // KALAH (Sakit)
            _endTitleText.text = "ADUH... SAKIT PERUT";
            _endTitleText.color = Color.red;
            _endScoreText.text += "\n\nMiko kebanyakan makan sembarangan... Perutnya melilit dan butuh istirahat.";
        }
    }
}