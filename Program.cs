

using System;

namespace Proyecto1_ImplementacionLista
{
    class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("  PROYECTO 1: HERRAMIENTA INTERACTIVA DE LISTA CIRCULAR    ");
          

            var miLista = new ListaCircularDoble<string>();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n----- MENÚ DE OPCIONES -----");
                Console.WriteLine("1. Agregar elemento al inicio");
                Console.WriteLine("2. Agregar elemento al final");
                Console.WriteLine("3. Eliminar un elemento");
                Console.WriteLine("4. Buscar un elemento");
                Console.WriteLine("5. Mostrar lista hacia adelante");
                Console.WriteLine("6. Mostrar lista hacia atrás");
                Console.WriteLine("7. Verificar si la lista está vacía");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                // Leer la opción del usuario
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese el valor a agregar al inicio: ");
                        string valorInicio = Console.ReadLine();
                        miLista.AgregarInicio(valorInicio);
                        miLista.MostrarAdelante(); 
                        break;

                    case "2":
                        Console.Write("Ingrese el valor a agregar al final: ");
                        string valorFinal = Console.ReadLine();
                        miLista.AgregarFinal(valorFinal);
                        miLista.MostrarAdelante(); 
                        break;

                    case "3":
                        Console.Write("Ingrese el valor a eliminar: ");
                        string valorEliminar = Console.ReadLine();
                        miLista.Eliminar(valorEliminar);
                        miLista.MostrarAdelante(); 
                        break;

                    case "4":
                        Console.Write("Ingrese el valor a buscar: ");
                        string valorBuscar = Console.ReadLine();
                        Nodo<string> nodoEncontrado = miLista.Buscar(valorBuscar);
                        if (nodoEncontrado != null)
                        {
                            Console.WriteLine($"   ¡Éxito! El elemento '{valorBuscar}' fue encontrado en la lista.");
                            Console.WriteLine($"   - Nodo Anterior: [{nodoEncontrado.Anterior.Dato}]");
                            Console.WriteLine($"   - Nodo Siguiente: [{nodoEncontrado.Siguiente.Dato}]");
                        }
                        else
                        {
                            Console.WriteLine($"   El elemento '{valorBuscar}' no se encontró.");
                        }
                        break;

                    case "5":
                        Console.WriteLine("\n--- Mostrando lista hacia adelante ---");
                        miLista.MostrarAdelante();
                        break;

                    case "6":
                        Console.WriteLine("\n--- Mostrando lista hacia atrás ---");
                        miLista.MostrarAtras();
                        break;

                    case "7":
                        Console.WriteLine($"\n¿La lista está vacía? -> {miLista.EstaVacia()}");
                        break;
                        
                    case "8":
                        salir = true;
                        Console.WriteLine("\nSaliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                
            }
        }
    }
}