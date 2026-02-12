using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Registro_Citas_Dentista
{
    using MongoDB.Bson.Serialization.Attributes;

    public class Citas : IComparable<Citas>, IEquatable<Citas>
    {
        [BsonId] 
        public int Clave
        {
            get { return _intCLave; }
            set
            {
                if (value < 0)
                    throw new Exception("No se permiten valores negativos");

                _intCLave = value;
            }
        }

        private int _intCLave;

        private int _intEdad;
        public int Edad
        {
            get { return _intEdad; }
            set
            {
                if (value < 0)
                    throw new Exception("No se permiten valores negativos");

                _intEdad = value;
            }
        }

        private string _strNombre;
        public string Nombre
        {
            get { return _strNombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("No debe dejar el nombre en blanco");

                _strNombre = value;
            }
        }

        private string _strTelefono;
        public string Telefono
        {
            get { return _strTelefono; }
            set { _strTelefono = value; }
        }

        private string _strSexo;
        public string Sexo
        {
            get { return _strSexo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("No debe dejar el nombre en blanco");

                _strSexo = value;
            }
        }

        private DateTime _dtmFechaCitas;
        public DateTime FechaCitas
        {
            get { return _dtmFechaCitas; }
            set { _dtmFechaCitas = value; }
        }

        public int CompareTo(Citas miCitas)
        {
            return this.Clave.CompareTo(miCitas.Clave);
        }

        public bool Equals(Citas miCitas)
        {
            return this.Clave == miCitas.Clave;
        }
    }
}





