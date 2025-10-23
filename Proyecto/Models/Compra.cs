using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing.Text;
using System.Text.Json.Serialization;
using Proyecto.Controllers;
using Proyecto.Data;

namespace Proyecto.Models
{
    public class Compra
    {
        [Key]
        public int id { get; set; }

        // Relación con Cuenta: 1 Cuenta -> N Compras
        public int idCuenta { get; set; }

        [ForeignKey(nameof(idCuenta))]
        [JsonIgnore]
        public virtual Cuenta Cuenta { get; set; }

        // Fecha privada con validación
        private DateOnly _Fecha;
        [Required]
        public DateOnly Fecha
        {
            get => _Fecha;
            set
            {
                if (value > DateOnly.FromDateTime(DateTime.Now))
                    throw new ArgumentException("La fecha no puede ser futura.");
                _Fecha = value;
            }
        }

        // Total privado con validación
        private int _Total;
        [Required]
        public int Total
        {
            get => _Total;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El total no puede ser negativo.");
                _Total = value;
            }
        }

        // -------------------- MÉTODOS --------------------

        // Generar venta
        public static Compra GenerarVenta(int idCuenta, int total)
        {
            if (total < 0)
                throw new ArgumentException("El total no puede ser negativo.");

            return new Compra
            {
                idCuenta = idCuenta,
                Total = total,
                Fecha = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        // Calcular el total a partir de una lista de montos
        public void CalcularTotal(List<int> montos)
        {
            if (montos == null || montos.Count == 0)
                throw new ArgumentException("No hay montos para calcular total.");

            int suma = montos.Sum();
            if (suma < 0)
                throw new ArgumentException("El total calculado no puede ser negativo.");

            this.Total = suma;
        }

        // Consultar ventas de un cliente específico
        public static List<Compra> ConsultarVentasPorCliente(Database context, int idCuenta)
        {
            if (!ValidarCliente(context, idCuenta))
                throw new ArgumentException("El cliente no existe.");

            return context.Compras
                          .Where(c => c.idCuenta == idCuenta)
                          .OrderByDescending(c => c.Fecha)
                          .ToList();
        }

        // Validar que el cliente exista en la base de datos
        public static bool ValidarCliente(Database context, int idCuenta)
        {
            return context.Cuentas.Any(c => c.idcuenta == idCuenta);
        }

        // Método de pago (simulado)
        public void MetodoPago(string tipoPago)
        {
            if (string.IsNullOrWhiteSpace(tipoPago))
                throw new ArgumentException("El tipo de pago no puede estar vacío.");

            Console.WriteLine($"Pago de {Total} realizado mediante {tipoPago}");
        }

    }
}
