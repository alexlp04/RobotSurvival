# 🤖 Robot Survival

![Unity](https://img.shields.io/badge/Unity-2023.1.12f1-000000?style=flat&logo=unity) ![Photon](https://img.shields.io/badge/Multiplayer-Photon%20PUN%202-00B2FF?style=flat) ![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=c-sharp)

Este proyecto es la ampliación y entrega final de la Tarea 3 para la asignatura de **Fundamentos Computacionales de los Videojuegos**. Se trata de un *Shooter* en primera persona (FPS) de supervivencia por rondas, jugable tanto en modo **Offline** (un jugador) como en **Online Multijugador**.

---

## 📖 Descripción del Juego

El objetivo principal es sobrevivir a oleadas infinitas de robots enemigos, ya sea solo o cooperando con amigos, intentando superar el récord de rondas.

* **Dinámica de Rondas:** La dificultad es progresiva. Con cada ronda incrementa el número de enemigos, pero también la cantidad de munición y granadas disponibles para equilibrar el desafío.
* **Gestión de Recursos:** Existe un único ítem de curación disponible por ronda, lo que exige una gestión estratégica de la salud.
* **Sistema de Vidas (Game Loop):** El jugador cuenta con **3 vidas**.
    * En el modo multijugador, la condición de derrota es compartida: si **un solo jugador** pierde sus 3 vidas, la partida termina para todos.
    * *Nota de diseño:* Esta decisión se tomó para evitar exploits (como salir y volver a entrar a la sala para reiniciar vidas) y fomentar la cooperación estricta.

---

## 🎮 Controles

| Acción | Input |
| :--- | :--- |
| **Movimiento** | Teclas `W` `A` `S` `D` |
| **Cámara** | Movimiento del Ratón |
| **Disparar** | `Clic Izquierdo` |
| **Lanzar Granada** | `Clic Derecho` |
| **Cambiar Arma** | `Rueda del Ratón` o Teclas `0` - `5` |

---

## ⚔️ Arsenal

El personaje cuenta con un total de 6 armas distintas para adaptarse a cada situación:

1.  🔫 **Pistola:** Arma básica.
2.  🔫 **SMG (Subfusil):** Alta cadencia.
3.  🔫 **Rifle de Asalto:** Equilibrado.
4.  💥 **Escopeta:** Corta distancia.
5.  🎯 **Francotirador:** Larga distancia.
6.  💣 **Granadas de mano:** Daño en área.

---

## 🛠️ Implementación Técnica

### 🌐 Multijugador (Photon Unity Networking)
Para la funcionalidad online se ha utilizado **Photon PUN 2**. Debido a la complejidad y las restricciones de tiempo de la entrega, se ha optado por un sistema de *Matchmaking* directo:

* **Gestión de Salas:** No existe una lista de salas (Lobby browser). Todos los jugadores que se conectan al modo online son dirigidos automáticamente a una única sala global compartida (`JoinOrCreateRoom`).
* **Sincronización:** Photon se encarga de sincronizar la posición, rotación y animación de los personajes entre los clientes mediante los componentes `PhotonView` y `PhotonTransformView`.
* **Lógica en Red:** Eventos críticos como los disparos, la reducción de vida de los enemigos y la aparición de oleadas se gestionan mediante **RPCs (Remote Procedure Calls)** y **Room Properties**, asegurando la consistencia del estado del juego.

> **⚠️ Nota sobre Errores Conocidos:**
Cabe destacar que ninguno de estos errores afecta a la jugabilidad y solo ocurren en tiempo de ejecución.
> 1. **Gestión de Salas Offline:** Al iniciar el modo Offline, puede aparecer en consola un error indicando un fallo en `JoinOrCreateRoom`. Esto se debe a la gestión interna de estados de conexión de Photon al simular el modo offline. Se intentaron implementar soluciones basadas en bucles de comprobación (`while/yield`), pero impactaban negativamente en el rendimiento (lag). Se ha priorizado la fluidez del juego sobre la supresión de este mensaje.
> 2. **RPC 'TakeDamage':** Al disparar, ocasionalmente aparece el error `RPC method 'TakeDamage(Single)' not found`. Este aviso persiste a pesar de que **tanto la clase del Personaje (`PlayerHealth`) como la de la IA (`AI`) implementan correctamente la función** `TakeDamage` con el atributo `[PunRPC]` y la firma correcta. 
> 3. **Cierre de la Aplicación (Shutdown):** Al detener la ejecución desde el Editor de Unity, pueden aparecer errores de referencia nula (*Missing Reference Exception*). Esto ocurre debido a una condición de carrera durante el proceso de cierre: el ciclo de destrucción de objetos de Unity es más rápido que el proceso de desconexión y limpieza de red de Photon.

### 🤖 Inteligencia Artificial (IA)
El comportamiento de los robots enemigos se gestiona mediante el sistema de navegación de Unity (**NavMesh**):

* **Navegación Bakeada:** Se ha pre-calculado (*bake*) el escenario para permitir que los enemigos reconozcan superficies transitables, incluyendo rampas y desniveles entre pisos, logrando un movimiento natural.
* **Máquina de Estados:** Los enemigos cuentan con dos radios de comportamiento:
    1.  **Radio de Persecución:** Al detectar al jugador, calculan la ruta más corta hacia él.
    2.  **Radio de Ataque:** Al estar suficientemente cerca, detienen el movimiento e inician la lógica de daño.
* **Escalabilidad:** El código es modular, permitiendo añadir nuevos tipos de enemigos fácilmente.

### 🎲 Generación Procedural de Escenario
Para garantizar variedad, los obstáculos del mapa (excluyendo la estructura base) se generan aleatoriamente al inicio de la partida:

* **Obstáculos Grandes:** Se seleccionan entre 5 modelos distintos y se colocan aleatoriamente en 15 *SpawnPoints* predefinidos.
* **Obstáculos Pequeños:** Se eligen entre 7 modelos y se instancian en coordenadas aleatorias del mapa. Se utiliza un algoritmo de comprobación de colisiones (`Physics.CheckSphere`) al generarlos para evitar que se superpongan entre sí o bloqueen caminos.

---

## 📦 Créditos y Assets

Este proyecto ha sido posible gracias a los siguientes paquetes de la Unity Asset Store:

* **Armas:** *LowPolyGuns*
* **Granadas:** *Grenades_Lowpoly*
* **Enemigos:** *EnemyRobots*
* **Escenario y Props:** *LowPolyFPSLite*

---
*Desarrollado como práctica universitaria para la asignatura de Fundamentos Computacionales de los Videojuegos.*