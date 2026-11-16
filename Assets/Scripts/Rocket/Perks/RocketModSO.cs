using UnityEngine;

public abstract class RocketModSO : ScriptableObject
{
    public string ModName;
    [TextArea(5,5)]
    public string Description;
    public Sprite Icon;
}
