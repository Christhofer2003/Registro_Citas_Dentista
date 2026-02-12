using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Registro_Citas_Dentista
{
    
        public class CitaDAO
        {
            
            private IMongoCollection<Citas> coleccion;

            public CitaDAO()
            {
                var db = ConexionMongo.ObtenerBaseDatos();
                coleccion = db.GetCollection<Citas>("Citas");
            }

            
            public void Insertar(Citas cita)
            {
                coleccion.InsertOne(cita);
            }

            
            public List<Citas> ObtenerTodas()
            {
                return coleccion.Find(_ => true).ToList();
            }

            
            public void Eliminar(int clave)
            {
                var filtro = Builders<Citas>.Filter.Eq(c => c.Clave, clave);
                coleccion.DeleteOne(filtro);
            }

                public void Actualizar(Citas original, Citas editada)
                {
                    var filtro = Builders<Citas>.Filter.Eq(c => c.Clave, original.Clave);
                    var builder = Builders<Citas>.Update;
                    var cambios = new List<UpdateDefinition<Citas>>();

                    if (original.Nombre != editada.Nombre)
                        cambios.Add(builder.Set(c => c.Nombre, editada.Nombre));

                    if (original.Edad != editada.Edad)
                        cambios.Add(builder.Set(c => c.Edad, editada.Edad));

                    if (original.Telefono != editada.Telefono)
                        cambios.Add(builder.Set(c => c.Telefono, editada.Telefono));

                    if (original.Sexo != editada.Sexo)
                        cambios.Add(builder.Set(c => c.Sexo, editada.Sexo));

                    if (original.FechaCitas != editada.FechaCitas)
                        cambios.Add(builder.Set(c => c.FechaCitas, editada.FechaCitas));

                    if (cambios.Count > 0)
                        coleccion.UpdateOne(filtro, builder.Combine(cambios));
                }

                public void EliminarTodos()
                {
                    coleccion.DeleteMany(_ => true);
                }
        }
}
