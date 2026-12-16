/*
 * Reference
 * Adapted from: "4 Ways to Interact with Doors in Unity! (Key, Button, Auto, Pressure)" by Code Monkey (YouTube)
 * URL: https://youtu.be/BJ4bNFPuDWA
 * 
 * Modifications: None.
 */

using UnityEngine;
using UnityEngine.UIElements;

public class KeyDoor : MonoBehaviour
{

    [SerializeField] private Key.KeyType keyType;

    public Key.KeyType GetKeyType()
    {
        return keyType;
    }

    public void OpenDoor()
    {
        gameObject.SetActive(false);
    }

}
