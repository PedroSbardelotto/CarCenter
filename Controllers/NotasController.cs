using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarCenter.Data;
using CarCenter.Models;

namespace CarCenter.Controllers
{
    public class NotasController : Controller
    {
        private readonly CarCenterContext _context;
        private readonly ILogger<NotasController> _logger; 

        
        public NotasController(CarCenterContext context, ILogger<NotasController> logger)
        {
            _context = context;
            _logger = logger; 
        }

        // GET: Notas
        public async Task<IActionResult> Index(string searchCliente, string searchVendedor, string searchModelo)
        {
            ViewData["CurrentCliente"] = searchCliente;
            ViewData["CurrentVendedor"] = searchVendedor;
            ViewData["CurrentModelo"] = searchModelo;

            var query = _context.Notas
                                .Include(n => n.Carro)
                                .Include(n => n.Comprador)
                                .Include(n => n.Vendedor)
                                .AsQueryable();

            if (!String.IsNullOrEmpty(searchCliente))
            {
                query = query.Where(n => n.Comprador.Nome.Contains(searchCliente));
            }

            if (!String.IsNullOrEmpty(searchVendedor))
            {
                query = query.Where(n => n.Vendedor.Nome.Contains(searchVendedor));
            }

            if (!String.IsNullOrEmpty(searchModelo))
            {
                query = query.Where(n => n.Carro.Marca.Contains(searchModelo) ||
                                         n.Carro.Modelo.Contains(searchModelo));
            }

            return View(await query.ToListAsync());
        }

        // GET: Notas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nota = await _context.Notas
                .Include(n => n.Carro)
                .Include(n => n.Comprador)
                .Include(n => n.Vendedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nota == null)
            {
                return NotFound();
            }

            return View(nota);
        }

        // GET: Notas/Create
        public IActionResult Create()
        {
            // CORREÇÃO APLICADA AQUI
            ViewData["CarroId"] = new SelectList(_context.Carros, "Id", "MarcaModelo");
            ViewData["CompradorId"] = new SelectList(_context.Clientes, "Id", "Nome");
            ViewData["VendedorId"] = new SelectList(_context.Vendedores, "Id", "Nome");
            return View();
        }

        // POST: Notas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Numero,DataEmissao,Garantia,ValorVenda,CompradorId,VendedorId,CarroId")] Nota nota)
        {
            // Verifica se os dados do formulário passaram nas validações do Model
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(nota);
                    await _context.SaveChangesAsync();

                    // Log de Sucesso
                    _logger.LogInformation("Venda registrada com sucesso! Nota ID: {NotaId}", nota.Id);

                    // Mensagem para o usuário
                    TempData["SuccessMessage"] = $"Venda (Nota Nº {nota.Numero}) registrada com sucesso!";

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Log de Erro Crítico (problema no banco de dados)
                    _logger.LogError(ex, "Ocorreu um erro ao tentar salvar a nova venda no banco de dados.");
                    ModelState.AddModelError("", "Ocorreu um erro inesperado ao salvar. Tente novamente.");
                }
            }
            else
            {
                // Log de Aviso (dados inválidos enviados pelo usuário)
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning("Falha na validação ao criar nota. Erros: {ValidationErrors}", string.Join(", ", errors));
            }

            // Se chegamos aqui, algo deu errado. Recarregamos os dropdowns e exibimos a view novamente.
            ViewData["CarroId"] = new SelectList(_context.Carros, "Id", "MarcaModelo", nota.CarroId);
            ViewData["CompradorId"] = new SelectList(_context.Clientes, "Id", "Nome", nota.CompradorId);
            ViewData["VendedorId"] = new SelectList(_context.Vendedores, "Id", "Nome", nota.VendedorId);
            return View(nota);
        }

        // POST: Notas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Numero,DataEmissao,Garantia,ValorVenda,CompradorId,VendedorId,CarroId")] Nota nota)
        {
            if (id != nota.Id)
            {
                _logger.LogWarning("Tentativa de edição com ID inconsistente. ID da URL: {UrlId}, ID do formulário: {FormId}", id, nota.Id);
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nota);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Nota ID: {NotaId} atualizada com sucesso.", nota.Id);
                    TempData["SuccessMessage"] = $"A Venda (Nota Nº {nota.Numero}) foi atualizada com sucesso!";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!NotaExists(nota.Id))
                    {
                        _logger.LogError(ex, "Erro de concorrência ao editar: a Nota ID {NotaId} não foi encontrada (provavelmente excluída).", nota.Id);
                        return NotFound();
                    }
                    else
                    {
                        _logger.LogError(ex, "Erro de concorrência não esperado ao editar a Nota ID {NotaId}.", nota.Id);
                        ModelState.AddModelError("", "Ocorreu um conflito ao salvar. Os dados podem ter sido modificados por outra pessoa. Tente novamente.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ocorreu um erro inesperado ao tentar atualizar a Nota ID {NotaId}.", nota.Id);
                    ModelState.AddModelError("", "Ocorreu um erro inesperado ao salvar. Tente novamente.");
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning("Falha na validação ao editar a Nota ID {NotaId}. Erros: {ValidationErrors}", nota.Id, string.Join(", ", errors));
            }

            // Se chegamos aqui, algo deu errado. Recarregamos os dropdowns e exibimos a view novamente.
            ViewData["CarroId"] = new SelectList(_context.Carros, "Id", "MarcaModelo", nota.CarroId);
            ViewData["CompradorId"] = new SelectList(_context.Clientes, "Id", "Nome", nota.CompradorId);
            ViewData["VendedorId"] = new SelectList(_context.Vendedores, "Id", "Nome", nota.VendedorId);
            return View(nota);
        }

       

        // GET: Notas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nota = await _context.Notas
                .Include(n => n.Carro)
                .Include(n => n.Comprador)
                .Include(n => n.Vendedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nota == null)
            {
                return NotFound();
            }

            return View(nota);
        }

        // POST: Notas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nota = await _context.Notas.FindAsync(id);
            if (nota != null)
            {
                _context.Notas.Remove(nota);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NotaExists(int id)
        {
            return _context.Notas.Any(e => e.Id == id);
        }
    }
}