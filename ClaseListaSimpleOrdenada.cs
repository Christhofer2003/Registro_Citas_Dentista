using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro_Citas_Dentista
{
    public class ClaseListaSimpleOrdenada<Tipo> where Tipo : IComparable<Tipo>, IEquatable<Tipo>
    {
        private ClaseNodo<Tipo> _nodoInicial;

        public ClaseListaSimpleOrdenada()
        {
            NodoInicial = null;
        }
        public void Limpiar()
        {
            NodoInicial = null;
        }
        public bool EstaVacia()
        {
            if (_nodoInicial == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private ClaseNodo<Tipo> NodoInicial
        {
            get
            {
                return _nodoInicial;
            }
            set
            {
                _nodoInicial = value;
            }
        }

        public void AgregarNodo(Tipo objeto)
        {
            ClaseNodo<Tipo> nodoNuevo;
            if (EstaVacia())
            {
                nodoNuevo = new ClaseNodo<Tipo>();
                nodoNuevo.ObjetoConDatos = objeto;
                nodoNuevo.Siguiente = default;
                NodoInicial = nodoNuevo;
                return;
            }
            ClaseNodo<Tipo> nodoActual = new ClaseNodo<Tipo>();
            ClaseNodo<Tipo> nodoPrevio = new ClaseNodo<Tipo>();
            nodoActual = NodoInicial;
            do
            {
                if (objeto.Equals(nodoActual.ObjetoConDatos))
                {
                    throw new Exception("No se aceptan duplicados");
                }
                if (objeto.CompareTo(nodoActual.ObjetoConDatos) < 0)
                {
                    if (nodoActual == NodoInicial)
                    {
                        nodoNuevo = new ClaseNodo<Tipo>();
                        nodoNuevo.ObjetoConDatos = objeto;
                        nodoNuevo.Siguiente = nodoActual;
                        NodoInicial = nodoNuevo;
                        return;
                    }
                    else
                    {
                        nodoNuevo = new ClaseNodo<Tipo>();
                        nodoNuevo.ObjetoConDatos = objeto;
                        nodoPrevio.Siguiente = nodoNuevo;
                        nodoNuevo.Siguiente = nodoActual;
                        return;
                    }
                }
                nodoPrevio = nodoActual;
                nodoActual = nodoActual.Siguiente;

            } while (nodoActual != null);
            nodoNuevo = new ClaseNodo<Tipo>();
            nodoNuevo.ObjetoConDatos = objeto;
            nodoPrevio.Siguiente = nodoNuevo;
            nodoNuevo.Siguiente = nodoActual;
            return;
        }

        public Tipo EliminarNodo(Tipo objeto)
        {
            ClaseNodo<Tipo> nodoActual, nodoPrevio, nodoRemovido;

            if (EstaVacia())
            {
                throw new Exception("La lista esta vacia");
            }

            nodoActual = NodoInicial;
            nodoPrevio = NodoInicial;

            do
            {
                if (objeto.Equals(nodoActual.ObjetoConDatos))
                {
                    nodoRemovido = new ClaseNodo<Tipo>();
                    nodoRemovido = nodoActual;

                    if (objeto.Equals(NodoInicial.ObjetoConDatos))
                    {
                        NodoInicial = nodoActual.Siguiente;
                        nodoActual = null;
                        return (nodoRemovido.ObjetoConDatos);
                    }
                    else
                    {
                        nodoPrevio.Siguiente = nodoActual.Siguiente;
                        nodoActual = null;
                        return (nodoRemovido.ObjetoConDatos);
                    }
                }
                nodoPrevio = nodoActual;
                nodoActual = nodoActual.Siguiente;

            } while (nodoActual != null);

            throw new Exception("No se encontro el objeto que desea remover");
        }

        public Tipo BuscarNodo(Tipo objeto)
        {
            if (!EstaVacia())
            {
                ClaseNodo<Tipo> nodoActual = NodoInicial;
                while (nodoActual != null)
                {
                    if (objeto.Equals(nodoActual.ObjetoConDatos))
                    {
                        return nodoActual.ObjetoConDatos;
                    }
                    nodoActual = nodoActual.Siguiente;
                }
                return default(Tipo);
            }
            return default(Tipo);

        }

        public IEnumerator<Tipo> GetEnumerator()
        {
            if (EstaVacia())
            {
                yield break;
            }
            ClaseNodo<Tipo> nodoActual = new ClaseNodo<Tipo>();
            nodoActual = NodoInicial;
            do
            {
                yield return (nodoActual.ObjetoConDatos);
                nodoActual = nodoActual.Siguiente;
            } while (nodoActual != null);
            yield break;
        }

        public void Vaciar()
        {
            if (!EstaVacia())
            {
                ClaseNodo<Tipo> nodoActual = new ClaseNodo<Tipo>();
                ClaseNodo<Tipo> nodoPrevio = new ClaseNodo<Tipo>();
                nodoActual = NodoInicial;
                while (nodoActual != null)
                {
                    nodoPrevio = nodoActual;
                    nodoActual = nodoActual.Siguiente;
                    nodoPrevio = null;
                }
                NodoInicial = null;
                return;
            }
        }

        ~ClaseListaSimpleOrdenada()
        {
            Vaciar();
        }
    }
}
