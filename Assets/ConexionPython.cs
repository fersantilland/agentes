using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

public class ConexionPython : MonoBehaviour
{
    public GameObject carroPrefab;
    public Transform escenario;
    public float escalaCarro = 0.85f;
    public float intervalo = 0.25f;

    TcpClient cliente;
    NetworkStream stream;
    string pendiente = "";
    byte[] buffer = new byte[16384];
    Dictionary<int, GameObject> carros = new Dictionary<int, GameObject>();
    Dictionary<int, Vector3> destinos = new Dictionary<int, Vector3>();
    Dictionary<int, Quaternion> giros = new Dictionary<int, Quaternion>();
    // Posicion y rotacion al recibir el nuevo destino.
    Dictionary<int, Vector3> origenes = new Dictionary<int, Vector3>();
    Dictionary<int, Quaternion> rotacionesIniciales = new Dictionary<int, Quaternion>();
    float tiempoMovimiento = 0f;
    HashSet<string> avisosLuces = new HashSet<string>();

    [Serializable]
    public class AutoDatos
    {
        public int id;
        public float x, z, angulo;
    }
    [Serializable]
    public class LuzDatos
    {
        public string nombre, estado;
    }
    [Serializable]
    public class Cuadro
    {
        public int t;
        public AutoDatos[] autos;
        public LuzDatos[] luces;
    }

    void Start()
    {
        if (carroPrefab == null || escenario == null)
        {
            Debug.LogError("Asigna Carro Prefab y Escenario en el Inspector.");
            enabled = false;
            return;
        }
        try
        {
            cliente = new TcpClient("127.0.0.1", 5000);
            stream = cliente.GetStream();
            Debug.Log("Conectado a Python");
        }
        catch (SocketException e)
        {
            Debug.LogError("Inicia Python antes de Play: " + e.Message);
            enabled = false;
        }
    }

    void Update()
    {
        // TCP puede entregar una linea en varios paquetes.
        // Leemos solo los bytes disponibles, sin esperar en Update.
        try
        {
            while (stream != null && stream.DataAvailable)
            {
                int n = stream.Read(buffer, 0, buffer.Length);
                if (n == 0) break;
                pendiente += Encoding.ASCII.GetString(buffer, 0, n);
                int fin = pendiente.IndexOf('\n');
                while (fin >= 0)
                {
                    string linea = pendiente.Substring(0, fin);
                    pendiente = pendiente.Substring(fin + 1);
                    Cuadro cuadro = JsonUtility.FromJson<Cuadro>(linea);
                    Aplicar(cuadro);
                    fin = pendiente.IndexOf('\n');
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Conexion terminada: " + e.Message);
            Cerrar();
        }
        // Interpolar durante todo el intervalo entre mensajes de Python.
        tiempoMovimiento += Time.deltaTime;
        float t = Mathf.Clamp01(tiempoMovimiento / Mathf.Max(0.01f, intervalo));
        foreach (int id in carros.Keys)
        {
            Transform auto = carros[id].transform;
            auto.position = Vector3.Lerp(origenes[id], destinos[id], t);
            auto.rotation = Quaternion.Slerp(rotacionesIniciales[id], giros[id], t);
        }
    }

    void Aplicar(Cuadro cuadro)
    {
        if (cuadro == null || cuadro.autos == null || cuadro.luces == null) return;
        tiempoMovimiento = 0f;
        HashSet<int> presentes = new HashSet<int>();
        foreach (AutoDatos dato in cuadro.autos)
        {
            presentes.Add(dato.id);
            Vector3 posicion = new Vector3(dato.x, 0.12f, dato.z);
            Quaternion rotacion = Quaternion.Euler(0, dato.angulo, 0);
            if (!carros.ContainsKey(dato.id))
            {
                GameObject auto = Instantiate(carroPrefab, posicion, rotacion);
                auto.name = "Auto " + dato.id;
                auto.transform.localScale = Vector3.one * escalaCarro;
                Carro modelo = auto.GetComponent<Carro>();
                if (modelo != null)
                    modelo.colorCarro = Color.HSVToRGB((dato.id * 0.618f) % 1f, 0.65f, 0.85f);
                carros.Add(dato.id, auto);
            }
            // Guardar el punto actual antes de actualizar el destino.
            origenes[dato.id] = carros[dato.id].transform.position;
            rotacionesIniciales[dato.id] = carros[dato.id].transform.rotation;
            destinos[dato.id] = posicion;
            giros[dato.id] = rotacion;
        }
        // Destruir solo los autos que Python ya retiro de la red.
        List<int> retirar = new List<int>();
        foreach (int id in carros.Keys)
            if (!presentes.Contains(id)) retirar.Add(id);
        foreach (int id in retirar)
        {
            Destroy(carros[id]);
            carros.Remove(id);
            destinos.Remove(id);
            giros.Remove(id);
            origenes.Remove(id);
            rotacionesIniciales.Remove(id);
        }
        foreach (LuzDatos luz in cuadro.luces)
            CambiarLuz(luz.nombre, luz.estado);
    }

    // Primero apagamos las tres luces y luego encendemos solo una.
    void CambiarLuz(string nombre, string estado)
    {
        Pintar(nombre + " rojo", Color.red, false);
        Pintar(nombre + " amarillo", Color.yellow, false);
        Pintar(nombre + " verde", Color.green, false);

        if (estado == "verde")
            Pintar(nombre + " verde", Color.green, true);
        else if (estado == "amarillo")
            Pintar(nombre + " amarillo", Color.yellow, true);
        else
            Pintar(nombre + " rojo", Color.red, true);
    }

    void Pintar(string nombre, Color color, bool encendida)
    {
        int encontrados = 0;
        // Revisar todos los hijos: Find solo devuelve el primero
        // si hay dos luces con el mismo nombre despues de un merge.
        foreach (Transform esfera in escenario)
        {
            if (esfera.name != nombre) continue;
            Renderer r = esfera.GetComponent<Renderer>();
            if (r == null) continue;
            encontrados++;
            r.enabled = encendida;
            if (encendida) r.material.color = color;
        }
        if (encontrados != 1 && avisosLuces.Add(nombre))
            Debug.LogWarning("Luz " + nombre + ": se encontraron " + encontrados
                + " objetos (deberia existir uno). Revisa Escenario.");
    }

    void Cerrar()
    {
        if (stream != null) stream.Close();
        if (cliente != null) cliente.Close();
        stream = null;
    }
    void OnDestroy() { Cerrar(); }
}
