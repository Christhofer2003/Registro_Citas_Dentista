using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Registro_Citas_Dentista
{
    public class ConexionMongo
    {
        private static IMongoDatabase database;

        public static IMongoDatabase ObtenerBaseDatos()
        {
            if (database == null)
            {
                var cliente = new MongoClient("mongodb://localhost:27017");
                database = cliente.GetDatabase("ConsultorioDB"); 
            }
            return database;
        }
    }
}
