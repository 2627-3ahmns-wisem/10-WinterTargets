using UnityEngine;

[System.Serializable]
public class TargetType
{
    public string name;
    public int points;
    public bool isPowerUp;
    public Sprite sprite;
    public AudioClip hitSound;

    public TargetType(string name, int points, bool isPowerUp = false)
    {
        this.name = name;
        this.points = points;
        this.isPowerUp = isPowerUp;
    }
}
