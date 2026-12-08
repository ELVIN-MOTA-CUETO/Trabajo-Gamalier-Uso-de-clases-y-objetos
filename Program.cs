namespace Uso_de_clases__objetos_y_encapsulamiento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("nombre-producto1");
            string nombre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("este campo no puede quedar vacio");
            }

            Console.WriteLine("codigo-producto1");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("precio-producto1");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("existencia-producto1");
            int existencia = Convert.ToInt32(Console.ReadLine());

            Producto producto1 = new Producto(codigo, nombre, precio, existencia);

            Console.WriteLine("nombre-producto2");
            string nombre2 = Console.ReadLine();

            Console.WriteLine("codigo-producto1");
            int codigo2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("precio-producto2");
            double precio2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("existencia-producto2");
            int existencia2 = Convert.ToInt32(Console.ReadLine());

            Producto producto2 = new Producto(codigo2, nombre2, precio2, existencia2);

            Console.WriteLine("nombre-producto3");
            string nombre3 = Console.ReadLine();

            Console.WriteLine("codigo-producto3");
            int codigo3 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("precio-producto3");
            double precio3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("existencia-producto3");
            int existencia3 = Convert.ToInt32(Console.ReadLine());


            

            

            Producto producto3 = new Producto(codigo3, nombre3, precio3, existencia3);

            producto1.mostrarinformacion();
            producto2.mostrarinformacion();
            producto3.mostrarinformacion();


            Console.WriteLine("¿cuantas unidades quieres reabastecer?");
            int unidad = Convert.ToInt32(Console.ReadLine());
            producto1.reabastecer(unidad);
            producto1.mostrarinformacion();

            Console.WriteLine("¿cuantas unidades quieres vender");
            int cantidad = Convert.ToInt32(Console.ReadLine());
            producto1.vender(cantidad);
            producto1.mostrarinformacion();











        }
    }
}
