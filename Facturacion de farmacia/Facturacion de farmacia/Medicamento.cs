using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion_de_farmacia
{
    public class Medicamento
    {
        public string nombremedicamento;
        public string tipo;
        public double precio;
        public int stock;
        public DateTime fechavencimiento;

        public Medicamento(string Nombremedicamento, string Tipo, double Precio, int Stock, DateTime Fechavencimiento)
        {
            nombremedicamento = Nombremedicamento;
            tipo = Tipo;
            precio = Precio;
            stock = Stock;
            fechavencimiento = Fechavencimiento;
        }
        public void MostrarMedicamento()
        {
            Console.WriteLine("INFORMACION DE MEDICAMENTOS");
            Console.WriteLine("Nombre: " + nombremedicamento);
            Console.WriteLine("Tipo: " + tipo);
            Console.WriteLine("Precio: Lps " + precio);
            Console.WriteLine("Stock disponible: " + stock);
            Console.WriteLine("Fecha de vencimiento: " + fechavencimiento);
        }
        public bool MostrarStock(int cantidad)
        {
            if (stock >= cantidad)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Vender(int cantidad)
        {
            if (MostrarStock(cantidad))
            {
                stock -= cantidad;
                Console.WriteLine("Venta realizada. Stock restante: " + stock);
            }
            else
            {
                Console.WriteLine("No hay suficiente stock para realizar la venta.");
            }
        }

        public bool EstaVencido()
        {
            return DateTime.Now > fechavencimiento;
        }
    }
}
