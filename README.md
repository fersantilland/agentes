# SEMEX · Semáforos adaptativos con Q-learning

**Sistema multiagente para el control semafórico inteligente del corredor García Roel – Ricardo Covarrubias.**
Reto de TC2008B (Modelación de sistemas multiagentes con gráficas computacionales), Tecnológico de Monterrey, con el socio formador SEMEX. Diciembre de 2026.

## Equipo 4

| Integrante | Matrícula |
| --- | --- |
| Verónica Paola Zapata Sánchez | A01199193 |
| Fernanda Santillán Dantes | A00841748 |
| Barbara Martínez Mijares | A01723424 |
| Damaris Paola Castrellón Carrillo | A01234497 |
| Ximena Villarreal Solórzano | A01571984 |
| Rogelio Iram González Ortiz | A00842541 |

## Descripción de la solución

El corredor tiene cinco cruces (01 a 05; el 03 se divide en 03a y 03b), es decir, seis semáforos, con una demanda de 2,536 vehículos por hora según los aforos.

- **Simulación multiagente en Python.** La red se modela en celdas de un vehículo y avanza segundo a segundo. Los **vehículos** son agentes reactivos: avanzan si la celda está libre y se detienen en rojo. Los **detectores** miden la ocupación de las 8 celdas antes de cada línea de alto.
- **Controladores semafóricos con Q-learning.** Cada uno de los seis controladores aprende, con su propia tabla Q, a elegir cada 100 s el reparto de verde entre la calle principal y la transversal: 30/60, 45/45 o 60/30 s.
  - Estado: nivel de ocupación de cada fase, reparto actual, salida saturada y permiso de cambio (192 estados).
  - Recompensa: premia los vehículos atendidos y penaliza filas, espera, bloqueos, cambios de reparto, demanda no admitida y esperas de 60 s o más.
- **Comparación.** Se comparan tiempos fijos 45/45, una heurística local y cuatro agentes Q-learning en cinco escenarios de demanda, con las mismas semillas para todos.
- **Visualización en Unity.** Python envía cada cuadro de la simulación por TCP y Unity mueve los carros y cambia las luces en una escena 3D del corredor.

**Resultado principal (demanda media).** El mejor agente redujo la fila promedio 15 %, la espera total 14 % y el tiempo de viaje 6 % frente a tiempos fijos. Los detalles y el análisis están en el reporte.

## Organización del repositorio

```
├── python/
│   ├── semex_cinco_cruces_qlearning.ipynb   Notebook principal: modelo, Q-learning, evaluación y animación
│   └── semex_cinco_cruces_qlearning.py      Mismo notebook como script (también envía la simulación a Unity)
├── experimentos/
│   ├── experimentos_semex.py                Experimentos del reporte: 5 escenarios × 6 controladores × 3 semillas
│   └── figura_arquitectura.py               Figura de arquitectura del reporte
├── resultados/                              Tablas (CSV), figuras (PNG), tablas Q y revisión de seguridad
├── docs/                                    Reporte final (PDF) y presentación ante SEMEX
├── Assets/                                  Proyecto de Unity (escena, scripts C#, prefab del carro)
│   ├── Scenes/SampleScene.unity
│   ├── UnityTcpServer.cs                    Servidor TCP (puerto 5000) que recibe los cuadros de Python
│   ├── SimuladorTrafico.cs                  Crea, mueve y elimina carros; enciende las luces de cada semáforo
│   ├── EscenarioCruces.cs                   Construye calles, glorieta y semáforos
│   ├── DecoracionCiudad.cs                  Edificios y árboles
│   ├── Carro.cs, Prefabs/Carro.prefab       Modelo del vehículo
│   ├── ControlCamara.cs                     Cámara superior / 3D (teclado y mouse)
│   └── CamaraSeguimiento.cs                 Cámara que sigue a un carro
├── SEMEX_semaforos.unitypackage             Paquete de Unity con la escena y los scripts
├── ProjectSettings/, Packages/              Configuración del proyecto de Unity
└── requirements.txt                         Dependencias de Python
```

## Requisitos

- **Python 3.10 o superior** con `numpy`, `pandas`, `matplotlib` e `ipython`; `jupyter` si se quiere abrir el notebook.
  ```
  pip install -r requirements.txt
  ```
- **Unity 6** (versión del proyecto: 6000.6.8f1) con Universal Render Pipeline y el Input System nuevo, que el proyecto ya incluye.

## Ejecución del componente computacional

**Notebook.** Abre `python/semex_cinco_cruces_qlearning.ipynb` en Jupyter o en Google Colab y ejecuta todas las celdas. El entrenamiento de los tres agentes tarda unos minutos.

> La última parte del notebook se conecta con Unity. Si Unity no está abierto en Play, esa celda falla con `ConnectionRefusedError`; las secciones anteriores no se ven afectadas.

**Experimentos del reporte.** Desde la raíz del repositorio:

```
python experimentos/experimentos_semex.py
python experimentos/figura_arquitectura.py
```

El primer script tarda de 3 a 4 minutos. Hace lo siguiente:

- Entrena cuatro agentes Q-learning: los tres del notebook y uno con demanda variable.
- Evalúa los seis controladores en cinco escenarios de demanda: baja ×0.6, media ×1.0, alta ×1.3, transversales cargadas ×1.6 y corredor cargado ×1.5.
- Escribe en `resultados/`:

| Archivo | Contenido |
| --- | --- |
| `escenarios_promedio.csv` | Indicadores promedio por escenario y controlador |
| `escenarios_por_semilla.csv` | Indicadores de cada simulación |
| `escenarios_desviacion_viaje.csv` | Desviación estándar del tiempo de viaje entre semillas |
| `por_cruce.csv` | Fila, bloqueos, cambios y repartos elegidos por cruce |
| `seguridad.json` | Revisión de la permanencia mínima de 3 ciclos y tiempos de seguridad |
| `tablas_q.pkl` | Tablas Q aprendidas |
| `fig_*.png` | Figuras del reporte |

## Ejecución en Unity

1. **Abrir el proyecto.** Hay dos opciones:
   - Abre esta carpeta como proyecto en Unity Hub.
   - O, en un proyecto 3D (URP) nuevo, importa el paquete en **Assets → Import Package → Custom Package…** y elige `SEMEX_semaforos.unitypackage`.
2. **Abrir la escena.** Abre `Assets/Scenes/SampleScene.unity`. El objeto **Conexion** debe tener el componente **Unity Tcp Server**.
3. **Dar Play.** En la Consola debe aparecer `Esperando conexión TCP en el puerto 5000...`.

**Controles de cámara en la vista Game.** Antes de usarlos, da clic dentro de la ventana Game.

| Tecla | Acción |
| --- | --- |
| Rueda del mouse | Acercar o alejar |
| WASD / flechas | Mover |
| C | Cambiar entre vista desde arriba y vista 3D |
| Clic derecho + arrastrar | Girar (en 3D) |
| R | Vista inicial |

Para seguir a un carro, marca **Seguir Carro** en el componente *Camara Seguimiento* de la Main Camera.

## Comunicación entre Python y Unity

- **Quién se conecta.** Unity es el **servidor** TCP (`UnityTcpServer`, puerto 5000) y Python es el **cliente**. Por eso hay que dar Play en Unity **antes** de correr Python.
- **Cómo correrlo.** Con Unity en Play, desde la raíz del repositorio:
  ```
  python python/semex_cinco_cruces_qlearning.py
  ```
  En PowerShell, para que no se abran las ventanas de gráficas (cada una detiene el script hasta cerrarla), corre antes `$env:MPLBACKEND="Agg"`.
- **Qué hace el script.** Entrena a los agentes y simula con el mejor de ellos hasta que **1,000 vehículos** completan su viaje. Envía un mensaje por cada 4 s de simulación, con una pausa de `PAUSA_UNITY = 0.4` s entre mensajes (unas 10 veces más rápido que el tiempo real).
- **Formato.** Cada mensaje es una línea JSON:
  ```json
  {"t": 400, "salidas": 120, "meta": 1000,
   "autos": [{"id": 17, "x": 49.3, "y": 40.1}],
   "luces": [{"cruce": "2", "fase": "principal", "estado": "verde"}],
   "plan":  [{"cruce": "2", "plan": 2}]}
  ```
- **Qué hace Unity con él.** `SimuladorTrafico`:
  - Crea un carro por cada `id` nuevo y lo elimina cuando sale de la red.
  - Lo desliza entre cuadros.
  - Enciende la luz de cada fase.
  - Muestra un contador de tiempo y de vehículos en pantalla.
- **Coordenadas.** Las calcula `pos_unity()` en Python, para que cada vehículo se detenga justo antes de su semáforo.

## Reproducibilidad

- Semillas de entrenamiento: 1000 a 1059 (60 episodios de una hora). Semillas de evaluación: 7, 8 y 9, que no se usan para entrenar.
- Parámetros de Q-learning: α = 0.1, γ = 0.9, ε lineal de 1 a 0.05 durante el 70 % del entrenamiento y ε = 0 al evaluar.
- Parámetros del semáforo: ciclo de 100 s, 3 s de amarillo y 2 s de todo rojo después de cada verde, verde mínimo de 30 s y permanencia mínima de 3 ciclos.
- Los pesos de las tres configuraciones de recompensa están en `CONFIGURACIONES`, en `python/semex_cinco_cruces_qlearning.py`.
- Para cambiar la demanda: `FACTOR_DEMANDA` cambia la demanda global y `FACTOR_ACCESO` la de cada acceso, por ejemplo `{"Junco NO": 1.5}`.

## Limitaciones

Un carril por sentido, distancias esquemáticas, aforos de horarios distintos y sin peatones ni vueltas izquierdas en conflicto. Los ciclos y repartos son didácticos y no constituyen un plan semafórico validado por SEMEX.
