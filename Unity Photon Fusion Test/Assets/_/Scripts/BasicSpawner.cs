using Fusion;
using UnityEngine;

public class BasicSpawner : SimulationBehaviour, IPlayerJoined
{
    [SerializeField] private GameObject playerPrefab;

    
    public void PlayerJoined(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            Debug.Log($"Player {player.PlayerId} has joining. Spawning");
            Runner.Spawn(playerPrefab, new Vector3(0,1,0), Quaternion.identity, player);
        }
    }
}
