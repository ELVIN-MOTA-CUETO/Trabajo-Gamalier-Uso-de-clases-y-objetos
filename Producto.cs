using System;
using System.Collections.Generic;
using System.Text;

namespace Uso_de_clases__objetos_y_encapsulamiento
{
    internal class Producto
    {
        private int Codigo;

        private string Nombre;

        private double Precio;

        private int Existencia;


        public Producto(int codigo, string nombre, double precio, int existencia)
        {


            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;

        }

        public int codigo
        {

            get { return Codigo; }
            set {  Codigo = value;  }
        }
        public string nombre {

            get { return Nombre; }
            set
            {if (string.IsNullOrWhiteSpace(value))
                { throw new ArgumentException("el campo no puede quedar vacio"); }
                else { Nombre = value; }}
        }

        public double precio
        {

            get { return Precio; }
            set { if (value <= 0) { throw new ArgumentException("El precio debe ser mayor que cero"); } else { Precio = value; } }
        }

       

        public  int existencia
        {

            get { return Existencia; }
            set { if (value < 0) { throw new ArgumentException("no se pueden poner numeros negativos"); } else { Existencia = value; } }
        }


        public void mostrarinformacion()
        {
            Console.WriteLine($"codigo: {Codigo} | producto: {Nombre} | precio: ${Precio} | existencia: {Existencia}");
        }

        public void reabastecer(int cantidad) {
            if (cantidad <= 0) {
                Console.WriteLine("no se puede reabastecer con numero negativo o igual a 0");

            } else {

                Console.WriteLine("se reabastecio correctamente");
                    
                    Existencia = Existencia + cantidad; }
                    
            
        }

        public void vender(int cantidad)
        {
            if (cantidad > Existencia || cantidad <= 0)
            {
                Console.WriteLine("la cantidad que se desea vender no puede ser 0 o menor y no puede " +
                    "sobrepasar la existencia de dicho producto");
            }
            else
            {
                Existencia = Existencia - cantidad;
            }
        }


    }
}
