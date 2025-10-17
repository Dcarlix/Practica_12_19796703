using System.Diagnostics;
using System.Drawing.Imaging;
using System.Net.Http;

namespace DemoIntroAsync
{
	public partial class Form1 : Form
	{
		HttpClient httpClient = new HttpClient();
		
		public Form1()
		{
			InitializeComponent();
			httpClient.DefaultRequestHeaders.Clear();
			httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
			httpClient.DefaultRequestHeaders.Add("Accept", "image/avif,image/webp,image/apng,image/*,*/*;q=0.8");
			httpClient.DefaultRequestHeaders.Referrer = new Uri("https://commons.wikimedia.org/");
		}

		private async void button1_Click(object sender, EventArgs e)
		{
			pictureBox1.Visible = true;

			var directorioActual = AppDomain.CurrentDomain.BaseDirectory;
			var destinoBaseSecuencial = Path.Combine(directorioActual, @"Imagenes/resultado-secuencial");
			var destinoBaseParalelo = Path.Combine(directorioActual, @"Imagenes/resultado-paralelo");
			PrepararEjecucion(destinoBaseParalelo, destinoBaseSecuencial);

			Console.WriteLine("inico");
			List<Imagen> imagenes = ObtenerImagenes();
			var sw = new Stopwatch();
			sw.Start();

			foreach (var imagen in imagenes)
			{
				await ProcesarImagen(destinoBaseSecuencial, imagen);
			}
			Console.WriteLine("Secuencial - duracion en segundos: {0}", sw.ElapsedMilliseconds / 1000);

			sw.Reset();
			sw.Start();

			var tareasEnumerable = imagenes.Select(async imagen =>
			{
				await ProcesarImagen(destinoBaseParalelo, imagen);
			});
			await Task.WhenAll(tareasEnumerable);

			Console.WriteLine("Paralelo - duracion en segundos: {0}", sw.ElapsedMilliseconds / 1000);

			sw.Stop();
			pictureBox1.Visible = false;
		}
		private async Task ProcesarImagen(string directorio, Imagen imagen)
		{
			var respuesta = await httpClient.GetAsync(imagen.URL);
			var contenido = await respuesta.Content.ReadAsByteArrayAsync();
			Bitmap bitmap;
			using (var ms = new MemoryStream(contenido))
			{
				bitmap = new Bitmap(ms);
			}
			bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
			var destino = Path.Combine(directorio, imagen.Nombre);
			bitmap.Save(destino);
		}

		private static List<Imagen> ObtenerImagenes()
		{
			var imagenes = new List<Imagen>();
			for (int i = 0; i < 7; i++)
			{
				imagenes.Add(
					new Imagen()
					{
						Nombre = $"Joya de ceren {i}.jpg",
						URL = "https://upload.wikimedia.org/wikipedia/commons/7/7a/ES_JoyadeCeren_06_2011_Estructura_9_Area_2_Tamazcal_2106_zoom_out.jpg"
					});

				imagenes.Add(
					new Imagen()
					{
						Nombre = $"Tazumal {i}.jpg",
						URL = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/df/Templo_tazumal.jpg/960px-Templo_tazumal.jpg?20090228192923"
					});

				imagenes.Add(
					new Imagen()
					{
						Nombre = $"Añil {i}.jpg",
						URL = "https://upload.wikimedia.org/wikipedia/commons/8/83/Indigofera_tinctoria0.jpg?20041028025225"
					});
			}
			return imagenes;
		}

		public void BorrarArchivos(string directorio)
		{
			var archivos = Directory.EnumerateFiles(directorio);
			foreach(var archivo in archivos)
			{
				File.Delete(archivo);
			}
		}


		public void PrepararEjecucion(string destinoBasePralelo, string destinoBaseSecuencial)
		{
			if (!Directory.Exists(destinoBasePralelo))
			{
				Directory.CreateDirectory(destinoBasePralelo);
			}
			if (!Directory.Exists(destinoBaseSecuencial))
			{
				Directory.CreateDirectory(destinoBaseSecuencial);
			}
			BorrarArchivos(destinoBasePralelo);
			BorrarArchivos(destinoBaseSecuencial);
		}


		
	}
}
