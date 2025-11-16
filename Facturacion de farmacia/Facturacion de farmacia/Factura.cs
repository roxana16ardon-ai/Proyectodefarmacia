using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion_de_farmacia
{
    public class Factura
    {
        public int Cantidad;
        public int numeroFactura;
        public DateTime fecha;
        public double exento;
        public double gravado;
        public double impuesto;
        public double total;

        public Factura( int cantidad, int NumeroFactura, DateTime Fecha, double Exento, double Grabado, double Impuesto)
        {
            numeroFactura = NumeroFactura;
            fecha = Fecha;
            exento = Exento;
            gravado = Grabado;
            impuesto = Impuesto;
            CalcularTotal();
        }
        public void CalcularTotal()
        {
            total = exento + gravado + impuesto;
        }
        public void MostrarFactura()
        {
            Console.WriteLine("DETALLE DE FACTURA");
            Console.WriteLine("Número de factura: " + numeroFactura);
            Console.WriteLine("Fecha: " + fecha.ToShortDateString());
            Console.WriteLine("Monto Exento: Lps " + exento);
            Console.WriteLine("Monto Grabado: Lps " + gravado);
            Console.WriteLine("Impuesto: Lps " + impuesto);
            Console.WriteLine("Total a pagar: Lps " + total);

        }
        public void ActualizarValores(double nuevoExento, double nuevoGrabado, double nuevoImpuesto)
        {
            exento = nuevoExento;
            gravado = nuevoGrabado;
            impuesto = nuevoImpuesto;
            CalcularTotal();
        }
    }
}
