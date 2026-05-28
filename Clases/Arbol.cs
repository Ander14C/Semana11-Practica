using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        public Nodo raiz_principal = null;
        public void Insertar(ref Nodo raiz, Persona p)
        {
            if(raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = p;

                raiz = nuevo;
            }
            else
            {
                if(p.edad < raiz.dato.edad)
                {
                    Insertar(ref raiz.izq, p);
                }
                else if (p.edad > raiz.dato.edad)
                {
                    Insertar(ref raiz.der, p);
                }
                else
                {
                    Console.WriteLine("Edad duplicada");
                }
            }
        }
        public int Contar(Nodo raiz)
        {
            if (raiz == null)
            {
                return 0;
            }
            else
            {
                return 1 + Contar(raiz.izq) + Contar(raiz.der);
            }
        }
        public void InOrden(Nodo raiz)
        {
            if(raiz != null)
            {
                InOrden(raiz.izq);
                Console.WriteLine(
                $"Nombre: {raiz.dato.nomb}, " +
                $"Apellidos: {raiz.dato.apell}, " +
                $"Edad: {raiz.dato.edad}");
                InOrden(raiz.der);
            }
        }
        public Nodo BuscarNombre(Nodo raiz, string nombre)
        {
            if (raiz == null)
            {
                return null;
            }

            if (raiz.dato.nomb == nombre)
            {
                return raiz;
            }

            Nodo izq = BuscarNombre(raiz.izq, nombre);

            if (izq != null)
            {
                return izq;
            }

            return BuscarNombre(raiz.der, nombre);
        }
        public void MostrarSubArbol(Nodo raiz)
        {
            if (raiz != null)
            {
                Console.WriteLine(
                $"Nombre: {raiz.dato.nomb}, " +
                $"Apellido: {raiz.dato.apell}, " +
                $"Edad: {raiz.dato.edad}");

                MostrarSubArbol(raiz.izq);
                MostrarSubArbol(raiz.der);
            }
        }
        public void MostrarDecendientes(string nombre)
        {
            Nodo encontrado = BuscarNombre(raiz_principal, nombre);

            if (encontrado == null)
            {
                Console.WriteLine("Persona no encontrada");
            }
            else
            {
                Console.WriteLine("Descendientes:");

                MostrarSubArbol(encontrado.izq);
                MostrarSubArbol(encontrado.der);
            }
        }
    }
}
