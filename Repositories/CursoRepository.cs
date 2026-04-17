using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjetoAulaCS.Data;
using ProjetoAulaCS.Models;

namespace ProjetoAulaCS.Repositories
{
    public class CursoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(Curso curso)
        {
            _context.Cursos.Add(curso);
            _context.SaveChanges();
        }

        public List<Curso> Listar()
        {
            return _context.Cursos.ToList();
        }

        public List<Curso> FiltrarPorCargaMinima(int cargaMinima)
        {
            return _context.Cursos
                .Where(c => c.CargaHoraria >= cargaMinima)
                .ToList();
        }

        public List<Curso> OrdenarPorNome()
        {
            return _context.Cursos
                .OrderBy(c => c.Nome)
                .ToList();
        }

        public void Remover(int id)
        {
            var curso = _context.Cursos.Find(id);
            if (curso != null)
            {
                _context.Cursos.Remove(curso);
                _context.SaveChanges();
            }
        }
    }
}
