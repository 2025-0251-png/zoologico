using System;
namespace sistemaAnimales
{
    abstract class Animales
    {
        public string nombre;
        public int edad;
        public string especie;
        public string raza;
        public string color;
        public string rapidez;

        public Animales()
        {
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Edad: {edad} años");
            Console.WriteLine($"specie: {especie}");
            Console.WriteLine($"Raza: {raza}");
            Console.WriteLine($"Color: {color}");
        }
        public virtual void HacerSonido()
        {
            Console.WriteLine($"{nombre} hace un sonido.");
        }
        public void Moverse()
        {
            Console.WriteLine($"{nombre} se mueve a una velocidad de {rapidez}.");
        }
        public void comer()
        {
            Console.WriteLine($"{nombre} está comiendo.");
        }
    }
    class Perro : Animales
    {
        public override void HacerSonido()
        {
            Console.WriteLine($"{nombre} ladra: ¡Guau guau!");
        }
    }
    class Gato : Animales
    {
        public override void HacerSonido()
        {
            Console.WriteLine($"{nombre} maulla: ¡Miau miau!");
        }
    }
    class Peces : Animales
    {
        public void Nadar()
        {
            Console.WriteLine($"{nombre} nada en el agua.");
        }
    }
    class Bovino : Animales
    {
        public override void HacerSonido()
        {
            Console.WriteLine($"{nombre} hace: ¡Muuuu!");
        }
    }
    class Cuidador
    {
        private string nombreCuidador; 

        public string NombreCuidador
        {
            get { return nombreCuidador; }
            set { nombreCuidador = value; }
        }

        public void trabajar()
        {
            Console.WriteLine($"La cuidadora {nombreCuidador} está alimentando a los animales.");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Perro miPerro = new Perro();
            miPerro.nombre = "sky";
            miPerro.edad = 10;
            miPerro.especie = "perro domestico";
            miPerro.raza = "chiguagua";
            miPerro.color = "marron";

            Gato miGato = new Gato();
            miGato.nombre = "garfield";
            miGato.edad = 3;
            miGato.especie = "gato domestico";
            miGato.raza = "siames";
            miGato.color = "blanco";

            Console.WriteLine("Información del perro:");
            miPerro.MostrarInformacion();
            miPerro.HacerSonido(); 
            miPerro.comer();

            Console.WriteLine("\nInformación del gato:");
            miGato.MostrarInformacion();
            miGato.HacerSonido();
            miGato.comer();

            Console.WriteLine("\nInformación del cuidador:");
            Cuidador unCuidador = new Cuidador();
            unCuidador.NombreCuidador = "lya"; 
            unCuidador.trabajar();

            Console.ReadLine();
        }
    }
}

