using UnityEngine;

[System.Serializable]
public class TargetType
{
    public string name;
    public int points;
    public Sprite sprite;
    public AudioClip hitSound;

    public TargetType(string name, int points)
    {
        this.name = name;
        this.points = points;
    }
}
