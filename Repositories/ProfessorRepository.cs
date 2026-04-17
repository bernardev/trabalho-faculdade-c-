using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjetoAulaCS.Data;
using ProjetoAulaCS.Models;

namespace ProjetoAulaCS.Repositories
{
    public class ProfessorRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void Adicionar(Professor professor)
        {
            _context.Professores.Add(professor);
            _context.SaveChanges();
        }

        public List<Professor> ListarComCursos()
        {
            return _context.Professores
                .Include(p => p.Cursos)
                .ToList();
        }

        public Professor BuscarPorId(int id)
        {
            return _context.Professores
                .Include(p => p.Cursos)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}
