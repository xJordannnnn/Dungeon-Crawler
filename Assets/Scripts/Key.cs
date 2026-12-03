using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private KeyType keyType;
    public enum KeyType
    {
        Red,
        Blue,
        Green,
        Yellow,
        Purple,
        White,
        Ghost,
        Black

    }

    public KeyType GetKeyType()
    {
        return keyType;
    }
}
