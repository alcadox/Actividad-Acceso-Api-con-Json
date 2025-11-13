using Newtonsoft.Json; // Librería para convertir (serializar/deserializar) JSON a objetos de C#
using System;
using System.Net.Http;
using System.Windows.Forms;

namespace AccesoApiJson
{
    public partial class Form1 : Form
    {
        // Objeto de tipo Pelicula donde se guardarán los datos obtenidos del JSON
        private static Pelicula pelicula;

        public Form1()
        {
            InitializeComponent();

            // Establece un ID de película por defecto (en este caso, Avengers: Endgame)
            txtBoxBuscador.Text = "tt4154796";

            // Llama a la API al iniciar el formulario
            peticionApi();
        }

        // Método asíncrono que realiza la petición HTTP a la API
        private async void peticionApi()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Se prepara la solicitud HTTP GET con los encabezados requeridos por la API
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri($"https://movie-database-alternative.p.rapidapi.com/?r=json&i={txtBoxBuscador.Text.ToString()}"),
                        Headers =
                        {
                            { "x-rapidapi-key", "db647348bamsh4e1e4913846ca3cp1811b1jsn191c03a2303d" }, // Clave de acceso a la API
                            { "x-rapidapi-host", "movie-database-alternative.p.rapidapi.com" }, // Host de la API
                        },
                    };

                    // Envía la petición a la API y espera la respuesta
                    using (var response = await client.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode(); // Lanza una excepción si la respuesta no es exitosa
                        var body = await response.Content.ReadAsStringAsync(); // Obtiene el contenido JSON como texto

                        // Convierte (deserializa) el JSON recibido a un objeto de tipo Pelicula
                        pelicula = JsonConvert.DeserializeObject<Pelicula>(body);

                        // Comprueba si la respuesta de la API es válida
                        if (pelicula.Response != null && pelicula.Response.ToLower() == "true")
                        {
                            mostrarDatos(); // Muestra la información en los labels
                        }
                        else
                        {
                            // Si no se encuentra la película, muestra un aviso y limpia los datos del formulario
                            MessageBox.Show("No se ha encontrado ninguna película con ese ID.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            limpiarDatos();
                        }
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                // Captura errores de conexión o de la petición HTTP
                MessageBox.Show("Error en la conexión: " + ex.Message);
            }
        }

        // Método que muestra los datos obtenidos en los controles del formulario
        private void mostrarDatos()
        {
            lblTitulo.Text = pelicula.Title;
            lblFecha.Text = pelicula.Released;
            lblDirector.Text = pelicula.Director;
            lblActores.Text = pelicula.Actors;
            lblGeneros.Text = pelicula.Genre;
            lblPegi.Text = pelicula.Rated;
            lblMin.Text = pelicula.Runtime;

            // Si existe una imagen del póster, la carga en el PictureBox
            if (pelicula.Poster != "N/A")
            {
                imageBox.Load(pelicula.Poster);
            }
            else
            {
                imageBox.Image = null;
            }
        }

        // Limpia los campos del formulario (en caso de error o sin resultados)
        private void limpiarDatos()
        {
            lblTitulo.Text = "-";
            lblFecha.Text = "-";
            lblDirector.Text = "-";
            lblActores.Text = "-";
            lblGeneros.Text = "-";
            lblPegi.Text = "-";
            lblMin.Text = "-";
            imageBox.Image = null;
        }

        // Cada vez que se cambia el texto del cuadro de búsqueda, si el texto tiene 9 caracteres (ID completo), se hace la petición

        private void txtBoxBuscador_TextChanged(object sender, EventArgs e)
        {
            if (txtBoxBuscador.Text.Length >= 9)
            {
                peticionApi();
            }
        }
    }
}
