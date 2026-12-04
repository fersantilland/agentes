using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    public bool seguirCarro = false;
    public Transform objetivo;
    public float distancia = 6f;
    public float altura = 3f;
    public float suavidad = 5f;

    Camera camara;
    Vector3 posicionOriginal;
    Quaternion rotacionOriginal;
    bool ortograficaOriginal;
    float fovOriginal;
    bool enSeguimiento;
    Transform objetivoAnterior;

    void Start()
    {
        camara = GetComponent<Camera>();
        if (camara == null)
        {
            Debug.LogError("Agrega CamaraSeguimiento a Main Camera.");
            enabled = false;
            return;
        }
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
        ortograficaOriginal = camara.orthographic;
        fovOriginal = camara.fieldOfView;
    }

    void LateUpdate()
    {
        // Regresar a la vista panoramica.
        if (!seguirCarro)
        {
            if (enSeguimiento)
            {
                transform.position = posicionOriginal;
                transform.rotation = rotacionOriginal;
                camara.orthographic = ortograficaOriginal;
                camara.fieldOfView = fovOriginal;
                enSeguimiento = false;
                objetivoAnterior = null;
            }
            return;
        }

        // Buscar otro auto si el anterior ya salio de la red.
        if (objetivo == null)
        {
            Carro[] carros = FindObjectsOfType<Carro>();
            if (carros.Length == 0) return;
            objetivo = carros[0].transform;
        }

        // Ubicar la camara arriba y detras del auto.
        Vector3 posicion = objetivo.position
            - objetivo.forward * distancia + Vector3.up * altura;

        camara.orthographic = false;
        camara.fieldOfView = 60f;
        if (!enSeguimiento || objetivoAnterior != objetivo)
            transform.position = posicion;
        else
            transform.position = Vector3.Lerp(transform.position,
                posicion, Mathf.Clamp01(Time.deltaTime * suavidad));

        // Mirar ligeramente hacia adelante para ver el camino.
        transform.LookAt(objetivo.position + objetivo.forward * 2f
            + Vector3.up * 0.5f);

        objetivoAnterior = objetivo;
        enSeguimiento = true;
    }
}
