using System.Collections.Generic;
using UnityEngine;

// Formato de los mensajes que manda Python (un JSON por línea).
[System.Serializable] public class AutoMsg { public int id; public float x; public float y; }
[System.Serializable] public class LuzMsg { public string cruce; public string fase; public string estado; }
[System.Serializable] public class PlanMsg { public string cruce; public int plan; }
[System.Serializable] public class CuadroMsg { public int t; public int salidas; public int meta; public AutoMsg[] autos; public LuzMsg[] luces; public PlanMsg[] plan; }

// Mueve los carritos y cambia los semáforos con los datos de la simulación de Python.
public class SimuladorTrafico : MonoBehaviour
{
    [Tooltip("Opcional. Si se deja vacío, se crea un carrito con el script Carro.")]
    public GameObject prefabCarro;

    [Header("Python ya manda coordenadas de Unity (pos_unity), por eso la escala es 1")]
    public float escalaX = 1f;
    public float escalaZ = 1f;
    public float escalaCarro = 0.6f;

    [Tooltip("Segundos entre mensajes de Python. Se mide solo; no hace falta cambiarlo.")]
    public float duracionPaso = 0.4f;
    float horaUltimoMensaje = -1;

    public int tiempoSimulacion;
    public int autosQueSalieron;
    public int metaAutos;

    class AutoVisual
    {
        public GameObject objeto;
        public Vector3 desde, hacia;
    }

    readonly Dictionary<int, AutoVisual> autos = new Dictionary<int, AutoVisual>();
    float tiempoDesdeMensaje;

    // Qué semáforos de EscenarioCruces pertenecen a cada cruce y fase.
    static readonly Dictionary<string, string[]> semaforosPorFase = new Dictionary<string, string[]>
    {
        { "1_principal",   new[] { "01 Del Estado", "01 Garcia Roel" } },
        { "1_transversal", new[] { "01 Garza NO", "01 Garza SE" } },
        { "2_principal",   new[] { "02 Garcia Roel O", "02 Garcia Roel E" } },
        { "2_transversal", new[] { "02 Junco NO", "02 Junco SE" } },
        { "A_principal",   new[] { "03a Garcia Roel O", "03a Garcia Roel E" } },
        { "A_transversal", new[] { "03a Ahuehuetes NO" } },
        { "B_principal",   new[] { "03b Garcia Roel O", "03b Garcia Roel E" } },
        { "B_transversal", new[] { "03b Nogales NO" } },
        { "4_principal",   new[] { "04 Garcia Roel", "04 Covarrubias" } },
        { "4_transversal", new[] { "04 Jesus Cantu", "04 Luis Elizondo" } },
        { "5_principal",   new[] { "05 Covarrubias O" } },
        { "5_transversal", new[] { "05 Independencia", "05 Primavera SE" } },
    };

    static readonly Color apagado = new Color(0.15f, 0.15f, 0.15f);
    readonly Dictionary<string, Renderer> focos = new Dictionary<string, Renderer>();

    public void AplicarMensaje(string json)
    {
        CuadroMsg cuadro;
        try { cuadro = JsonUtility.FromJson<CuadroMsg>(json); }
        catch (System.Exception e)
        {
            Debug.LogWarning("Mensaje no válido: " + e.Message);
            return;
        }
        if (cuadro == null) return;

        // Medir cada cuánto llegan los mensajes (PAUSA_UNITY en Python).
        float intervalo = Time.time - horaUltimoMensaje;
        if (horaUltimoMensaje >= 0 && intervalo > 0.02f && intervalo < 5f)
            duracionPaso = Mathf.Lerp(duracionPaso, intervalo, 0.3f);
        horaUltimoMensaje = Time.time;

        tiempoSimulacion = cuadro.t;
        autosQueSalieron = cuadro.salidas;
        metaAutos = cuadro.meta;
        ActualizarAutos(cuadro.autos ?? new AutoMsg[0]);
        ActualizarSemaforos(cuadro.luces ?? new LuzMsg[0]);
        tiempoDesdeMensaje = 0;
    }

    void ActualizarAutos(AutoMsg[] lista)
    {
        var vistos = new HashSet<int>();
        foreach (AutoMsg a in lista)
        {
            vistos.Add(a.id);
            Vector3 destino = new Vector3(a.x * escalaX, 0, a.y * escalaZ);

            if (!autos.TryGetValue(a.id, out AutoVisual auto))
            {
                auto = new AutoVisual { objeto = CrearCarro(a.id, destino), hacia = destino };
                autos[a.id] = auto;
            }
            auto.desde = auto.objeto.transform.position;
            auto.hacia = destino;
        }

        // Los autos que ya no vienen en el mensaje salieron de la red.
        var salieron = new List<int>();
        foreach (var par in autos)
            if (!vistos.Contains(par.Key)) salieron.Add(par.Key);
        foreach (int id in salieron)
        {
            Destroy(autos[id].objeto);
            autos.Remove(id);
        }
    }

    GameObject CrearCarro(int id, Vector3 posicion)
    {
        GameObject carro = prefabCarro != null
            ? Instantiate(prefabCarro, posicion, Quaternion.identity, transform)
            : new GameObject();
        carro.name = "Carro " + id;
        carro.transform.SetParent(transform, true);
        carro.transform.position = posicion;
        carro.transform.localScale = Vector3.one * escalaCarro;

        // El script Carro arma la figura en su Start, así que el color se puede cambiar aquí.
        Carro figura = carro.GetComponent<Carro>();
        if (figura == null) figura = carro.AddComponent<Carro>();
        figura.colorCarro = Color.HSVToRGB(Random.value, 0.65f, 0.85f);
        return carro;
    }

    void Update()
    {
        tiempoDesdeMensaje += Time.deltaTime;
        float k = Mathf.Clamp01(tiempoDesdeMensaje / duracionPaso);

        foreach (AutoVisual auto in autos.Values)
        {
            Transform tr = auto.objeto.transform;
            tr.position = Vector3.Lerp(auto.desde, auto.hacia, k);

            Vector3 direccion = auto.hacia - auto.desde;
            if (direccion.sqrMagnitude > 0.01f)
                tr.rotation = Quaternion.Slerp(tr.rotation, Quaternion.LookRotation(direccion), 10 * Time.deltaTime);
        }
    }

    // Contador en la esquina de la pantalla.
    GUIStyle estiloTexto;
    void OnGUI()
    {
        if (horaUltimoMensaje < 0) return;
        if (estiloTexto == null)
            estiloTexto = new GUIStyle(GUI.skin.box) { fontSize = 20, alignment = TextAnchor.MiddleLeft };

        string texto = $"  Tiempo: {tiempoSimulacion / 60:00}:{tiempoSimulacion % 60:00}" +
                       $"\n  Autos que terminaron: {autosQueSalieron} / {metaAutos}" +
                       $"\n  Autos en la red: {autos.Count}";
        if (metaAutos > 0 && autosQueSalieron >= metaAutos)
            texto += "\n  ¡Simulación terminada!";
        GUI.Box(new Rect(10, 10, 360, texto.Split('\n').Length * 30 + 10), texto, estiloTexto);
    }

    void ActualizarSemaforos(LuzMsg[] luces)
    {
        foreach (LuzMsg luz in luces)
        {
            if (!semaforosPorFase.TryGetValue(luz.cruce + "_" + luz.fase, out string[] semaforos))
                continue;

            foreach (string semaforo in semaforos)
            {
                Pintar(semaforo + " rojo", luz.estado == "rojo" ? Color.red : apagado);
                Pintar(semaforo + " amarillo", luz.estado == "amarillo" ? Color.yellow : apagado);
                Pintar(semaforo + " verde", luz.estado == "verde" ? Color.green : apagado);
            }
        }
    }

    void Pintar(string nombreFoco, Color color)
    {
        if (!focos.TryGetValue(nombreFoco, out Renderer foco) || foco == null)
        {
            GameObject objeto = GameObject.Find(nombreFoco);
            if (objeto == null) return;
            foco = objeto.GetComponent<Renderer>();
            focos[nombreFoco] = foco;
        }
        foco.material.color = color;
    }
}
