/*
 * Reference
 * Adapted from: "4 Ways to Interact with Doors in Unity! (Key, Button, Auto, Pressure)" by Code Monkey (YouTube)
 * URL: https://youtu.be/BJ4bNFPuDWA
 * 
 * Modifications: Added a whole array of different colored keys for progression and variety.
 */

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
