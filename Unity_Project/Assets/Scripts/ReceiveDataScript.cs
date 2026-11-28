using WebSocketSharp;
using UnityEngine;
using System.Collections.Generic;

public class ReceiveDataScript : MonoBehaviour
{
    WebSocket ws;

    // Este flag nos indica si la conexión está abierta
    private bool isConnected = false;
    public string data;

    void Start()
    {
        // URL del servidor WebSocket en Glitch
        ws = new WebSocket("ws://magic-peridot-rainbow.glitch.me");  // Cambia esto con tu URL de Glitch

        // Asignar los manejadores de eventos
        ws.OnOpen += (sender, e) =>
        {
            Debug.Log("Conexión establecida.");
            isConnected = true;
        };

        ws.OnClose += (sender, e) =>
        {
            Debug.Log("Conexión cerrada.");
            isConnected = false;
        };

        ws.OnError += (sender, e) =>
        {
            Debug.LogError("Error en WebSocket: " + e.Message);
        };

        ws.OnMessage += (sender, e) =>
        {
            Debug.Log("Mensaje recibido desde el servidor: " + e.Data.ToString());
            data = e.Data.ToString();
            
        };

        // Conectar al servidor WebSocket
        ws.Connect();
    }

    void Update()
    {
        
    }

    // Al salir de la aplicación, cerramos la conexión
    void OnApplicationQuit()
    {
        if (ws != null)
        {
            ws.Close();
            Debug.Log("Conexión cerrada al salir.");
        }
    }
}

