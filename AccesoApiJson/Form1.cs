using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Windows.Forms;




namespace AccesoApiJson
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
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
                        RequestUri = new Uri("https://movie-database-alternative.p.rapidapi.com/?r=json&i=tt4154796"),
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

                        MessageBox.Show(body); // Muestra la respuesta en un MessageBox
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Error en la conexión: " + ex.Message);
            }
        }
    }
}