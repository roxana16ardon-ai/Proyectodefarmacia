using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion_de_farmacia
{
    public class Cliente

    {
        public string Nombre;
        public int Identificacion;
        public string Direccion;
        public int Telefono;
        public double Dinero;
        public Cliente(string nombre, int identicacion, string direccion, int telefono, double dinero)
        {
            Nombre = nombre;
            Identificacion = identicacion;
            Direccion = direccion;
            Telefono = telefono;
            Dinero = dinero;

        }
        public void MostrarCliente()
        {

            Console.WriteLine(" Datos del Cliente");
            Console.WriteLine("Nombre: " + Nombre);
            Console.WriteLine("Identificación: " + Identificacion);
            Console.WriteLine("Dirección: " + Direccion);
            Console.WriteLine("Teléfono: " + Telefono);
            Console.WriteLine("Dinero disponible: Lps " + Dinero);

        }

        public bool PuedeComprar(double precio)
        {
            if (Dinero >= precio)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public void RealizarPago(double monto)
        {
            if (monto <= Dinero)
            {
                Dinero = Dinero - monto;
                Console.WriteLine("Pago realizado con éxito. Nuevo saldo: Lps " + Dinero);
            }
            else
            {
                Console.WriteLine("Fondos insuficientes para realizar la compra.");
            }
        }
    }
}

