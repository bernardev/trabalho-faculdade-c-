using System;
using System.Collections.Generic;
using System.Linq;
using ProjetoAulaCS.Data;
using ProjetoAulaCS.Models;

namespace ProjetoAulaCS.Repositories
{
    public class ItemEstoqueRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(ItemEstoque item)
        {
            if (item.Quantidade < 0)
            {
                throw new ArgumentException("Quantidade não pode ser negativa.");
            }
            _context.ItensEstoque.Add(item);
            _context.SaveChanges();
        }

        public List<ItemEstoque> Listar()
        {
            return _context.ItensEstoque.ToList();
        }

        public void BaixarEstoque(int id, int quantidade)
        {
            var item = _context.ItensEstoque.Find(id);
            if (item == null)
            {
                return;
            }
            if (item.Quantidade - quantidade < 0)
            {
                throw new InvalidOperationException(
                    "Estoque insuficiente para " + item.Nome + ".");
            }
            item.Quantidade -= quantidade;
            _context.SaveChanges();
        }

        public List<ItemEstoque> ListarEstoqueBaixo(int limite)
        {
            return _context.ItensEstoque
                .Where(i => i.Quantidade <= limite)
                .ToList();
        }

        public void Remover(int id)
        {
            var item = _context.ItensEstoque.Find(id);
            if (item != null)
            {
                _context.ItensEstoque.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}
