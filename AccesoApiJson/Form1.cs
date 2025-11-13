using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Windows.Forms;

namespace AccesoApiJson
{
    public partial class Form1 : Form
    {

        private static Pelicula pelicula;

        public Form1()
        {
            InitializeComponent();

            txtBoxBuscador.Text = "tt4154796"; //ID de la pelicula por defecto
            peticionApi();
                
        }



        private async void peticionApi()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri($"https://movie-database-alternative.p.rapidapi.com/?r=json&i={txtBoxBuscador.Text.ToString()}"),
                        Headers =

                        {
                            { "x-rapidapi-key", "db647348bamsh4e1e4913846ca3cp1811b1jsn191c03a2303d" },
                            { "x-rapidapi-host", "movie-database-alternative.p.rapidapi.com" },
                        },
                    };

                    using (var response = await client.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        var body = await response.Content.ReadAsStringAsync();

                        pelicula = JsonConvert.DeserializeObject<Pelicula>(body);

                        if (pelicula.Response != null && pelicula.Response.ToLower() == "true")
                        {
                            mostrarDatos();
                        }
                        else
                        {
                            MessageBox.Show("No se ha encontrado ninguna película con ese ID.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            limpiarDatos();
                        }

                    }
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Error en la conexión: " + ex.Message);
            }
        }

        private void mostrarDatos()
        {
            lblTitulo.Text =  pelicula.Title;
            lblFecha.Text = pelicula.Released;
            lblDirector.Text = pelicula.Director;
            lblActores.Text = pelicula.Actors;
            lblGeneros.Text =pelicula.Genre;
            lblPegi.Text = pelicula.Rated;
            lblMin.Text = pelicula.Runtime;
            if (pelicula.Poster != "N/A")
            {
                imageBox.Load(pelicula.Poster);
            } else
            {
                imageBox.Image = null;
            }
                
        }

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

        private void txtBoxBuscador_TextChanged(object sender, EventArgs e)
        {
            if (txtBoxBuscador.Text.Length >= 9)
            {
                peticionApi();
            }
        }
    }

}