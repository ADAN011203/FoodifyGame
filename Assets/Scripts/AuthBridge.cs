using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;


public class AuthBridge : MonoBehaviour
{
    // Importa las funciones del .jslib
    [DllImport("__Internal")]
    private static extern string GetTokenFromLocalStorage();


    [DllImport("__Internal")]
    private static extern string GetUserIdFromLocalStorage();


    [DllImport("__Internal")]
    private static extern void SaveScoreToLocalStorage(int score);


    public static string token { get; private set; }
    public static string userId { get; private set; }


    void Awake()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            token = GetTokenFromLocalStorage();
            userId = GetUserIdFromLocalStorage();
        #else
            // En el editor de Unity usa valores de prueba
            token = "test-token-dev";
            userId = "1";
        #endif


        Debug.Log("Token recibido: " + token);
        Debug.Log("UserId: " + userId);
    }


    public static void ReportScore(int score)
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            SaveScoreToLocalStorage(score);
        #endif
    }
}
