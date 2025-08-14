

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFinalCiudadRutas
{
    public partial class FrmRutas : Form
    {
        class Grafo
        {
            public int CantNodos { get; private set; }
            public int[,] MatrizPesos;                        //Matriz de adyacencia para pesos
            public Dictionary<string, int> IndicexNombre;     // indice Diccionario que traduce nombre del nodo a su índice
            public Dictionary<int, string> NombrexIndice;    // name Diccionario que traduce índice del nodo a su nombre

            public Grafo(List<string> nombres)
            {
                CantNodos = nombres.Count;
                MatrizPesos = new int[CantNodos, CantNodos];
                IndicexNombre = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);       // permite buscar por nombre ignorando mayúsculas/minúsculas.
                NombrexIndice = new Dictionary<int, string>();
                
                for (int i = 0; i < CantNodos; i++)
                {
                    IndicexNombre[nombres[i]] = i;
                    NombrexIndice[i] = nombres[i];
                }
            }

            public void AddEdge(string u, string v, int peso)          
            {
                int i = IndicexNombre[u], j = IndicexNombre[v];
                MatrizPesos[i, j] = peso;       // no dirigida
                MatrizPesos[j, i] = peso;
            }

            public (int dist, List<int> path) Dijkstra(string origenNombre, string destinoNombre)         ///camino más corto entre origen y destino DIJKSTRA
            {
                int origen = IndicexNombre[origenNombre];
                int destino = IndicexNombre[destinoNombre];

                int[] distancias = new int[CantNodos];
                bool[] visitado = new bool[CantNodos];
                int[] anterior = new int[CantNodos];

                for (int i = 0; i < CantNodos; i++)
                {
                    distancias[i] = int.MaxValue;
                    visitado[i] = false;
                    anterior[i] = -1;
                }
                distancias[origen] = 0;

                for (int c = 0; c < CantNodos - 1; c++)
                {
                    int u = -1, best = int.MaxValue;

                    for (int i = 0; i < CantNodos; i++)
                        if (!visitado[i] && distancias[i] < best) { best = distancias[i]; u = i; }
                    if (u == -1) break;
                    visitado[u] = true;

                    for (int v = 0; v < CantNodos; v++)
                    {
                        if (!visitado[v] && MatrizPesos[u, v] > 0 && distancias[u] != int.MaxValue)
                        {
                            int nd = distancias[u] + MatrizPesos[u, v];
                            if (nd < distancias[v])
                            {
                                distancias[v] = nd;
                                anterior[v] = u;
                            }
                        }
                    }
                }

                var ruta = new List<int>();
                if (origen == destino)
                {
                    ruta.Add(origen);
                    return (0, ruta);
                }
                if (anterior[destino] == -1) return (int.MaxValue, ruta);

                int cur = destino;
                while (cur != -1)
                {
                    ruta.Add(cur);
                    cur = anterior[cur];
                }
                ruta.Reverse();
                return (distancias[destino], ruta);
            }

            public (int[,] dist, int[,] next) Floyd()                          ////FLOYD -Todas las rutas optimas             
            {
                int[,] dist = new int[CantNodos, CantNodos];
                int[,] next = new int[CantNodos, CantNodos];

                for (int i = 0; i < CantNodos; i++)
                    for (int j = 0; j < CantNodos; j++)
                    {
                        if (i == j) { dist[i, j] = 0; next[i, j] = j; }
                        else if (MatrizPesos[i, j] > 0) { dist[i, j] = MatrizPesos[i, j]; next[i, j] = j; }
                        else { dist[i, j] = int.MaxValue; next[i, j] = -1; }
                    }

                for (int k = 0; k < CantNodos; k++)
                    for (int i = 0; i < CantNodos; i++)
                        for (int j = 0; j < CantNodos; j++)
                            if (dist[i, k] != int.MaxValue && dist[k, j] != int.MaxValue &&
                                dist[i, k] + dist[k, j] < dist[i, j])
                            {
                                dist[i, j] = dist[i, k] + dist[k, j];
                                next[i, j] = next[i, k];
                            }

                return (dist, next);
            }

            public List<int> ReconstruirCaminoFloyd(int[,] next, int u, int v)
            {
                if (next[u, v] == -1) return new List<int>();
                var ruta = new List<int> { u };
                while (u != v)
                {
                    u = next[u, v];
                    ruta.Add(u);
                }
                return ruta;
            }

            public bool[,] Warshall()                                         // WARSHALL - Verifica si existe un camino entre todos los pares de nodos

            {
                bool[,] R = new bool[CantNodos, CantNodos];
                for (int i = 0; i < CantNodos; i++)
                    for (int j = 0; j < CantNodos; j++)
                        R[i, j] = (MatrizPesos[i, j] > 0);
                for (int i = 0; i < CantNodos; i++) R[i, i] = true;

                for (int k = 0; k < CantNodos; k++)
                    for (int i = 0; i < CantNodos; i++)
                        for (int j = 0; j < CantNodos; j++)
                            R[i, j] = R[i, j] || (R[i, k] && R[k, j]);

                return R;
            }
        }

        private Grafo grafo;

        public FrmRutas()
        {
            InitializeComponent();
            this.Load += FrmRutas_Load;
        }

        private void FrmRutas_Load(object sender, EventArgs e)
        {
            ConstruirGrafoDesdeMapa();
            PoblarUI();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // adapta sin recortar ni deformar
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        }

        private void ConstruirGrafoDesdeMapa()
        {
            var nombres = new List<string> {
                "Parque Norte", "Familia Rodríguez", "UCR", "Familia Herrera", "Clínica Roja", "Banco Gris",
                "Centro Comercial Rojo", "Centro Comercial Naranja", "Rotonda Gris", "Iglesia",
                "Parque Central", "Parque Sur", "Familia López (verde)", "Familia López (roja)", "Familia Pérez"
            };
            grafo = new Grafo(nombres);

            grafo.AddEdge("Parque Norte", "Familia Rodríguez", 4);
            grafo.AddEdge("Parque Norte", "Familia Pérez", 3);
            grafo.AddEdge("Familia Rodríguez", "UCR", 5);
            grafo.AddEdge("Familia Rodríguez", "Familia Pérez", 3);
            grafo.AddEdge("Familia Rodríguez", "Parque Central", 5);
            grafo.AddEdge("Familia Rodríguez", "Clínica Roja", 5);
            grafo.AddEdge("UCR", "Familia Herrera", 6);
            grafo.AddEdge("UCR", "Clínica Roja", 2);
            grafo.AddEdge("UCR", "Banco Gris", 1);
            grafo.AddEdge("Familia Herrera", "Banco Gris", 4);
            grafo.AddEdge("Clínica Roja", "Banco Gris", 1);
            grafo.AddEdge("Clínica Roja", "Parque Central", 1);
            grafo.AddEdge("Banco Gris", "Centro Comercial Rojo", 4);
            grafo.AddEdge("Banco Gris", "Iglesia", 1);
            grafo.AddEdge("Centro Comercial Rojo", "Centro Comercial Naranja", 3);
            grafo.AddEdge("Centro Comercial Rojo", "Iglesia", 1);
            grafo.AddEdge("Centro Comercial Naranja", "Rotonda Gris", 3);
            grafo.AddEdge("Centro Comercial Naranja", "Parque Sur", 2);
            grafo.AddEdge("Rotonda Gris", "Parque Sur", 3);
            grafo.AddEdge("Iglesia", "Parque Central", 1);
            grafo.AddEdge("Iglesia", "Parque Sur", 1);
            grafo.AddEdge("Parque Central", "Familia López (verde)", 5);
            grafo.AddEdge("Parque Central", "Familia López (roja)", 4);
            grafo.AddEdge("Parque Sur", "Familia López (verde)", 1);
            grafo.AddEdge("Parque Sur", "Familia López (roja)", 2);
            grafo.AddEdge("Familia López (verde)", "Familia López (roja)", 2);
            grafo.AddEdge("Familia López (verde)", "Familia Pérez", 2);
            grafo.AddEdge("Familia López (roja)", "Familia Pérez", 5);
        }

        private void PoblarUI()
        {
            cboFrom.Items.AddRange(grafo.NombrexIndice.Values.ToArray());
            cboTo.Items.AddRange(grafo.NombrexIndice.Values.ToArray());
        }

        private void BtnDijkstra_Click(object sender, EventArgs e)
        {
            string origen = cboFrom.Text;
            string destino = cboTo.Text;
            var (dist, path) = grafo.Dijkstra(origen, destino);

            if (path.Count == 0)
            {
                MessageBox.Show("No existe una ruta entre los puntos seleccionados.");
                return;
            }

            string rutaTexto = string.Join(" -> ", path.Select(i => grafo.NombrexIndice[i]));
            MessageBox.Show($"Ruta más corta de {origen} a {destino}:\nDistancia: {dist}\nRuta: {rutaTexto}");
        }

        private void BtnFloyd_Click(object sender, EventArgs e)
        {
            var (dist, next) = grafo.Floyd();
            string resultado = "Rutas más cortas entre todos los pares:\n\n";

            for (int i = 0; i < grafo.CantNodos; i++)
            {
                for (int j = 0; j < grafo.CantNodos; j++)
                {
                    if (i == j || dist[i, j] == int.MaxValue) continue;
                    var ruta = grafo.ReconstruirCaminoFloyd(next, i, j);
                    string textoRuta = string.Join(" -> ", ruta.Select(p => grafo.NombrexIndice[p]));
                    resultado += $"De {grafo.NombrexIndice[i]} a {grafo.NombrexIndice[j]} (dist: {dist[i, j]}): {textoRuta}\n";
                }
            }

            MessageBox.Show(resultado);
        }

        private void BtnWarshall_Click(object sender, EventArgs e)
        {
            string origen = cboFrom.Text;
            string destino = cboTo.Text;
            bool[,] R = grafo.Warshall();
            int i = grafo.IndicexNombre[origen];
            int j = grafo.IndicexNombre[destino];

            if (R[i, j])
                MessageBox.Show($"Sí existe un camino entre {origen} y {destino}.");
            else
                MessageBox.Show($"No existe un camino entre {origen} y {destino}.");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
