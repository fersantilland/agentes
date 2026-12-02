using UnityEngine;

public class DecoracionCiudad : MonoBehaviour
{
    // Opcionales: si no se asignan, se crean con primitivas.
    public GameObject edificioPrefab;
    public GameObject arbolPrefab;

    Color concreto = new Color(0.78f, 0.77f, 0.73f);
    Color vidrio = new Color(0.22f, 0.53f, 0.60f);
    Color oscuro = new Color(0.16f, 0.18f, 0.19f);
    Color verde = new Color(0.28f, 0.49f, 0.24f);

    void Start()
    {
        // Entrada del Tec: lado interior del campus.
        TorreTec("Tec torre clara", 31, 6, -18, concreto);
        TorreTec("Tec torre vidrio", 47, 9, 18, vidrio);
        Mural(21, -10);

        // Comercios del lado opuesto de la glorieta.
        Tienda(-26, 6);
        Farmacia(-33, 20);
        Estacionamiento(-39, 5);

        // Edificios genericos alrededor del corredor.
        Edificio(-34, 40, 12, 15, 10);
        Edificio(-3, 34, 10, 8, 10);
        Edificio(4, 50, 12, 10, 10);
        Edificio(17, 64, 10, 9, 10);
        Edificio(45, 80, 12, 11, 10);
        Edificio(47, 100, 10, 8, 8);
        Edificio(109, 82, 10, 8, 9);
        Edificio(131, 77, 15, 12, 11);
        Edificio(153, 69, 14, 8, 10);
        Edificio(195, 67, 12, 10, 12);
        Edificio(216, 61, 12, 13, 10);
        Edificio(263, 56, 13, 9, 12);
        Edificio(286, 46, 10, 12, 10);
        Edificio(286, -1, 12, 8, 11);
        Edificio(243, -29, 12, 9, 10);
        Edificio(208, -8, 12, 10, 10);
        Edificio(187, 4, 12, 13, 10);
        Edificio(126, -12, 12, 8, 10);
        Edificio(109, 9, 13, 9, 10);
        Edificio(87, -6, 13, 8, 10);
        Edificio(59, -11, 12, 8, 10);
        Edificio(39, -29, 12, 10, 10);
        Edificio(-17, -34, 12, 8, 10);

        // Arboles: dos filas sencillas y algunos puntos de la glorieta.
        for (int i = 0; i < 10; i++)
        {
            Arbol(29 + i * 5, -18);
            Arbol(123 + i * 5, 91);
        }
        Arbol(16, 2);
        Arbol(22, 9);
        Arbol(57, 4);
        Arbol(-16, 12);
        Arbol(-17, 21);
        Arbol(-44, 17);
        Arbol(-8, -20);
        Arbol(-1, -26);
        Arbol(190, 50);
        Arbol(220, 39);
        Arbol(270, 35);
    }

    // Agrupar las piezas para poder mover todo el edificio junto.
    GameObject Grupo(string nombre, float x, float z)
    {
        GameObject grupo = new GameObject(nombre);
        grupo.transform.SetParent(transform);
        grupo.transform.position = new Vector3(x, 0.1f, z);
        return grupo;
    }

    // Igual que Primitives.cs: crear, posicionar y escalar una figura.
    GameObject Figura(GameObject grupo, string nombre, PrimitiveType tipo,
        Vector3 posicion, Vector3 escala, Color color)
    {
        GameObject figura = GameObject.CreatePrimitive(tipo);
        figura.name = nombre;
        figura.transform.SetParent(grupo.transform, false);
        figura.transform.localPosition = posicion;
        figura.transform.localScale = escala;
        figura.GetComponent<Renderer>().material.color = color;
        return figura;
    }

    void Cubo(GameObject grupo, string nombre, float x, float y, float z,
        float ancho, float alto, float largo, Color color)
    {
        Figura(grupo, nombre, PrimitiveType.Cube, new Vector3(x, y, z),
            new Vector3(ancho, alto, largo), color);
    }

    // Torres inclinadas: solo cubos y rotacion.
    void TorreTec(string nombre, float x, float z, float angulo, Color fachada)
    {
        GameObject torre = Grupo(nombre, x, z);
        Cubo(torre, "Base", 0, 0.25f, 0, 12, 0.5f, 12, concreto);

        GameObject inclinacion = new GameObject("Volumen inclinado");
        inclinacion.transform.SetParent(torre.transform, false);
        inclinacion.transform.localPosition = new Vector3(0, 9.1f, 0);
        inclinacion.transform.localRotation = Quaternion.Euler(0, 0, angulo);
        Cubo(inclinacion, "Cuerpo", 0, 0, 0, 9, 15, 10, concreto);
        Cubo(inclinacion, "Fachada", 0, 0, -5.06f, 7.8f, 12.8f, 0.12f, fachada);
        for (int i = -3; i <= 3; i++)
        {
            Cubo(inclinacion, "Division fachada", i, 0, -5.14f,
                0.07f, 12.8f, 0.06f, concreto);
        }
        for (int i = -5; i <= 5; i += 2)
        {
            Cubo(inclinacion, "Nivel", 0, i, -5.14f, 7.8f, 0.07f, 0.06f, concreto);
        }
    }

    // Rectoria: bloque con mural representado por paneles de colores.
    void Mural(float x, float z)
    {
        GameObject edificio = Grupo("Tec mural", x, z);
        edificio.transform.rotation = Quaternion.Euler(0, -25, 0);
        Cubo(edificio, "Base", 0, 0.2f, 0, 12, 0.4f, 7, concreto);
        Cubo(edificio, "Vidrios planta baja", 0, 1.5f, 0, 10, 2.5f, 5, vidrio);
        Cubo(edificio, "Bloque superior", 0, 4, 0, 12, 3, 6, concreto);
        Cubo(edificio, "Panel mural", 0, 4, -3.05f, 11.5f, 2.6f, 0.12f,
            new Color(0.64f, 0.52f, 0.40f));
        Color terracota = new Color(0.65f, 0.23f, 0.17f);
        Cubo(edificio, "Detalle mural 1", -3.6f, 4.3f, -3.14f, 3, 1.2f, 0.08f, terracota);
        Cubo(edificio, "Detalle mural 2", 0, 3.3f, -3.14f, 3.5f, 0.7f, 0.08f, concreto);
        Cubo(edificio, "Detalle mural 3", 3.6f, 4.1f, -3.14f, 2.8f, 1, 0.08f, terracota);
        for (int i = -4; i <= 4; i += 2)
            Cubo(edificio, "Columna", i, 1.5f, -2.6f, 0.25f, 2.5f, 0.25f, concreto);
    }

    // Tienda inspirada en el 7-Eleven de las fotos.
    void Tienda(float x, float z)
    {
        GameObject tienda = Grupo("Tienda 7-Eleven", x, z);
        tienda.transform.rotation = Quaternion.Euler(0, -90, 0);
        Cubo(tienda, "Cuerpo", 0, 2.5f, 0, 12, 5, 8, oscuro);
        Cubo(tienda, "Techo", 0, 5.15f, 0, 13, 0.3f, 9, oscuro);
        Cubo(tienda, "Cristales", 0, 2.1f, -4.05f, 11, 3.6f, 0.12f, vidrio);
        Cubo(tienda, "Franja naranja", 0, 4.25f, -4.13f, 12, 0.3f, 0.12f, new Color(1, 0.45f, 0.08f));
        Cubo(tienda, "Franja verde", 0, 3.95f, -4.13f, 12, 0.3f, 0.12f, verde);
        Cubo(tienda, "Franja roja", 0, 3.65f, -4.13f, 12, 0.3f, 0.12f, Color.red);
        for (int i = -4; i <= 4; i += 2)
            Cubo(tienda, "Marco", i, 1.9f, -4.16f, 0.15f, 3.3f, 0.15f, oscuro);
    }

    void Farmacia(float x, float z)
    {
        GameObject farmacia = Grupo("Farmacia", x, z);
        farmacia.transform.rotation = Quaternion.Euler(0, -90, 0);
        Cubo(farmacia, "Cuerpo", 0, 2, 0, 11, 4, 8, Color.white);
        Cubo(farmacia, "Vidrios", 0, 1.5f, -4.05f, 9, 2.5f, 0.12f, vidrio);
        Cubo(farmacia, "Franja roja", 0, 3.5f, -4.12f, 11, 0.5f, 0.15f, new Color(0.75f, 0.12f, 0.15f));
        Cubo(farmacia, "Franja azul", 0, 3.1f, -4.12f, 11, 0.3f, 0.15f, new Color(0.14f, 0.27f, 0.55f));
    }

    void Estacionamiento(float x, float z)
    {
        GameObject estacionamiento = Grupo("Estacionamiento", x, z);
        Cubo(estacionamiento, "Pavimento", 0, 0.02f, 0, 10, 0.1f, 12, oscuro);
        for (int i = -4; i <= 4; i += 2)
            Cubo(estacionamiento, "Cajon", i, 0.09f, 2.5f, 0.12f, 0.02f, 5, Color.white);
    }

    // Se puede reemplazar este edificio por un prefab desde el Inspector.
    void Edificio(float x, float z, float ancho, float alto, float largo)
    {
        if (edificioPrefab != null)
        {
            Instantiate(edificioPrefab, new Vector3(x, 0.1f, z), Quaternion.identity, transform);
            return;
        }
        GameObject edificio = Grupo("Edificio generico", x, z);
        Cubo(edificio, "Cuerpo", 0, alto / 2, 0, ancho, alto, largo, concreto);
        Cubo(edificio, "Techo", 0, alto + 0.15f, 0, ancho + 0.4f, 0.3f, largo + 0.4f, oscuro);
        for (float y = 2; y < alto - 0.5f; y += 2.5f)
        {
            for (float px = -ancho / 2 + 1.5f; px < ancho / 2 - 0.5f; px += 2)
                Cubo(edificio, "Ventana", px, y, -largo / 2 - 0.06f, 1.2f, 1.2f, 0.12f, vidrio);
        }
    }

    void Arbol(float x, float z)
    {
        if (arbolPrefab != null)
        {
            Instantiate(arbolPrefab, new Vector3(x, 0.1f, z), Quaternion.identity, transform);
            return;
        }
        GameObject arbol = Grupo("Arbol", x, z);
        Figura(arbol, "Tronco", PrimitiveType.Cylinder, new Vector3(0, 1.2f, 0),
            new Vector3(0.45f, 1.2f, 0.45f), new Color(0.40f, 0.25f, 0.13f));
        Figura(arbol, "Copa", PrimitiveType.Sphere, new Vector3(0, 3.2f, 0),
            new Vector3(3.3f, 3.6f, 3.3f), verde);
    }
}
