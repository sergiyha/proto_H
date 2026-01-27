using Steamworks;
using UnityEngine;

public class SteamData : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.LogError( SteamUser.GetSteamID());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
