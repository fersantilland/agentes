# -*- coding: utf-8 -*-
"""Experimentos del reporte final (SEMEX · control semafórico con Q-learning).

Usa el mismo modelo del notebook semex_cinco_cruces_qlearning.py (secciones 1 a 7)
y genera en resultados/ las tablas y figuras del reporte:

  1. Entrena los tres agentes Q-learning del notebook (60 episodios, demanda normal)
     y un cuarto agente entrenado con demanda variable (baja, media, alta y desbalanceada).
  2. Evalúa los cinco controladores en cinco escenarios de demanda, con las semillas 7, 8 y 9.
  3. Revisa las restricciones de seguridad y guarda indicadores por cruce.

Ejecución (desde la raíz del repositorio):  python experimentos/experimentos_semex.py
Tarda unos 20 minutos.
"""
import io
import json
import os
import pickle
import sys
import time

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
import pandas as pd

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SALIDA = os.path.join(RAIZ, "resultados")
os.makedirs(SALIDA, exist_ok=True)

# --- Cargar el modelo del notebook (sin entrenar, graficar ni conectar con Unity) ---
fuente = io.open(os.path.join(RAIZ, "python", "semex_cinco_cruces_qlearning.py"), encoding="utf-8").read()
fuente = fuente[:fuente.index('"""### Entrenamiento')]
M = {"__name__": "modelo_semex"}
exec(compile(fuente, "semex_cinco_cruces_qlearning.py", "exec"), M)
plt.close("all")

simular, ControlFijo, ControlLocal, ControlQ = M["simular"], M["ControlFijo"], M["ControlLocal"], M["ControlQ"]
CONFIGURACIONES, SEMILLAS_EVAL, EPISODIOS = M["CONFIGURACIONES"], M["SEMILLAS_EVAL"], M["EPISODIOS"]
SEMAFOROS, NOMBRE, MIN_PERMANENCIA, PLANES = M["SEMAFOROS"], M["NOMBRE"], M["MIN_PERMANENCIA"], M["PLANES"]
ACCESOS = sorted({o for (o, c) in M["ENTRADAS"]})

# Modo de prueba rápida: SEMEX_RAPIDO=1 usa 2 episodios y una semilla (no sirve para el reporte).
if os.environ.get("SEMEX_RAPIDO"):
    EPISODIOS, SEMILLAS_EVAL = 2, SEMILLAS_EVAL[:1]
    SALIDA = os.path.join(SALIDA, "_prueba")
    os.makedirs(SALIDA, exist_ok=True)
CORREDOR = ["Del Estado", "Covarrubias E"]
TRANSVERSALES = [o for o in ACCESOS if o not in CORREDOR]

ESCENARIOS = {
    "Baja (×0.6)": (0.6, {}),
    "Media (×1.0)": (1.0, {}),
    "Alta (×1.3)": (1.3, {}),
    "Transversales cargadas (×1.6)": (1.0, {o: 1.6 for o in TRANSVERSALES}),
    "Corredor cargado (×1.5)": (1.0, {o: 1.5 for o in CORREDOR}),
}


def fijar_demanda(factor, por_acceso):
    M["FACTOR_DEMANDA"] = factor
    M["FACTOR_ACCESO"] = dict(por_acceso)


def entrenar(nombre, pesos, variable=False, episodios=EPISODIOS):
    agente = ControlQ(f"Q · {nombre}")
    azar = np.random.default_rng(123)
    curva = []
    for ep in range(episodios):
        agente.epsilon = max(0.05, 1 - ep / (0.7 * episodios))
        if variable:   # Cada episodio con una demanda distinta
            factor, por_acceso = list(ESCENARIOS.values())[azar.integers(len(ESCENARIOS))]
            fijar_demanda(factor, por_acceso)
        else:
            fijar_demanda(1.0, {})
        res = simular(agente, semilla=1000 + ep, pesos=pesos, aprender=True)
        curva.append(res["resumen"]["Recompensa"])
    agente.epsilon = 0.0
    fijar_demanda(1.0, {})
    return agente, curva


def main():
    t0 = time.time()
    agentes, curvas = {}, {}
    for nombre, pesos in CONFIGURACIONES.items():
        agentes[nombre], curvas[nombre] = entrenar(nombre, pesos)
        print(f"Entrenado: {nombre} ({time.time() - t0:.0f} s)", flush=True)
    nombre_var = "Reducir congestión · demanda variable"
    agentes[nombre_var], curvas[nombre_var] = entrenar(nombre_var, CONFIGURACIONES["Reducir congestión"], variable=True)
    print(f"Entrenado: {nombre_var} ({time.time() - t0:.0f} s)", flush=True)

    # Guardar las tablas Q (diccionarios simples) para reproducibilidad
    tablas = {a.nombre: {i: {str(s): list(map(float, q)) for s, q in a.Q[i].items()} for i in SEMAFOROS}
              for a in agentes.values()}
    with open(os.path.join(SALIDA, "tablas_q.pkl"), "wb") as f:
        pickle.dump(tablas, f)

    controladores = [ControlFijo(), ControlLocal()] + list(agentes.values())

    # --- Evaluación en todos los escenarios, con la misma demanda para todos ---
    filas, historiales = [], {}
    for esc, (factor, por_acceso) in ESCENARIOS.items():
        fijar_demanda(factor, por_acceso)
        for control in controladores:
            for semilla in SEMILLAS_EVAL:
                res = simular(control, semilla=semilla)
                filas.append({"Escenario": esc, "Controlador": control.nombre, "Semilla": semilla, **res["resumen"]})
                historiales[esc, control.nombre, semilla] = res["historial"]
        print(f"Evaluado: {esc} ({time.time() - t0:.0f} s)", flush=True)
    fijar_demanda(1.0, {})

    crudo = pd.DataFrame(filas)
    crudo.to_csv(os.path.join(SALIDA, "escenarios_por_semilla.csv"), index=False)
    tabla = crudo.drop(columns=["Semilla", "Recompensa"]).groupby(["Escenario", "Controlador"], sort=False).mean()
    tabla.round(2).to_csv(os.path.join(SALIDA, "escenarios_promedio.csv"))
    desv = crudo.groupby(["Escenario", "Controlador"], sort=False)["Tiempo de viaje prom. (s)"].std()
    desv.round(2).to_csv(os.path.join(SALIDA, "escenarios_desviacion_viaje.csv"))

    # Mejor agente Q en demanda media (por tiempo de viaje)
    nombres_q = [a.nombre for a in agentes.values()]
    media = tabla.loc["Media (×1.0)"]
    mejor_q = media.loc[[n for n in nombres_q if "variable" not in n], "Tiempo de viaje prom. (s)"].idxmin()

    # --- Indicadores por cruce (¿se desplaza la congestión?) ---
    por_cruce = []
    for esc in ESCENARIOS:
        for control in ["Fijo 45/45", "Local (heurístico)", mejor_q, f"Q · {nombre_var}"]:
            h = pd.concat([historiales[esc, control, s] for s in SEMILLAS_EVAL])
            g = h.groupby("cruce")
            for cruce, d in g:
                por_cruce.append({"Escenario": esc, "Controlador": control, "Cruce": cruce,
                                  "Fila prom.": d["Q"].mean(), "Bloqueos/h": d["B"].sum() / len(SEMILLAS_EVAL),
                                  "Atendidos veh/h": d["F"].sum() / len(SEMILLAS_EVAL),
                                  "Cambios/h": d["D"].sum() / len(SEMILLAS_EVAL),
                                  "Ciclos 30/60": (d["plan"] == 0).mean(), "Ciclos 45/45": (d["plan"] == 1).mean(),
                                  "Ciclos 60/30": (d["plan"] == 2).mean()})
    por_cruce = pd.DataFrame(por_cruce)
    por_cruce.round(3).to_csv(os.path.join(SALIDA, "por_cruce.csv"), index=False)

    # --- Restricciones de seguridad: permanencia mínima de 3 ciclos ---
    violaciones, cambios_total = 0, 0
    for (esc, control, semilla), h in historiales.items():
        for cruce, d in h.sort_values("ciclo").groupby("cruce"):
            planes = d["plan"].tolist()
            racha = 1
            for k in range(1, len(planes)):
                if planes[k] != planes[k - 1]:
                    cambios_total += 1
                    if racha < MIN_PERMANENCIA and k - racha > 0:   # la primera racha arranca con permanencia completa
                        violaciones += 1
                    racha = 1
                else:
                    racha += 1
    seguridad = {"cambios_de_reparto_revisados": cambios_total,
                 "cambios_antes_de_3_ciclos": violaciones,
                 "verde_minimo_s": min(min(p) for p in PLANES.values()),
                 "ciclo_s": M["CICLO"], "amarillo_s": M["AMARILLO"],
                 "todo_rojo_s": (M["PERDIDO"] - 2 * M["AMARILLO"]) // 2,
                 "nota": "Un auto solo entra al centro del cruce con su fase en verde (regla del simulador)."}
    with open(os.path.join(SALIDA, "seguridad.json"), "w", encoding="utf-8") as f:
        json.dump(seguridad, f, ensure_ascii=False, indent=2)

    # --- Figuras ---
    azul, naranja, gris, verde, morado = "#1f5fa8", "#e07b39", "#8a96a3", "#2e9e6b", "#7a5cc2"

    fig, ax = M["dibujar_mapa"](figsize=(11, 4.2))
    fig.savefig(os.path.join(SALIDA, "fig_mapa.png"), dpi=200, bbox_inches="tight")
    plt.close(fig)

    fig, axes = plt.subplots(1, 4, figsize=(15, 3.2), sharey=False)
    for ax, (nombre, curva) in zip(axes, curvas.items()):
        curva = np.array(curva)
        ax.plot(curva, color="#c3ccd6", lw=1)
        if len(curva) >= 5:
            m = np.convolve(curva, np.ones(5) / 5, mode="valid")
            ax.plot(range(4, len(curva)), m, color=azul, lw=2)
        ax.set_title(nombre, fontsize=9)
        ax.set_xlabel("Episodio (1 h)")
        ax.grid(alpha=.25)
    axes[0].set_ylabel("Recompensa total")
    fig.tight_layout()
    fig.savefig(os.path.join(SALIDA, "fig_curvas_aprendizaje.png"), dpi=200)
    plt.close(fig)

    comp = ["Fijo 45/45", "Local (heurístico)", mejor_q, f"Q · {nombre_var}"]
    colores = [gris, verde, azul, naranja]
    etiquetas_esc = ["Baja\n×0.6", "Media\n×1.0", "Alta\n×1.3", "Transversales\n×1.6", "Corredor\n×1.5"]
    fig, axes = plt.subplots(1, 3, figsize=(15, 4.2))
    for ax, ind in zip(axes, ["Tiempo de viaje prom. (s)", "Espera total (veh-h)", "Fila prom. en accesos"]):
        x = np.arange(len(ESCENARIOS))
        for k, (c, col) in enumerate(zip(comp, colores)):
            vals = [tabla.loc[(e, c), ind] for e in ESCENARIOS]
            ax.bar(x + (k - 1.5) * 0.2, vals, 0.2, color=col, label=c)
        ax.set_xticks(x, etiquetas_esc, fontsize=9)
        ax.set_title(ind + " (menos es mejor)", fontsize=10)
        ax.grid(axis="y", alpha=.25)
    manijas, nombres = axes[0].get_legend_handles_labels()
    fig.legend(manijas, nombres, loc="upper center", ncol=4, fontsize=9, frameon=False)
    fig.tight_layout(rect=(0, 0, 1, 0.9))
    fig.savefig(os.path.join(SALIDA, "fig_escenarios.png"), dpi=200)
    plt.close(fig)

    fig, axes = plt.subplots(1, 2, figsize=(14, 3.6))
    for ax, esc in zip(axes, ["Media (×1.0)", "Transversales cargadas (×1.6)"]):
        d = por_cruce[(por_cruce["Escenario"] == esc) & (por_cruce["Controlador"] == mejor_q)].set_index("Cruce")
        d = d.loc[[NOMBRE[i] for i in SEMAFOROS]]
        izq = np.zeros(len(d))
        for col, color, lab in [("Ciclos 30/60", "#7294c9", "30/60"), ("Ciclos 45/45", "#b7c4cf", "45/45"),
                                ("Ciclos 60/30", "#249e8b", "60/30")]:
            ax.barh(d.index, d[col], left=izq, color=color, label=lab)
            izq += d[col].values
        ax.invert_yaxis()
        ax.set_xlabel("Proporción de ciclos")
        ax.set_title(f"Repartos elegidos · {esc}", fontsize=10)
    axes[0].legend(fontsize=8, ncol=3, loc="lower right")
    fig.tight_layout()
    fig.savefig(os.path.join(SALIDA, "fig_repartos.png"), dpi=200)
    plt.close(fig)

    fig, axes = plt.subplots(1, 2, figsize=(14, 3.6))
    for ax, esc in zip(axes, ["Media (×1.0)", "Alta (×1.3)"]):
        for c, col in [("Fijo 45/45", gris), (mejor_q, azul)]:
            h = historiales[esc, c, SEMILLAS_EVAL[0]]
            ax.plot(h.groupby("ciclo")["Q"].sum(), color=col, lw=2, label=c)
        ax.set_title(f"Fila total en los accesos · {esc} · semilla {SEMILLAS_EVAL[0]}", fontsize=10)
        ax.set_xlabel("Ciclo (100 s)")
        ax.set_ylabel("Autos detenidos")
        ax.grid(alpha=.25)
    axes[0].legend(fontsize=8)
    fig.tight_layout()
    fig.savefig(os.path.join(SALIDA, "fig_filas_ciclo.png"), dpi=200)
    plt.close(fig)

    fig, axes = plt.subplots(1, 2, figsize=(14, 3.6))
    d = por_cruce[por_cruce["Escenario"] == "Media (×1.0)"]
    orden = [NOMBRE[i] for i in SEMAFOROS]
    for ax, ind in zip(axes, ["Fila prom.", "Bloqueos/h"]):
        x = np.arange(len(orden))
        for k, (c, col) in enumerate(zip(comp[:3], colores[:3])):
            v = d[d["Controlador"] == c].set_index("Cruce").loc[orden, ind]
            ax.bar(x + (k - 1) * 0.27, v, 0.27, color=col, label=c)
        ax.set_xticks(x, orden)
        ax.set_title(f"{ind} por cruce · demanda media", fontsize=10)
        ax.grid(axis="y", alpha=.25)
    axes[0].legend(fontsize=8)
    fig.tight_layout()
    fig.savefig(os.path.join(SALIDA, "fig_por_cruce.png"), dpi=200)
    plt.close(fig)

    with open(os.path.join(SALIDA, "resumen.json"), "w", encoding="utf-8") as f:
        json.dump({"mejor_q_demanda_media": mejor_q, "segundos": round(time.time() - t0)}, f, ensure_ascii=False)
    print("Listo en", round(time.time() - t0), "s. Mejor Q:", mejor_q)


if __name__ == "__main__":
    main()
