int opcion = 0;
string tipo = "";
int duracion=0;
string clasificacion = "";
int hora = 0;
string produccion = "";

do
{
    Console.WriteLine("-------STREAMING-------");
    Console.WriteLine("Opcion 1 (Evaluacion de contenido): ");
    Console.WriteLine("Opcion 2 (Mostrar reglas del sistema): ");
    Console.WriteLine("Opcion 3 (Mostrar Estadistica): ");
    Console.WriteLine("Opcion 4 (Reiniciar Estadisticas): ");
    Console.WriteLine("Opcion 5 (Salir): ");
    opcion = Convert.ToInt32(Console.ReadLine());

    switch (opcion)
    {

    }


} while (opcion != 5);

void evaluar ()
{
    Console.WriteLine("Tipo (pelicula/serie/documental/evento): ");
    tipo = Console.ReadLine().ToLower();
    Console.WriteLine("Duracion en minutos: ");
    duracion=Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Clasificacion (Todo publico/+13/+18): ");
    clasificacion=Console.ReadLine().ToLower();
    Console.WriteLine("Hora programada (0-23): ");
    hora = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Produccion (Alta/media/baja): ");
    produccion=Console.ReadLine().ToLower();

}