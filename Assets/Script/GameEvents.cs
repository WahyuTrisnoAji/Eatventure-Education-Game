using System;

public static class GameEvents
{
    public static Action<bool, string> OnFoodSelected;
    public static Action OnNextQuestionRequest;
    
    public static Action<bool, int> OnGameFinished; 
}