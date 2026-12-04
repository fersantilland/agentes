# -*- coding: utf-8 -*-
"""Dibuja la Fig. 2 del reporte: arquitectura del sistema multiagente (resultados/fig_arquitectura.png)."""
import os

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyArrowPatch, FancyBboxPatch

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
AZUL, NARANJA, GRIS, TINTA = "#1f5fa8", "#e07b39", "#8a96a3", "#1b2733"

fig, ax = plt.subplots(figsize=(12, 6.2))
ax.set_xlim(0, 120)
ax.set_ylim(0, 62)
ax.axis("off")


def caja(x, y, w, h, titulo, lineas, color=AZUL, relleno="#eef3fa"):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0.4,rounding_size=1.2",
                                fc=relleno, ec=color, lw=1.6))
    ax.text(x + w / 2, y + h - 2.6, titulo, ha="center", va="center", fontsize=11, weight="bold", color=TINTA)
    for k, linea in enumerate(lineas):
        ax.text(x + w / 2, y + h - 6.4 - 3.3 * k, linea, ha="center", va="center", fontsize=9, color=TINTA)


def flecha(x1, y1, x2, y2, texto="", dx=0, dy=1.6, color=GRIS):
    ax.add_patch(FancyArrowPatch((x1, y1), (x2, y2), arrowstyle="-|>", mutation_scale=14, lw=1.4, color=color))
    if texto:
        ax.text((x1 + x2) / 2 + dx, (y1 + y2) / 2 + dy, texto, ha="center", va="bottom", fontsize=8.5,
                color="#4a5560", style="italic")


# Contenedor de la simulación en Python
ax.add_patch(FancyBboxPatch((1.5, 1.5), 82, 58, boxstyle="round,pad=0.4,rounding_size=1.5",
                            fc="none", ec=GRIS, lw=1.2, ls="--"))
ax.text(3, 57, "Simulación en Python (paso de 1 s)", fontsize=11, weight="bold", color="#4a5560")

caja(5, 38, 22, 14, "Demanda", ["Aforos por movimiento", "Llegada: aforo/3600 por s", "Giro ponderado por aforo"])
caja(33, 38, 22, 14, "Vehículos", ["Agentes reactivos", "Avanzan si la celda está libre", "Se detienen en rojo"])
caja(61, 38, 20, 14, "Detectores", ["8 celdas antes del alto", "Ocupación → nivel 0–3", "Salida saturada ≥ 60 %"])
caja(33, 6, 48, 22, "Controladores semafóricos ×6 (Q-learning)",
     ["Estado: niveles P y T, reparto, salida saturada, permiso",
      "Acción cada 100 s: 30/60 · 45/45 · 60/30",
      "Recompensa: +F +P −Q −E −B −D −U −H",
      "Q(s,a) ← Q(s,a) + α[r + γ max Q(s′,a′) − Q(s,a)]",
      "Restricción: permanencia mínima de 3 ciclos"], color=NARANJA, relleno="#fdf1e9")
caja(5, 9, 22, 16, "Indicadores", ["Viaje, espera, filas", "Bloqueos, cambios", "Esperas ≥ 60 s"], color=GRIS, relleno="#f3f5f7")
caja(92, 22, 26, 22, "Unity 6 (escena 3D)",
     ["UnityTcpServer · puerto 5000", "SimuladorTrafico:", "carros por ID e interpolación", "luces por cruce y fase",
      "Cámara superior, 3D y seguimiento"], color=AZUL)

flecha(27, 45, 33, 45, "genera")
flecha(55, 45, 61, 45, "ocupan")
flecha(71, 38, 71, 28.5, "estado s", dx=6, dy=-1)
flecha(40, 28.5, 40, 38, "luz de cada fase", dx=-8, dy=-1)
flecha(33, 17, 27, 17, "mide", dy=1)
flecha(84, 30, 92, 33, color=AZUL)
ax.text(88, 36.5, "JSON\npor TCP", ha="center", fontsize=8.5, color="#4a5560", style="italic")

fig.tight_layout()
salida = os.path.join(RAIZ, "resultados", "fig_arquitectura.png")
fig.savefig(salida, dpi=200)
print("Guardada:", salida)
