using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Data;
using Proyecto.Models;

namespace Proyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasController : ControllerBase
    {
        private readonly Database _context;

        public ComprasController(Database context)
        {
            _context = context;
        }

        // -------------------- Generar Venta --------------------
        [HttpPost("GenerarVenta")]
        public async Task<IActionResult> GenerarVenta(int idCuenta, int total)
        {
            try
            {
                if (!Compra.ValidarCliente(_context, idCuenta))
                    return BadRequest("El cliente no existe.");

                var compra = Compra.GenerarVenta(idCuenta, total);
                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                return Ok(compra);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // -------------------- Calcular Total --------------------
        [HttpPut("CalcularTotal/{id}")]
        public async Task<IActionResult> CalcularTotal(int id, [FromBody] List<int> montos)
        {
            try
            {
                var compra = await _context.Compras.FindAsync(id);
                if (compra == null)
                    return NotFound("Compra no encontrada.");

                compra.CalcularTotal(montos);
                _context.Compras.Update(compra);
                await _context.SaveChangesAsync();

                return Ok(compra);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // -------------------- Consultar Ventas por Cliente --------------------
        [HttpGet("VentasCliente/{idCuenta}")]
        public IActionResult ConsultarVentasPorCliente(int idCuenta)
        {
            try
            {
                var ventas = Compra.ConsultarVentasPorCliente(_context, idCuenta);
                return Ok(ventas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // -------------------- Método de Pago --------------------
        [HttpPost("MetodoPago/{id}")]
        public async Task<IActionResult> MetodoPago(int id, string tipoPago)
        {
            try
            {
                var compra = await _context.Compras.FindAsync(id);
                if (compra == null)
                    return NotFound("Compra no encontrada.");

                compra.MetodoPago(tipoPago);

                // Si quieres, podrías guardar el tipo de pago en BD
                _context.Compras.Update(compra);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = $"Pago de {compra.Total} realizado mediante {tipoPago}" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
