using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Perro p1 = new Perro("PEPE", 10, "shitzu");
            Gato g1 = new Gato("GALILEA", 3,true);


            //p1.Describir();
            //Console.WriteLine("-------------");
            //g1.Describir();
            //Console.WriteLine("-------------");
            //Console.ReadLine();  

            Perro p2 = new Perro("LALA", 10, "caniche");
            Gato g2 = new Gato("SUGAR", 2, false);

            Perro p3 = new Perro("ANASHE", 15, "boxer");
            Gato g3 = new Gato("MILA", 1, true);

            Conejo c1 = new Conejo("CONI",30.5m);

            List<Animal> listaAnimales = new List<Animal>(); 
            listaAnimales.Add(p1); 
            listaAnimales.Add(p2); 
            listaAnimales.Add(p3); 
            listaAnimales.Add(g1);
            listaAnimales.Add(g3);
            listaAnimales.Add(c1);

            //BORRA A TODOS LOS ANIMALES DE LA LISTA CUYA EDAD SEA MENOR A 2
            //listaAnimales.RemoveAll(Animal => Animal.Edad < 2);

            foreach (Animal item in listaAnimales)
            {
                string sonido = item.HacerSonido();
                Console.WriteLine(sonido);
                
            }
            //Console.ReadLine(); 

            //var filtrados = listaAnimales.Where(Animal => Animal.Edad > 3); 

            //foreach(Animal item in filtrados)
            //{
            //    item.Describir(); 
            //}
            //Console.ReadLine(); 

            //foreach (Animal item in listaAnimales)
            //{
            //    item.Describir();
            //}

            //List<IAtendible> listaAtendibles = new List<IAtendible>();
            //listaAtendibles.Add(new Perro("PEPE",4,"shitzu"));
            //listaAtendibles.Add(new Gato("GALI", 1, true));
            //listaAtendibles.Add(new Conejo("CONI",30.5m));

            //foreach(IAtendible item in listaAtendibles)
            //{
            //    item.Atender();
            //}

            //Veterinario v1 = new Veterinario("lAIA", "1234456");
            //DateTime d1 = new DateTime(2026, 4, 7);
            //Turno t1 = new Turno(p1, v1, d1);

            //t1.MostrarResumen();
            //Turno t2 = new Turno(g1, v1, d1);
            //t2.MostrarResumen(); 

            



            Console.ReadKey(); 
        }
        
    }
}
