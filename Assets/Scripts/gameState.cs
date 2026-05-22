using UnityEngine;

public static class GameState
{
    public static string returnScene;

    public static Vector3 returnPosition;

    public static bool hasReturnData;

    public static Vector3 pendingSpawnPosition;
    public static bool hasPendingSpawn;

    public static bool isEndingSequence;

    public static void SetReturnData(string sceneName, Vector3 spawnPosition)
    {
        returnScene = sceneName;
        returnPosition = spawnPosition;
        hasReturnData = true;
    }

    public static void SetPendingSpawn(Vector3 spawnPosition)
    {
        pendingSpawnPosition = spawnPosition;
        hasPendingSpawn = true;
    }

    public static void ClearPendingSpawn()
    {
        hasPendingSpawn = false;
    }

    public static void ClearAll()
    {
        returnScene = string.Empty;
        returnPosition = Vector3.zero;
        hasReturnData = false;
        pendingSpawnPosition = Vector3.zero;
        hasPendingSpawn = false;
        isEndingSequence = false;
    }
}