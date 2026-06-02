using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro_De_Ventas_Fiadas
{
	internal class Program
	{
		static void Main(string[] args)
		{
			bool esFiado;
			string respuesta;

			Console.WriteLine("¿La venta es fiada? (si/no)");
			respuesta = Console.ReadLine();

			if (respuesta == "si")
			{
				esFiado = true;
			}
			else
			{
				esFiado = false;
			}

			RegistrarFiado(esFiado);

			Console.ReadKey();
		}

		static void RegistrarFiado(bool esFiado)
		{
			if (esFiado == true)
			{
				string nombreCliente;
				double deuda;

				Console.WriteLine("Ingrese nombre del cliente:");
				nombreCliente = Console.ReadLine();

				Console.WriteLine("Ingrese monto de la deuda:");
				deuda = Convert.ToDouble(Console.ReadLine());

				Console.WriteLine("Venta registrada como fiado");
				Console.WriteLine("Cliente: " + nombreCliente);
				Console.WriteLine("Deuda: S/ " + deuda);
			}
			else
			{
				Console.WriteLine("La venta no es fiada");
			}
			Console.ReadKey();
		}
	}
}
