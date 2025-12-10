using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Proyecto_Grafos_Estructura_de_Datos
{
    /// <summary>
    /// Carrera Universitaria: Ingeniería Informática
    /// Curso: Estructura de Datos (INFO-105)
    /// Profesor: Alexander Benjamin Curling
    /// Proyecto III: Sistemas de Rutas Inteligentes en una Ciudad Simulada
    /// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas, Eddy Josue Guadamuz Gonzalez
    /// </summary>

    /// <summary>
    /// Representación de un grafo ponderado no dirigido con APIs para:
    /// - gestión de nodos y aristas,
    /// - almacenamiento de coordenadas para representación visual,
    /// - cálculo de rutas mínimas (Dijkstra),
    /// - cálculo de todas las parejas de caminos mínimos (Floyd–Warshall),
    /// - cálculo de la matriz de alcanzabilidad (Warshall).
    ///
    /// DOCUMENTACIÓN TÉCNICA AVANZADA (nivel senior):
    /// --------------------------------------------------------------
    /// Modelo de datos:
    /// - <c>matriz</c>: matriz de adyacencia de tipo <c>int[,]</c> con pesos. Peso 0 = ausencia de arista.
    /// - Mapas bidireccionales:
    ///   * <c>nombreAIndice</c>: map del nombre (string) -> índice (int).
    ///   * <c>indiceANombre</c>: map del índice (int) -> nombre (string).
    /// - <c>coordenadas</c>: map índice -> Point para representar posiciones en un lienzo.
    ///
    /// Invariantes:
    /// - Se asume que cada nombre asignado con <see cref="AsignarNombre"/> es único.
    /// - Tamaño de la matriz = <c>nodos</c> fijado en construcción.
    /// - La matriz usa 0 para ausencia; por ello, los pesos válidos deben ser > 0.
    ///
    /// Complejidad algorítmica (resumen):
    /// - Dijkstra (implementación clásica con búsqueda lineal del mínimo):
    ///   * Tiempo: O(n^2) en peor caso (n = nodos).
    ///   * Espacio: O(n) adicional para vectores dist/prev/vis.
    /// - Floyd–Warshall:
    ///   * Tiempo: O(n^3).
    ///   * Espacio: O(n^2) (matrices dist y next).
    /// - Warshall:
    ///   * Tiempo: O(n^3).
    ///
    /// Notas de diseño / extensibilidad:
    /// - Si la cantidad de nodos crece, considerar reemplazar Dijkstra lineal por
    ///   una cola de prioridad (Binary Heap o Fibonacci Heap) para O((E + V) log V).
    /// - Para grafos esparcidos, considerar almacenar adyacencia como listas (Dictionary<int,List<(v,peso)>>)
    ///   para reducir tiempo y memoria.
    /// - Métodos retornan formatos de cadena para UI simple; para uso en capas inferiores,
    ///   preferir los métodos que devuelven colecciones (ej. <see cref="DijkstraRuta"/>).
    /// - Thread-safety: la clase no es intrínsecamente thread-safe. Si se accede concurrentemente,
    ///   sincronizar externamente o añadir locks alrededor de mutaciones (AsignarNombre, AgregarArista).
    /// </summary>
    internal class Grafo
    {
        private readonly int nodos;
        private readonly int[,] matriz;
        private readonly Dictionary<string, int> nombreAIndice;
        private readonly Dictionary<int, string> indiceANombre;
        private readonly Dictionary<int, Point> coordenadas;

        /// <summary>
        /// Crea una instancia del grafo con una capacidad de nodos fija.
        /// </summary>
        /// <param name="cantidadNodos">Número máximo de nodos que el grafo contendrá.</param>
        public Grafo(int cantidadNodos)
        {
            if (cantidadNodos <= 0) throw new ArgumentOutOfRangeException(nameof(cantidadNodos));
            nodos = cantidadNodos;
            matriz = new int[nodos, nodos];
            nombreAIndice = new Dictionary<string, int>(nodos);
            indiceANombre = new Dictionary<int, string>(nodos);
            coordenadas = new Dictionary<int, Point>(nodos);
        }

        #region Gestión de nodos y aristas

        /// <summary>
        /// Asigna un nombre a un índice de nodo (bidireccional).
        /// Se puede llamar varias veces para establecer nombres diferentes.
        /// </summary>
        /// <param name="indice">Índice del nodo (0..nodos-1).</param>
        /// <param name="nombre">Nombre asociado (único).</param>
        public void AsignarNombre(int indice, string nombre)
        {
            if (indice < 0 || indice >= nodos) throw new ArgumentOutOfRangeException(nameof(indice));
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre inválido.", nameof(nombre));

            nombreAIndice[nombre] = indice;
            indiceANombre[indice] = nombre;
        }

        /// <summary>
        /// Agrega o actualiza una arista no dirigida entre dos nodos, con un peso positivo.
        /// Si se requiere eliminar una arista, usar peso 0 (actualmente no hay método explícito de borrado).
        /// </summary>
        /// <param name="origen">Nombre del nodo origen.</param>
        /// <param name="destino">Nombre del nodo destino.</param>
        /// <param name="peso">Peso positivo de la arista.</param>
        public void AgregarArista(string origen, string destino, int peso)
        {
            if (!nombreAIndice.ContainsKey(origen)) throw new KeyNotFoundException($"Nodo origen '{origen}' no existe.");
            if (!nombreAIndice.ContainsKey(destino)) throw new KeyNotFoundException($"Nodo destino '{destino}' no existe.");
            if (peso <= 0) throw new ArgumentOutOfRangeException(nameof(peso), "El peso debe ser mayor que 0.");

            int i = nombreAIndice[origen];
            int j = nombreAIndice[destino];

            matriz[i, j] = peso;
            matriz[j, i] = peso;
        }

        #endregion

        #region Coordenadas

        /// <summary>
        /// Asigna coordenadas de visualización al nodo.
        /// Permite que la UI ubique el nodo en un lienzo (mapa).
        /// </summary>
        public void AsignarCoordenada(int indice, int x, int y)
        {
            if (indice < 0 || indice >= nodos) throw new ArgumentOutOfRangeException(nameof(indice));
            coordenadas[indice] = new Point(x, y);
        }

        /// <summary>
        /// Obtiene la coordenada asignada a un índice.
        /// </summary>
        public Point GetCoordenada(int indice)
        {
            if (!coordenadas.ContainsKey(indice)) throw new KeyNotFoundException($"Coordenada no asignada para índice {indice}.");
            return coordenadas[indice];
        }

        #endregion

        #region Dijkstra

        /// <summary>
        /// Implementación robusta de Dijkstra que devuelve la ruta como lista de nombres de nodos.
        /// - Si no hay camino, devuelve una lista vacía.
        /// - Esta implementación usa búsqueda lineal del mínimo; para optimizar, reemplazar MinDist con estructura heap.
        /// </summary>
        /// <param name="origenNombre">Nombre del nodo origen.</param>
        /// <param name="destinoNombre">Nombre del nodo destino.</param>
        /// <returns>Lista de nombres de nodos que componen la ruta más corta.</returns>
        public List<string> DijkstraRuta(string origenNombre, string destinoNombre)
        {
            if (!nombreAIndice.ContainsKey(origenNombre) || !nombreAIndice.ContainsKey(destinoNombre))
                throw new KeyNotFoundException("Origen o destino no válidos.");

            int origen = nombreAIndice[origenNombre];
            int destino = nombreAIndice[destinoNombre];

            int[] dist = new int[nodos];
            bool[] vis = new bool[nodos];
            int[] prev = new int[nodos];

            for (int i = 0; i < nodos; i++)
            {
                dist[i] = int.MaxValue;
                vis[i] = false;
                prev[i] = -1;
            }

            dist[origen] = 0;

            for (int iter = 0; iter < nodos - 1; iter++)
            {
                int u = MinDist(dist, vis);
                if (u == -1) break;
                vis[u] = true;

                for (int v = 0; v < nodos; v++)
                {
                    if (!vis[v] && matriz[u, v] > 0)
                    {
                        // Protección contra overflow al sumar int.MaxValue
                        long alt = (long)dist[u] + matriz[u, v];
                        if (alt < dist[v])
                        {
                            dist[v] = (int)alt;
                            prev[v] = u;
                        }
                    }
                }
            }

            if (dist[destino] == int.MaxValue) return new List<string>();

            Stack<int> stack = new Stack<int>();
            for (int cur = destino; cur != -1; cur = prev[cur]) stack.Push(cur);

            return stack.Select(i => indiceANombre[i]).ToList();
        }

        /// <summary>
        /// Conveniencia: devuelve texto formateado con la ruta y la distancia total.
        /// Útil para la capa UI. Para lógica de negocio usar <see cref="DijkstraRuta"/>.
        /// </summary>
        public string DijkstraTexto(string origenNombre, string destinoNombre)
        {
            var ruta = DijkstraRuta(origenNombre, destinoNombre);
            if (ruta.Count == 0) return "No existe camino entre los lugares seleccionados.";

            int total = 0;
            for (int i = 0; i < ruta.Count - 1; i++)
            {
                int a = nombreAIndice[ruta[i]];
                int b = nombreAIndice[ruta[i + 1]];
                total += matriz[a, b];
            }

            return $"Ruta más corta entre {origenNombre} y {destinoNombre}:\r\nDistancia total: {total}\r\nRuta: {string.Join(" → ", ruta)}";
        }

        /// <summary>
        /// Selecciona el vértice no visitado con menor distancia conocida.
        /// Implementado con búsqueda lineal para simplicidad y robustez en grafos densos y pequeños.
        /// </summary>
        private int MinDist(int[] dist, bool[] vis)
        {
            int min = int.MaxValue, idx = -1;
            for (int i = 0; i < nodos; i++)
            {
                if (!vis[i] && dist[i] < min)
                {
                    min = dist[i];
                    idx = i;
                }
            }
            return idx;
        }

        #endregion

        #region Floyd–Warshall

        /// <summary>
        /// Ejecuta Floyd–Warshall para calcular distancias mínimas entre todas las parejas de nodos.
        /// Devuelve un resumen en texto. Para estructuras más ricas, adaptar el método para devolver matrices dist/next.
        /// </summary>
        public string FloydTexto()
        {
            int[,] dist = new int[nodos, nodos];
            int[,] next = new int[nodos, nodos];

            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    dist[i, j] = (i == j) ? 0 : (matriz[i, j] > 0 ? matriz[i, j] : int.MaxValue);
                    next[i, j] = matriz[i, j] > 0 ? j : -1;
                }
            }

            for (int k = 0; k < nodos; k++)
            {
                for (int i = 0; i < nodos; i++)
                {
                    if (dist[i, k] == int.MaxValue) continue;
                    for (int j = 0; j < nodos; j++)
                    {
                        if (dist[k, j] == int.MaxValue) continue;
                        long alt = (long)dist[i, k] + dist[k, j];
                        if (alt < dist[i, j])
                        {
                            dist[i, j] = (int)alt;
                            next[i, j] = next[i, k];
                        }
                    }
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine("Rutas más cortas (Floyd–Warshall):");
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    if (i != j && next[i, j] != -1)
                        sb.AppendLine($"{indiceANombre[i]} → {indiceANombre[j]} = {dist[i, j]}");
                }
            }
            return sb.ToString();
        }

        #endregion

        #region Warshall

        /// <summary>
        /// Calcula la matriz booleana de alcanzabilidad (si existe un camino entre i y j).
        /// </summary>
        public string WarshallTexto()
        {
            bool[,] alc = new bool[nodos, nodos];

            for (int i = 0; i < nodos; i++)
                for (int j = 0; j < nodos; j++)
                    alc[i, j] = matriz[i, j] > 0;

            for (int k = 0; k < nodos; k++)
                for (int i = 0; i < nodos; i++)
                    for (int j = 0; j < nodos; j++)
                        alc[i, j] = alc[i, j] || (alc[i, k] && alc[k, j]);

            var sb = new StringBuilder();
            sb.AppendLine("Matriz de alcance (Warshall):");
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                    sb.Append(alc[i, j] ? "1 " : "0 ");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        #endregion
    }
}
