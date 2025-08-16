using Microsoft.AspNetCore.Mvc;
using TAREA_5___BASE_DATOS.Models; 
using MySql.Data.MySqlClient; 
using System.Collections.Generic;

namespace TAREA_5___BASE_DATOS.Controllers
{
    public class PlantasController : Controller
    {

        private readonly string _connectionString = "Server=localhost;Port=3306;Database=plantasperu;Uid=root;Pwd=root;AllowPublicKeyRetrieval=True;";

        public IActionResult Index()
        {
            var listaDePlantas = new List<Planta>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    string sqlQuery = "SELECT PlantaID, Nombre, Origen, Especie, AlturaMaxima, Notas, ImagenURL FROM Plantas";
                    
                    using (var command = new MySqlCommand(sqlQuery, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var planta = new Planta
                            {
                                PlantaID = reader.GetInt32("PlantaID"),
                                Nombre = reader.GetString("Nombre"),
                                Origen = reader.GetString("Origen"),
                                Especie = reader.GetString("Especie"),
                                AlturaMaxima = reader.GetInt32("AlturaMaxima"),
                                Notas = reader.GetString("Notas"),
                                ImagenURL = reader.GetString("ImagenURL")
                            };
                            listaDePlantas.Add(planta);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return View(listaDePlantas);
        }


    }
}