// programa en C# para convertir entre coordenadas rectangulares, cilindricas y esfericas
//Creado por: Cruz Hernandez William
//GitHub: Amonill
//Fecha: 2022
//Esime Culhuacan
//Calculo vectorial

using System;

// se inicia el namespace ConversionCoordenadas
namespace ConversionCoordenadas
{
    // se define la clase Rectangulares
    class Rectangulares
    {
        // atributos privados para las coordenadas rectangulares
        private double x, y, z;

        // metodo para asignar las coordenadas
        public void AsignarCoordenadas()
        {
            Console.Write("Ingrese x: ");
            x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese y: ");
            y = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese z: ");
            z = Convert.ToDouble(Console.ReadLine());
        }

        // metodo para mostrar las coordenadas
        public void MostrarCoordenadas()
        {
            Console.WriteLine($"Coordenadas rectangulares: ({x}, {y}, {z})");
        }

        // metodos para obtener las coordenadas
        public double ObtenerX() { return x; }
        public double ObtenerY() { return y; }
        public double ObtenerZ() { return z; }

        // metodo para convertir a coordenadas cilindricas
        public void ACilindricas()
        {
            // conversion a coordenadas cilindricas
            // rho es la distancia al origen en el plano xy
            // Math.Sqrt se usa para la raiz cuadrada
            double rho = Math.Sqrt(x * x + y * y);

            // phi es el angulo en el plano xy desde el eje x positivo
            // atan2 se usa para obtener el angulo correcto en todos los cuadrantes
            double phi = Math.Atan2(y, x);
            Console.WriteLine($"Coordenadas cilíndricas: (ρ={rho:F4}, φ={phi:F4} rad, z={z})");
        }

        // metodo para convertir a coordenadas esfericas
        public void AEsfericas()
        {
            // conversion a coordenadas esfericas
            // r es la distancia al origen
            double r = Math.Sqrt(x * x + y * y + z * z);

            // theta es el angulo desde el eje z positivo
            // acos se usa para obtener el angulo correcto desde el eje z
            double theta = Math.Acos(z / r);

            // phi es el angulo en el plano xy desde el eje x positivo
            double phi = Math.Atan2(y, x);
            Console.WriteLine($"Coordenadas esféricas: (r={r:F4}, θ={theta:F4} rad, φ={phi:F4} rad)");
        }
    }

    // se define la clase Cilindricas
    class Cilindricas
    {
        // atributos privados para las coordenadas cilindricas
        private double rho, phi, z;

        // metodo para asignar las coordenadas
        public void AsignarCoordenadas()
        {
            Console.Write("Ingrese ρ (rho): ");
            rho = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese φ (phi) en radianes: ");
            phi = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese z: ");
            z = Convert.ToDouble(Console.ReadLine());
        }

        // metodo para mostrar las coordenadas
        public void MostrarCoordenadas()
        {
            Console.WriteLine($"Coordenadas cilíndricas: (ρ={rho}, φ={phi:F4} rad, z={z})");
        }

        // metodos para obtener las coordenadas
        public double ObtenerRho() { return rho; }
        public double ObtenerPhi() { return phi; }
        public double ObtenerZ() { return z; }

        // metodo para convertir a coordenadas rectangulares
        public void ARectangulares()
        {
            // conversion a coordenadas rectangulares
            // Math.Cos y Math.Sin se usan para las funciones trigonométricas
            // x e y se calculan usando rho y phi
            // z se mantiene igual
            double x = rho * Math.Cos(phi);
            double y = rho * Math.Sin(phi);
            Console.WriteLine($"Coordenadas rectangulares: ({x:F4}, {y:F4}, {z})");
        }

        // metodo para convertir a coordenadas esfericas
        public void AEsfericas()
        {
            // conversion a coordenadas esfericas
            // r es la distancia al origen
            double r = Math.Sqrt(rho * rho + z * z);

            // theta es el angulo desde el eje z positivo
            // phi es el angulo en el plano xy desde el eje x positivo
            double theta = Math.Atan2(rho, z);
            Console.WriteLine($"Coordenadas esféricas: (r={r:F4}, θ={theta:F4} rad, φ={phi:F4} rad)");
        }
    }


    // se define la clase Esferica
    class Esferica
    {
        // atributos privados para las coordenadas esfericas
        private double r, theta, phi;

        // metodo para asignar las coordenadas
        public void AsignarCoordenadas()
        {
            Console.Write("Ingrese r: ");
            r = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese θ (theta) en radianes: ");
            theta = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese φ (phi) en radianes: ");
            phi = Convert.ToDouble(Console.ReadLine());
        }

        // metodo para mostrar las coordenadas
        public void MostrarCoordenadas()
        {
            Console.WriteLine($"Coordenadas esféricas: (r={r}, θ={theta:F4} rad, φ={phi:F4} rad)");
        }

        // metodos para obtener las coordenadas
        public double ObtenerR() { return r; }
        public double ObtenerTheta() { return theta; }
        public double ObtenerPhi() { return phi; }

        // metodo para convertir a coordenadas rectangulares
        public void ARectangulares()
        {
            // conversion a coordenadas rectangulares
            // x, y, z se calculan usando r, theta y phi
            // para x se usa r*sin(theta)*cos(phi)
            double x = r * Math.Sin(theta) * Math.Cos(phi);

            // para y se usa r*sin(theta)*sin(phi)
            double y = r * Math.Sin(theta) * Math.Sin(phi);

            // para z se usa r*cos(theta)
            double z = r * Math.Cos(theta);
            Console.WriteLine($"Coordenadas rectangulares: ({x:F4}, {y:F4}, {z:F4})");
        }

        // metodo para convertir a coordenadas cilindricas
        public void ACilindricas()
        {
            // conversion a coordenadas cilindricas
            // rho es la distancia al origen en el plano xy
            double rho = r * Math.Sin(theta);

            // z_val es la componente z
            // theta es el angulo desde el eje z positivo
            // phi es el angulo en el plano xy desde el eje x positivo
            double z_val = r * Math.Cos(theta);
            Console.WriteLine($"Coordenadas cilíndricas: (ρ={rho:F4}, φ={phi:F4} rad, z={z_val:F4})");
        }
    }

    // clase principal para ejecutar el programa
    internal class coordenadas
    {
        static void Main(string[] args)
        {
            // arreglos para almacenar hasta 100 coordenadas de cada tipo
            Rectangulares[] rect = new Rectangulares[100];
            Cilindricas[] cil = new Cilindricas[100];
            Esferica[] esf = new Esferica[100];

            // variable para llevar la cuenta de las coordenadas ingresadas
            int index = 0;
            int opcion;

            // inicializacion de los arreglos
            for (int i = 0; i < 100; i++)
            {
                rect[i] = new Rectangulares();
                cil[i] = new Cilindricas();
                esf[i] = new Esferica();
            }

            // menu principal
            do
            {
                Console.WriteLine("\n=== CONVERSOR DE COORDENADAS ===");
                Console.WriteLine("1. Ingresar coordenadas rectangulares");
                Console.WriteLine("2. Ingresar coordenadas cilíndricas");
                Console.WriteLine("3. Ingresar coordenadas esféricas");
                Console.WriteLine("4. Convertir coordenadas");
                Console.WriteLine("5. Mostrar todas las coordenadas");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                // sentencia switch para manejar las opciones del menu
                switch (opcion)
                {

                    // caso para ingresar coordenadas rectangulares
                    case 1:
                        if (index < 100)
                        {
                            Console.WriteLine("\n--- Ingresar coordenadas rectangulares ---");
                            rect[index].AsignarCoordenadas();
                            index++;
                            Console.WriteLine("Coordenadas guardadas en posición " + (index - 1));
                        }
                        else
                        {
                            Console.WriteLine("Límite de coordenadas alcanzado!");
                        }
                        break;

                    // caso para ingresar coordenadas cilindricas
                    case 2:
                        if (index < 100)
                        {
                            Console.WriteLine("\n--- Ingresar coordenadas cilíndricas ---");
                            cil[index].AsignarCoordenadas();
                            index++;
                            Console.WriteLine("Coordenadas guardadas en posición " + (index - 1));
                        }
                        break;

                    // caso para ingresar coordenadas esfericas
                    case 3:
                        if (index < 100)
                        {
                            Console.WriteLine("\n--- Ingresar coordenadas esféricas ---");
                            esf[index].AsignarCoordenadas();
                            index++;
                            Console.WriteLine("Coordenadas guardadas en posición " + (index - 1));
                        }
                        break;

                    // caso para convertir coordenadas
                    case 4:
                        if (index > 0)
                        {
                            // seleccionar la posicion de las coordenadas a convertir
                            Console.Write($"Ingrese la posición (0-{index - 1}): ");
                            int pos = Convert.ToInt32(Console.ReadLine());

                            // verificar que la posicion sea valida
                            if (pos >= 0 && pos < index)
                            {
                                // menu para seleccionar el tipo de conversion
                                Console.WriteLine("\n--- Conversiones ---");
                                Console.WriteLine("1. Rectangulares -> Cilíndricas y Esféricas");
                                Console.WriteLine("2. Cilíndricas -> Rectangulares y Esféricas");
                                Console.WriteLine("3. Esféricas -> Rectangulares y Cilíndricas");
                                Console.Write("Opción: ");
                                int convOp = Convert.ToInt32(Console.ReadLine());

                                // sentencia switch para manejar las conversiones
                                switch (convOp)
                                {
                                    // caso para convertir de rectangulares a cilindricas y esfericas
                                    case 1:
                                        rect[pos].MostrarCoordenadas();
                                        rect[pos].ACilindricas();
                                        rect[pos].AEsfericas();
                                        break;

                                    // caso para convertir de cilindricas a rectangulares y esfericas
                                    case 2:
                                        cil[pos].MostrarCoordenadas();
                                        cil[pos].ARectangulares();
                                        cil[pos].AEsfericas();
                                        break;

                                    // caso para convertir de esfericas a rectangulares y cilindricas
                                    case 3:
                                        esf[pos].MostrarCoordenadas();
                                        esf[pos].ARectangulares();
                                        esf[pos].ACilindricas();
                                        break;

                                    // caso por defecto para opcion no valida
                                    default:
                                        Console.WriteLine("Opción no válida!");
                                        break;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Posición inválida!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay coordenadas almacenadas!");
                        }
                        break;

                    // caso para mostrar todas las coordenadas almacenadas
                    case 5:
                        if (index > 0)
                        {
                            // mostrar todas las coordenadas rectangulares almacenadas
                            Console.WriteLine("\n--- Todas las coordenadas almacenadas ---");
                            for (int i = 0; i < index; i++)
                            {
                                // mostrar coordenadas rectangulares
                                Console.WriteLine($"Posición {i}:");
                                rect[i].MostrarCoordenadas();
                                Console.WriteLine("-------------------");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay coordenadas almacenadas!");
                        }
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida!");
                        break;
                }

            } while (opcion != 6);

            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}