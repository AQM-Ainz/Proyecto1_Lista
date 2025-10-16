

using System;
using System.Collections.Generic; 

namespace Proyecto1_ImplementacionLista
{
    
    public class ListaCircularDoble<T>
    {
        private Nodo<T> cabeza;

        public ListaCircularDoble()
        {
            this.cabeza = null;
        }

        public bool EstaVacia()
        {
            return this.cabeza == null;
        }

        public void AgregarInicio(T dato)
        {
            Nodo<T> nuevoNodo = new Nodo<T>(dato);
            if (EstaVacia())
            {
                cabeza = nuevoNodo;
                nuevoNodo.Siguiente = cabeza;
                nuevoNodo.Anterior = cabeza;
            }
            else
            {
                Nodo<T> ultimoNodo = cabeza.Anterior;
                nuevoNodo.Siguiente = cabeza;
                cabeza.Anterior = nuevoNodo;
                nuevoNodo.Anterior = ultimoNodo;
                ultimoNodo.Siguiente = nuevoNodo;
                cabeza = nuevoNodo;
            }
            Console.WriteLine($"-> Agregado al INICIO: '{dato}'");
        }

        public void AgregarFinal(T dato)
        {
            if (EstaVacia())
            {
                AgregarInicio(dato);
            }
            else
            {
                Nodo<T> nuevoNodo = new Nodo<T>(dato);
                Nodo<T> ultimoNodo = cabeza.Anterior;
                nuevoNodo.Siguiente = cabeza;
                cabeza.Anterior = nuevoNodo;
                nuevoNodo.Anterior = ultimoNodo;
                ultimoNodo.Siguiente = nuevoNodo;
                Console.WriteLine($"-> Agregado al FINAL: '{dato}'");
            }
        }
        
        public void MostrarAdelante()
        {
            if (EstaVacia())
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Console.Write("   Recorrido Adelante: Cabeza -> ");
            Nodo<T> actual = cabeza;
            do
            {
                Console.Write($"[{actual.Dato}] -> ");
                actual = actual.Siguiente;
            } while (actual != cabeza);
            Console.WriteLine("(Vuelve a Cabeza)");
        }

        public void MostrarAtras()
        {
            if (EstaVacia())
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Console.Write("   Recorrido Atrás:    Último -> ");
            Nodo<T> ultimo = cabeza.Anterior;
            Nodo<T> actual = ultimo;
            do
            {
                Console.Write($"[{actual.Dato}] -> ");
                actual = actual.Anterior;
            } while (actual != ultimo);
            Console.WriteLine("(Vuelve a Último)");
        }

        public Nodo<T> Buscar(T datoBuscado)
        {
            if (EstaVacia()) return null;

            Nodo<T> actual = cabeza;
            do
            {
                if (EqualityComparer<T>.Default.Equals(actual.Dato, datoBuscado))
                {
                    return actual; 
                }
                actual = actual.Siguiente;
            } while (actual != cabeza);

            return null; 
        }

        public void Eliminar(T datoAEliminar)
        {
            Nodo<T> nodoAEliminar = Buscar(datoAEliminar);

            if (nodoAEliminar == null)
            {
                Console.WriteLine($"-- Intento de eliminar '{datoAEliminar}': No se encontró en la lista.");
                return;
            }

            if (nodoAEliminar.Siguiente == nodoAEliminar && nodoAEliminar.Anterior == nodoAEliminar)
            {
                cabeza = null;
            }
            
            else if (nodoAEliminar == cabeza)
            {
                Nodo<T> ultimoNodo = cabeza.Anterior;
                cabeza = cabeza.Siguiente;
                cabeza.Anterior = ultimoNodo;
                ultimoNodo.Siguiente = cabeza;
            }
           
            else
            {
                Nodo<T> nodoAnterior = nodoAEliminar.Anterior;
                Nodo<T> nodoSiguiente = nodoAEliminar.Siguiente;
                nodoAnterior.Siguiente = nodoSiguiente;
                nodoSiguiente.Anterior = nodoAnterior;
            }
            
            Console.WriteLine($"-- Eliminado exitosamente: '{datoAEliminar}'");
        }
    }
}