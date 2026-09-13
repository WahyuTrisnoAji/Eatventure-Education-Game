using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Gudang Makanan (Isi 10 vs 10)")]
    [SerializeField] private List<FoodData> _healthyPool;  
    [SerializeField] private List<FoodData> _unhealthyPool; 
    
    private List<FoodData> _shuffledHealthy;
    private List<FoodData> _shuffledUnhealthy;

    private int _currentIndex = 0;
    private int _currentScore = 0;

    private void OnEnable() 
    {
        GameEvents.OnNextQuestionRequest += NextQuestion;
        GameEvents.OnFoodSelected += CountScore; 
    }

    private void OnDisable() 
    {
        GameEvents.OnNextQuestionRequest -= NextQuestion;
        GameEvents.OnFoodSelected -= CountScore;
    }

    public void StartGameSequence()
    {
        _currentIndex = 0;
        _currentScore = 0; 

        _shuffledHealthy = new List<FoodData>(_healthyPool);
        _shuffledUnhealthy = new List<FoodData>(_unhealthyPool);

        ShuffleList(_shuffledHealthy);
        ShuffleList(_shuffledUnhealthy);

        LoadQuestion();
    }

    public void ReloadScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void CountScore(bool isCorrect, string feedback)
    {
        if (isCorrect) _currentScore++;
    }

    private void LoadQuestion()
    {
        int maxQuestions = Mathf.Min(_shuffledHealthy.Count, _shuffledUnhealthy.Count);

        if (_currentIndex < maxQuestions)
        {
            var ui = FindObjectOfType<UIManager>();
            if (ui != null)
            {
                ui.UpdateStageUI(_currentIndex + 1, maxQuestions); 

                FoodData foodA = _shuffledHealthy[_currentIndex];
                FoodData foodB = _shuffledUnhealthy[_currentIndex];

                if (Random.value > 0.5f) ui.SetupButtons(foodA, foodB);
                else ui.SetupButtons(foodB, foodA);
            }
        }
        else
        {
            bool isWin = _currentScore > (maxQuestions / 2);
            GameEvents.OnGameFinished?.Invoke(isWin, _currentScore);
        }
    }

    private void NextQuestion()
    {
        _currentIndex++;
        LoadQuestion();
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}