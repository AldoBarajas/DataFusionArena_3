using DataFusionArena_3;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DataFusionArena_3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			InicializarBD();

			var data = new List<DataItem>();

			data.AddRange(LeerJson());
			data.AddRange(LeerCsv());
			data.AddRange(LeerBD());

			var agrupados = AgruparPorCategoria(data);
			var indice = CrearIndicePorId(data);

			// Pruebas
			Console.WriteLine($"Total de registros: {data.Count}");
			Console.WriteLine($"Total de categorias: {agrupados.Count}");
			Console.WriteLine($"Total en indice: {indice.Count}");

			foreach (var categoria in agrupados)
			{
				Console.WriteLine($"\nCategoria: {categoria.Key}");

				foreach (var item in categoria.Value)
				{
					Console.WriteLine($"- {item.Nombre}");
				}
			}

			Console.WriteLine("\nBusqueda por ID (ejemplo ID=1):");
			if (indice.ContainsKey("1"))
			{
				var item = indice["1"];
				Console.WriteLine($"{item.Nombre} - {item.Categoria}");
			}
		}

		// ---------------- JSON ----------------
		static List<DataItem> LeerJson()
		{
			var lista = new List<DataItem>();

			string path = "Data/users.json";

			if (!File.Exists(path))
			{
				Console.WriteLine("Archivo JSON no encontrado");
				return lista;
			}

			string json = File.ReadAllText(path);

			var users = JsonSerializer.Deserialize<List<UserJson>>(json);

			if (users == null)
			{
				Console.WriteLine("Error al deserializar JSON");
				return lista;
			}

			foreach (var u in users)
			{
				lista.Add(new DataItem
				{
					Id = u.id.ToString(),
					Nombre = u.name ?? "Sin nombre",
					Categoria = u.company != null ? u.company.name : "Sin categoria"
				});
			}

			return lista;
		}

		// ---------------- CSV ----------------
		static List<DataItem> LeerCsv()
		{
			var lista = new List<DataItem>();

			string path = "Data/iris.csv";

			if (!File.Exists(path))
			{
				Console.WriteLine("Archivo CSV no encontrado");
				return lista;
			}

			var lines = File.ReadAllLines(path);

			for (int i = 1; i < lines.Length; i++)
			{
				var parts = lines[i].Split(',');

				if (parts.Length < 5) continue;

				lista.Add(new DataItem
				{
					Id = i.ToString(),
					Nombre = parts[0],
					Categoria = parts[4]
				});
			}

			return lista;
		}

		// ---------------- BASE DE DATOS ----------------
		static void InicializarBD()
		{
			var connection = new SqliteConnection("Data Source=data.db");
			connection.Open();

			var command = connection.CreateCommand();

			command.CommandText = @"
            CREATE TABLE IF NOT EXISTS productos (
                producto_id INTEGER PRIMARY KEY,
                nombre TEXT,
                categoria TEXT
            );

            DELETE FROM productos;

            INSERT INTO productos (nombre, categoria) VALUES
            ('Laptop', 'Tecnologia'),
            ('Mouse', 'Tecnologia'),
            ('Silla', 'Muebles');
            ";

			command.ExecuteNonQuery();
		}

		static List<DataItem> LeerBD()
		{
			var lista = new List<DataItem>();

			var connection = new SqliteConnection("Data Source=data.db");
			connection.Open();

			var command = connection.CreateCommand();
			command.CommandText = "SELECT * FROM productos";

			var reader = command.ExecuteReader();

			while (reader.Read())
			{
				lista.Add(new DataItem
				{
					Id = reader["producto_id"].ToString(),
					Nombre = reader["nombre"].ToString(),
					Categoria = reader["categoria"].ToString()
				});
			}

			return lista;
		}

		static Dictionary<string, List<DataItem>> AgruparPorCategoria(List<DataItem> data)
		{
			var diccionario = new Dictionary<string, List<DataItem>>();

			foreach (var item in data)
			{
				if (!diccionario.ContainsKey(item.Categoria))
				{
					diccionario[item.Categoria] = new List<DataItem>();
				}

				diccionario[item.Categoria].Add(item);
			}

			return diccionario;
		}

		static Dictionary<string, DataItem> CrearIndicePorId(List<DataItem> data)
		{
			var indice = new Dictionary<string, DataItem>();

			foreach (var item in data)
			{
				if (!indice.ContainsKey(item.Id))
				{
					indice[item.Id] = item;
				}
			}

			return indice;
		}
	}

	// ----------- CLASES JSON -----------

	public class UserJson
	{
		public int id { get; set; }
		public string name { get; set; }
		public Company company { get; set; }
	}

	public class Company
	{
		public string name { get; set; }
	}
}