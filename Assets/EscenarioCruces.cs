using UnityEngine;

public class EscenarioCruces : MonoBehaviour
{
    Color asfalto = new Color(0.25f, 0.25f, 0.25f);
    Color pasto = new Color(0.48f, 0.65f, 0.38f);
    Color concreto = new Color(0.75f, 0.75f, 0.75f);

    void Start()
    {
        // El suelo y las coordenadas de los cruces (X, Y, Z).
        Figura("Suelo", PrimitiveType.Cube, new Vector3(125, -0.2f, 22),
            new Vector3(450, 0.4f, 260), pasto);

        Vector3 c1 = new Vector3(0, 0, 0);
        Vector3 c2 = new Vector3(55, 0, 48);
        Vector3 c3a = new Vector3(90, 0, 56);
        Vector3 c3b = new Vector3(109, 0, 58);
        Vector3 c4 = new Vector3(176, 0, 38);
        Vector3 c5 = new Vector3(243, 0, 18);

        // Corredor principal.
        Calle("Garcia Roel 01-02", c1, c2, 9);
        Calle("Garcia Roel 02-03a", c2, c3a, 9);
        Calle("Garcia Roel 03a-03b", c3a, c3b, 9);
        Calle("Garcia Roel 03b-04", c3b, c4, 9);
        Calle("Covarrubias 04-05", c4, c5, 9);

        // Cruce 01: glorieta Garza Sada.
        Acceso("01 Garza NO", c1, new Vector3(-33, 0, 63), 6, 13);
        Calle("01 Garza SE", c1, new Vector3(25.5f, 0, -54), 6);
        Acceso("01 Del Estado", c1, new Vector3(-48, 0, -39), 9, 13);
        Semaforo("01 Garcia Roel", c1, c2, 9, 13);
        Figura("01 Glorieta", PrimitiveType.Cylinder, c1 + new Vector3(0, 0.06f, 0),
            new Vector3(22, 0.06f, 22), asfalto);
        Figura("01 Borde isla", PrimitiveType.Cylinder, c1 + new Vector3(0, 0.15f, 0),
            new Vector3(12, 0.12f, 12), concreto);
        Figura("01 Isla central", PrimitiveType.Cylinder, c1 + new Vector3(0, 0.25f, 0),
            new Vector3(11, 0.10f, 11), pasto);

        // Cruce 02: Junco de la Vega.
        Acceso("02 Junco NO", c2, new Vector3(13, 0, 90), 9, 8);
        Acceso("02 Junco SE", c2, new Vector3(92.5f, 0, 6), 9, 8);
        Semaforo("02 Garcia Roel O", c2, c1, 9, 8);
        Semaforo("02 Garcia Roel E", c2, c3a, 9, 8);

        // Cruce 03a: Ahuehuetes.
        Acceso("03a Ahuehuetes NO", c3a, new Vector3(60, 0, 90.5f), 5, 7);
        Calle("03a Ahuehuetes SE", c3a, new Vector3(118.5f, 0, 23), 5);
        Semaforo("03a Garcia Roel O", c3a, c2, 9, 7);
        Semaforo("03a Garcia Roel E", c3a, c3b, 9, 4.5f);

        // Cruce 03b: Los Nogales.
        Acceso("03b Nogales NO", c3b, new Vector3(83.5f, 0, 95.5f), 5, 7);
        Calle("03b Nogales SE", c3b, new Vector3(137.5f, 0, 22), 5);
        Semaforo("03b Garcia Roel O", c3b, c3a, 9, 4.5f);
        Semaforo("03b Garcia Roel E", c3b, c4, 9, 7);

        // Cruce 04: Jesus Cantu y Luis Elizondo.
        Acceso("04 Jesus Cantu", c4, new Vector3(176, 0, 99.5f), 9, 8);
        Acceso("04 Luis Elizondo", c4, new Vector3(141.5f, 0, -17.5f), 9, 8);
        Semaforo("04 Garcia Roel", c4, c3b, 9, 8);
        Semaforo("04 Covarrubias", c4, c5, 9, 8);

        // Cruce 05: Independencia y Primavera.
        Calle("05 Independencia", c5, new Vector3(240, 0, 70.5f), 5);
        Calle("05 Salida SO", c5, new Vector3(216, 0, -33), 5);
        Acceso("05 Primavera SE", c5, new Vector3(271.5f, 0, -33), 5, 8);
        Acceso("05 Covarrubias E", c5, new Vector3(300, 0, 30), 9, 8);
        Semaforo("05 Covarrubias O", c5, c4, 9, 8);
    }

    // Crear una figura, igual que en el ejemplo de primitivas.
    GameObject Figura(string nombre, PrimitiveType tipo, Vector3 posicion,
        Vector3 escala, Color color)
    {
        GameObject objeto = GameObject.CreatePrimitive(tipo);
        objeto.name = nombre;
        objeto.transform.position = posicion;
        objeto.transform.localScale = escala;
        objeto.GetComponent<Renderer>().material.color = color;
        objeto.transform.SetParent(transform);
        return objeto;
    }

    // Crear una calle entre dos puntos.
    void Calle(string nombre, Vector3 inicio, Vector3 fin, float ancho)
    {
        Vector3 centro = (inicio + fin) / 2;
        float largo = Vector3.Distance(inicio, fin);
        Vector3 direccion = (fin - inicio).normalized;

        GameObject calle = Figura(nombre, PrimitiveType.Cube,
            centro + new Vector3(0, 0.05f, 0), new Vector3(ancho, 0.10f, largo), asfalto);
        calle.transform.rotation = Quaternion.LookRotation(direccion);

        // Lineas centrales en las calles principales.
        if (ancho >= 9)
        {
            for (float d = 13; d < largo - 13; d += 6)
            {
                GameObject linea = Figura(nombre + " linea", PrimitiveType.Cube,
                    inicio + direccion * d + new Vector3(0, 0.12f, 0),
                    new Vector3(0.15f, 0.02f, 3), Color.white);
                linea.transform.rotation = calle.transform.rotation;
            }
        }
    }

    // Una calle lateral con su semaforo.
    void Acceso(string nombre, Vector3 cruce, Vector3 extremo, float ancho, float distancia)
    {
        Calle(nombre, cruce, extremo, ancho);
        Semaforo(nombre, cruce, extremo, ancho, distancia);
    }

    // Luces independientes: ConexionPython cambia su color.
    void Semaforo(string nombre, Vector3 cruce, Vector3 extremo, float ancho, float distancia)
    {
        Vector3 dir = (extremo - cruce).normalized;
        Vector3 lado = new Vector3(-dir.z, 0, dir.x);
        Vector3 pos = cruce + dir * distancia + lado * (ancho / 2 + 0.6f);

        Figura(nombre + " poste", PrimitiveType.Cube, pos + new Vector3(0, 1.5f, 0),
            new Vector3(0.2f, 3, 0.2f), Color.black);
        GameObject caja = Figura(nombre + " semaforo", PrimitiveType.Cube,
            pos + new Vector3(0, 3.3f, 0), new Vector3(0.65f, 1.3f, 0.45f), Color.black);
        caja.transform.rotation = Quaternion.LookRotation(dir);

        Vector3 frente = pos + dir * 0.25f;
        Figura(nombre + " rojo", PrimitiveType.Sphere, frente + new Vector3(0, 3.7f, 0),
            new Vector3(0.3f, 0.3f, 0.3f), Color.red);
        Figura(nombre + " amarillo", PrimitiveType.Sphere, frente + new Vector3(0, 3.3f, 0),
            new Vector3(0.3f, 0.3f, 0.3f), new Color(0.18f, 0.18f, 0.18f));
        Figura(nombre + " verde", PrimitiveType.Sphere, frente + new Vector3(0, 2.9f, 0),
            new Vector3(0.3f, 0.3f, 0.3f), new Color(0.18f, 0.18f, 0.18f));
    }
}
