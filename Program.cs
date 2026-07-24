using System;

namespace CineReservasPro
{
    class Program
    {
        //Punto de entrada a la app
        public static void Main(string[] args)
        {
            try
            {
                //Declarar un arreglo unidimensional con la cartelera de películas
                string[] peliculas = { "Dune: Parte dos", "Kimetsu no Yaiba", "El conjuro 4", "Superman", "Interstelar" };

                //Definimos cantidad de salas disponibles(cada sala tendra su propio mapa 2d de asientos)
                int numeroSalas = 3;

                int[][,] salas = new int[numeroSalas][,];

                for (int i = 0; i < numeroSalas; i++)
                {
                    salas[i] = new int[7, 10];
                }
                decimal[] precioPorFila = { 12.0m, 12.0m, 15.0m, 18.0m, 18.0m };

                //Inicializamos acumuladores para estadisticas
                int totalBoletosVendidos = 0;
                decimal totalRecaudado = 0m;

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("CINE RESERVAS");

                    Console.WriteLine("Cartelera disponible");
                    for (int i = 0; i < peliculas.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {peliculas[i]}");
                    }

                    //Mostrar el menu
                    Console.WriteLine("\nMenu Principal");
                    Console.WriteLine("1. Ver todos los asientos de una sala");
                    Console.WriteLine("2. Reservar asientos(s)");
                    Console.WriteLine("3. Cancelar Reserva");
                    Console.WriteLine("4. Ver resumen de ventas");
                    Console.WriteLine("5. Cambiar precios por fila");
                    Console.WriteLine("0. Salir");

                    int op = LeerEnteroSeguro("\nElige una opción:", 0, 5);

                    if (op == 0)
                    {
                        Console.WriteLine("\nGracias por usar Cine Reservas Pro. Hasta luego!");
                        break;
                    }
                    else if (op == 1)
                    {
                        //Pedimos número de sala a elegir
                        int sala = LeerEnteroSeguro($"\nEstado de la sala (1-{numeroSalas}):", 1, numeroSalas) - 1;
                        Console.WriteLine($"\nEstado de la sala #{sala + 1}");
                        MostrarSala(salas[sala]);
                    }
                    else if (op == 2)
                    {
                        int sala = LeerEnteroSeguro($"Elige sala (1-{numeroSalas}): ", 1, peliculas.Length) - 1;
                        int idxPeli = LeerEnteroSeguro($"Elige pelicula (1-{peliculas.Length}): ", 1, peliculas.Length) - 1;

                        Console.WriteLine($"\nMapa de asientos de la sala {sala + 1} ({peliculas[idxPeli]})");
                        MostrarSala(salas[sala]);

                        //Preguntamos al usuario cuantos asientos desea reservar
                        int cantidad = LeerEnteroSeguro("\n ¿Cuántos asientos deseas reservar? (1-10)", 1, 10);

                        //Acumulador del costo total
                        decimal costoCompra = 0;

                        for (int r = 0; r < cantidad; r++)
                        {
                            Console.WriteLine($"Reserva #{r + 1} de {cantidad}");

                            int fila = LeerEnteroSeguro("\nIngrese fila (0-6)", 0, salas[sala].GetLength(0) - 1);
                            int columna = LeerEnteroSeguro("\nIngrese columna (0-9)", 0, salas[sala].GetLength(1) - 1);

                            if (salas[sala][fila, columna] == 1)
                            {
                                Console.WriteLine("Ese asiento ya esta ocupado. Elige otro");
                                r--;
                                continue;
                            }

                            salas[sala][fila, columna] = 1;

                            //Sumamos el precio correspondiente
                            decimal precioAsiento = precioPorFila[fila];
                            costoCompra += precioAsiento;

                            totalBoletosVendidos++;
                            totalRecaudado += precioAsiento;

                            Console.WriteLine($"Asiento reservado (fila{fila}, col{columna} - precio ${precioAsiento:0.00})");
                            Console.WriteLine("\nMapa actualizado");
                            MostrarSala(salas[sala]);
                        }
                    }
                    else if (op == 3)
                    {
                        int sala = LeerEnteroSeguro($"Elige sala (1-{numeroSalas}): ", 1, numeroSalas) - 1;
                        int fila = LeerEnteroSeguro("Ingrese fila (0-6): ", 0, salas[sala].GetLength(0) - 1);
                        int col = LeerEnteroSeguro("Ingrese columna (0-9): ", 0, salas[sala].GetLength(1) - 1);

                        if (salas[sala][fila, col] == 1)
                        {
                            salas[sala][fila, col] = 0;
                            totalBoletosVendidos--;
                            totalRecaudado -= precioPorFila[fila];
                            Console.WriteLine("Reserva cancelada exitosamente.");
                        }
                        else
                        {
                            Console.WriteLine("Ese asiento no está ocupado.");
                        }
                        Pausa();
                    }
                    else if (op == 4)
                    {
                        Console.WriteLine("\n--- Resumen de Ventas ---");
                        Console.WriteLine($"Total boletos vendidos: {totalBoletosVendidos}");
                        Console.WriteLine($"Total recaudado: ${totalRecaudado:0.00}");
                        Pausa();
                    }
                    else if (op == 5)
                    {
                        Console.WriteLine("\n--- Cambiar precios por fila ---");
                        for (int f = 0; f < precioPorFila.Length; f++)
                        {
                            Console.WriteLine($"Fila {f} → Precio actual: ${precioPorFila[f]:0.00}");
                            decimal nuevo = LeerDecimalSeguro($"Nuevo precio para fila {f}: ", 5.0m, 50.0m);
                            precioPorFila[f] = nuevo;
                        }
                        Console.WriteLine("Precios actualizados.");
                        Pausa();
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Ocurrio un error");
            }
        }
        static void MostrarSala(int[,] sala)
        {
            // Encabezado de columnas
            Console.Write("   ");
            for (int c = 0; c < sala.GetLength(1); c++)
            {
                Console.Write($"{c,2}");
            }
            Console.WriteLine();

            Console.WriteLine(new String('-', sala.GetLength(1) * 3 + 4));

            for (int f = 0; f < sala.GetLength(0); f++)
            {
                Console.Write($"{f,2}");
                for (int c = 0; c < sala.GetLength(1); c++)
                {
                    char simbolo = sala[f, c] == 0 ? ' ' : 'X';
                    Console.Write($"[{simbolo}]");
                }
                Console.WriteLine();
            }
            Pausa();
        }

        static int ContarOcupados(int[,] sala)
        {
            int count = 0;

            for (int f = 0; f < sala.GetLength(0); f++)
            {
                for (int c = 0; c < sala.GetLength(0); c++)
                {
                    if (sala[f, c] == 1)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        static int LeerEnteroSeguro(String mensaje, int minimo, int maximo)
        {
            while (true)
            {
                Console.Write(mensaje);

                try
                {
                    String? input = Console.ReadLine();
                    if (input == null)
                    {
                        Console.WriteLine("Entrada no válida(vacía). Intente de nuevo");
                        continue;
                    }

                    int valor = int.Parse(input);

                    if (valor < minimo || valor > maximo)
                    {
                        Console.WriteLine($"Debe estar entre {minimo} y {maximo}");
                        continue;
                    }
                    return valor;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Debes ingresar un número entero. Intente de nuevo");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Número fuera de rango permitido por el sistema. Intenta de nuevo");
                }
            }
        }
        static decimal LeerDecimalSeguro(String mensaje, decimal minimo, decimal maximo)
        {
            while (true)
            {
                Console.Write(mensaje);

                try
                {
                    String? input = Console.ReadLine();
                    if (input == null)
                    {
                        Console.WriteLine("Entrada no válida(vacía). Intente de nuevo");
                        continue;
                    }

                    decimal valor = decimal.Parse(input);

                    if (valor < minimo || valor > maximo)
                    {
                        Console.WriteLine($"Debe estar entre {minimo:0.00} y {maximo:0.00}");
                        continue;
                    }
                    return valor;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Debes ingresar un número entero. Intente de nuevo");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Número fuera de rango permitido por el sistema. Intenta de nuevo");
                }
            }
        }
        static void Pausa()
        {
            Console.WriteLine("\nPresione ENTER para continuar");
            Console.ReadLine();
        }
    }
}