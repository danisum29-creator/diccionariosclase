Dictionary<int, string> estudiantes = new Dictionary<int, string>();
 
estudiantes.Add(1, "ana");
estudiantes.Add(2, "carlos");

Console.WriteLine(estudiantes[1]);

foreach (var item in estudiantes)
{
    Console.WriteLine(item);
}
