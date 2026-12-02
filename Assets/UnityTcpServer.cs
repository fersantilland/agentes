using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class UnityTcpServer : MonoBehaviour
{
    private readonly ConcurrentQueue<string> messages = new ConcurrentQueue<string>();
    private TcpListener listener;
    private TcpClient client;
    private Thread thread;
    private volatile bool stopping;

    [Tooltip("Si se deja vacío, se agrega uno automáticamente a este objeto.")]
    public SimuladorTrafico simulador;
    public bool mostrarMensajes = false;

    void Start()
    {
        listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();

        thread = new Thread(Listen);
        thread.IsBackground = true;
        thread.Start();

        Debug.Log("Esperando conexión TCP en el puerto 5000...");
    }

    void Listen()
    {
        while (!stopping)
        {
            try
            {
                client = listener.AcceptTcpClient();

                using (var reader = new StreamReader(client.GetStream(), Encoding.UTF8))
                {
                    string line;
                    while (!stopping && (line = reader.ReadLine()) != null)
                        messages.Enqueue(line);
                }

                client.Close();
            }
            catch (SocketException e)
            {
                if (!stopping) Debug.LogError("Error TCP: " + e.Message);
                return;
            }
            catch (IOException e)
            {
                if (!stopping) Debug.LogError("Error leyendo TCP: " + e.Message);
            }
        }
    }

    void Update()
    {
        string message;
        while (messages.TryDequeue(out message))
        {
            if (mostrarMensajes) Debug.Log("Recibido: " + message);

            if (simulador == null)
            {
                simulador = FindFirstObjectByType<SimuladorTrafico>();
                if (simulador == null) simulador = gameObject.AddComponent<SimuladorTrafico>();
            }
            simulador.AplicarMensaje(message);
        }
    }

    void OnDestroy()
    {
        stopping = true;
        if (client != null) client.Close();
        if (listener != null) listener.Stop();
    }
}