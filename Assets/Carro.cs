using UnityEngine;

public class Carro : MonoBehaviour
{
    public Color colorCarro = new Color(0.15f, 0.45f, 0.8f);

    void Start()
    {
        Color vidrio = new Color(0.22f, 0.38f, 0.48f);

        // Carroceria y cabina. El frente apunta hacia Z positivo.
        Figura("Carroceria", PrimitiveType.Cube,
            new Vector3(0, 0.65f, 0), new Vector3(1.8f, 0.6f, 4), colorCarro);
        Figura("Cabina", PrimitiveType.Cube,
            new Vector3(0, 1.18f, -0.25f), new Vector3(1.5f, 0.55f, 2), vidrio);
        Figura("Techo", PrimitiveType.Cube,
            new Vector3(0, 1.48f, -0.25f), new Vector3(1.55f, 0.12f, 1.9f), colorCarro);

        // Cuatro ruedas.
        Rueda(-0.86f, 1.25f);
        Rueda(0.86f, 1.25f);
        Rueda(-0.86f, -1.25f);
        Rueda(0.86f, -1.25f);

        // Faros delanteros y luces traseras.
        Figura("Faro izquierdo", PrimitiveType.Cube,
            new Vector3(-0.58f, 0.68f, 2.01f), new Vector3(0.4f, 0.22f, 0.1f), Color.white);
        Figura("Faro derecho", PrimitiveType.Cube,
            new Vector3(0.58f, 0.68f, 2.01f), new Vector3(0.4f, 0.22f, 0.1f), Color.white);
        Figura("Luz trasera izquierda", PrimitiveType.Cube,
            new Vector3(-0.58f, 0.68f, -2.01f), new Vector3(0.4f, 0.22f, 0.1f), Color.red);
        Figura("Luz trasera derecha", PrimitiveType.Cube,
            new Vector3(0.58f, 0.68f, -2.01f), new Vector3(0.4f, 0.22f, 0.1f), Color.red);
    }

    void Rueda(float x, float z)
    {
        GameObject rueda = Figura("Rueda", PrimitiveType.Cylinder,
            new Vector3(x, 0.37f, z), new Vector3(0.74f, 0.16f, 0.74f), Color.black);
        rueda.transform.localRotation = Quaternion.Euler(0, 0, 90);
    }

    GameObject Figura(string nombre, PrimitiveType tipo, Vector3 posicion,
        Vector3 escala, Color color)
    {
        GameObject objeto = GameObject.CreatePrimitive(tipo);
        objeto.name = nombre;
        objeto.transform.SetParent(transform, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = escala;
        objeto.GetComponent<Renderer>().material.color = color;
        return objeto;
    }
}
