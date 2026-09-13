using UnityEngine;

[CreateAssetMenu(fileName = "NewFood", menuName = "Eatventure/Food Data")]
public class FoodData : ScriptableObject
{
    public string FoodName;
    public Sprite Icon;
    public bool IsHealthy; 
    [TextArea] public string FeedbackText; 
}
