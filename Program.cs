using System;
using System.Linq;
using ProjetoAulaCS.Data;
using ProjetoAulaCS.Models;
using ProjetoAulaCS.Repositories;

namespace ProjetoAulaCS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var opcao = args.Length > 0 ? args[0].Trim().ToLower() : "todas";

            switch (opcao)
            {
                case "limpar":
                    LimparBanco();
                    Console.WriteLine("Banco limpo.");
                    break;
                case "tutorial":
                    LimparBanco();
                    ExecutarTutorialEstudante();
                    break;
                case "1":
                case "produto":
                    LimparBanco();
                    ExecutarAtividade1Produto();
                    break;
                case "2":
                case "cliente":
                    LimparBanco();
                    ExecutarAtividade2Cliente();
                    break;
                case "3":
                case "curso":
                    LimparBanco();
                    ExecutarAtividade3Curso();
                    break;
                case "4":
                case "estoque":
                    LimparBanco();
                    ExecutarAtividade4ItemEstoque();
                    break;
                case "5":
                case "professor":
                    LimparBanco();
                    ExecutarAtividade5Professor();
                    break;
                case "6":
                case "pedido":
                    LimparBanco();
                    ExecutarAtividade6Pedido();
                    break;
                case "todas":
                    LimparBanco();
                    ExecutarTutorialEstudante();
                    ExecutarAtividade1Produto();
                    ExecutarAtividade2Cliente();
                    ExecutarAtividade3Curso();
                    ExecutarAtividade4ItemEstoque();
                    ExecutarAtividade5Professor();
                    ExecutarAtividade6Pedido();
                    break;
                default:
                    Console.WriteLine("Opção inválida: " + opcao);
                    Console.WriteLine("Uso: dotnet run -- [todas|tutorial|1|2|3|4|5|6|limpar]");
                    return;
            }

            Console.WriteLine("\n=== FIM DA EXECUÇÃO ===");
        }

        private static void LimparBanco()
        {
            using var context = new AppDbContext();
            context.ItensPedidos.RemoveRange(context.ItensPedidos);
            context.Pedidos.RemoveRange(context.Pedidos);
            context.Cursos.RemoveRange(context.Cursos);
            context.Professores.RemoveRange(context.Professores);
            context.ItensEstoque.RemoveRange(context.ItensEstoque);
            context.Clientes.RemoveRange(context.Clientes);
            context.Produtos.RemoveRange(context.Produtos);
            context.Estudantes.RemoveRange(context.Estudantes);
            context.SaveChanges();
        }

        private static void ExecutarTutorialEstudante()
        {
            Console.WriteLine("========== TUTORIAL: ESTUDANTE ==========");
            var repo = new EstudanteRepository();

            Console.WriteLine("=== INSERINDO ESTUDANTE ===");
            var novoEstudante = new Estudante { Nome = "João Silva", Idade = 22 };
            repo.Adicionar(novoEstudante);
            Console.WriteLine("Estudante inserido com sucesso.\n");

            Console.WriteLine("=== LISTANDO ESTUDANTES ===");
            foreach (var e in repo.Listar())
            {
                Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            }
            Console.WriteLine();

            Console.WriteLine("=== BUSCANDO ESTUDANTE POR ID ===");
            var primeiro = repo.Listar().First();
            var estudante = repo.BuscarPorId(primeiro.Id);
            if (estudante != null)
            {
                Console.WriteLine($"Encontrado: {estudante.Nome} - {estudante.Idade}");
            }
            else
            {
                Console.WriteLine("Estudante não encontrado.");
            }
            Console.WriteLine();

            Console.WriteLine("=== ATUALIZANDO ESTUDANTE ===");
            repo.Atualizar(new Estudante { Id = primeiro.Id, Nome = "Maria Oliveira", Idade = 25 });
            Console.WriteLine("Estudante atualizado.\n");

            Console.WriteLine("=== LISTANDO APÓS ATUALIZAÇÃO ===");
            foreach (var e in repo.Listar())
            {
                Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            }
            Console.WriteLine();

            Console.WriteLine("=== REMOVENDO ESTUDANTE ===");
            repo.Remover(primeiro.Id);
            Console.WriteLine("Estudante removido.\n");

            Console.WriteLine("=== LISTA FINAL ===");
            var restantes = repo.Listar();
            if (restantes.Count == 0)
            {
                Console.WriteLine("(nenhum estudante cadastrado)");
            }
            foreach (var e in restantes)
            {
                Console.WriteLine($"{e.Id} - {e.Nome} - {e.Idade}");
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade1Produto()
        {
            Console.WriteLine("========== ATIVIDADE 1: PRODUTO ==========");
            var repo = new ProdutoRepository();

            Console.WriteLine("=== INSERINDO 3 PRODUTOS ===");
            repo.Adicionar(new Produto { Nome = "Caderno", Preco = 15.90 });
            repo.Adicionar(new Produto { Nome = "Mochila", Preco = 120.00 });
            repo.Adicionar(new Produto { Nome = "Caneta", Preco = 4.50 });
            Console.WriteLine("Produtos inseridos.\n");

            Console.WriteLine("=== LISTANDO PRODUTOS ===");
            foreach (var p in repo.Listar())
            {
                Console.WriteLine($"{p.Id} - {p.Nome} - R$ {p.Preco:F2}");
            }
            Console.WriteLine();

            Console.WriteLine("=== ATUALIZANDO PRODUTO ===");
            var primeiro = repo.Listar().First();
            repo.Atualizar(new Produto { Id = primeiro.Id, Nome = "Caderno Universitário", Preco = 19.90 });
            var atualizado = repo.BuscarPorId(primeiro.Id);
            Console.WriteLine($"Atualizado: {atualizado.Nome} - R$ {atualizado.Preco:F2}\n");

            Console.WriteLine("=== DESAFIO: PRODUTOS ACIMA DE R$ 10,00 ===");
            foreach (var p in repo.ListarAcimaDe(10.00))
            {
                Console.WriteLine($"{p.Nome} - R$ {p.Preco:F2}");
            }
            Console.WriteLine();

            Console.WriteLine("=== REMOVENDO PRODUTO ===");
            var ultimo = repo.Listar().Last();
            repo.Remover(ultimo.Id);
            Console.WriteLine($"Produto \"{ultimo.Nome}\" removido.\n");

            Console.WriteLine("=== LISTA FINAL DE PRODUTOS ===");
            foreach (var p in repo.Listar())
            {
                Console.WriteLine($"{p.Id} - {p.Nome} - R$ {p.Preco:F2}");
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade2Cliente()
        {
            Console.WriteLine("========== ATIVIDADE 2: CLIENTE ==========");
            var repo = new ClienteRepository();

            Console.WriteLine("=== INSERINDO CLIENTES ===");
            repo.Adicionar(new Cliente { Nome = "Ana Costa", Email = "ana@exemplo.com" });
            repo.Adicionar(new Cliente { Nome = "Bruno Lima", Email = "bruno@exemplo.com" });
            Console.WriteLine("Clientes inseridos.\n");

            Console.WriteLine("=== VALIDANDO EMAIL INVÁLIDO ===");
            try
            {
                repo.Adicionar(new Cliente { Nome = "Inválido", Email = "email-ruim" });
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Rejeitado: " + ex.Message);
            }
            Console.WriteLine();

            Console.WriteLine("=== LISTANDO CLIENTES ===");
            foreach (var c in repo.Listar())
            {
                Console.WriteLine($"{c.Id} - {c.Nome} - {c.Email}");
            }
            Console.WriteLine();

            Console.WriteLine("=== DESAFIO: BUSCAR POR EMAIL ===");
            var encontrado = repo.BuscarPorEmail("bruno@exemplo.com");
            if (encontrado != null)
            {
                Console.WriteLine($"Encontrado: {encontrado.Nome} - {encontrado.Email}");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado.");
            }
            Console.WriteLine();

            Console.WriteLine("=== ATUALIZANDO CLIENTE ===");
            var primeiro = repo.Listar().First();
            repo.Atualizar(new Cliente { Id = primeiro.Id, Nome = "Ana Maria Costa", Email = "ana.costa@exemplo.com" });
            var atualizado = repo.BuscarPorId(primeiro.Id);
            Console.WriteLine($"Atualizado: {atualizado.Nome} - {atualizado.Email}\n");

            Console.WriteLine("=== REMOVENDO CLIENTE ===");
            var ultimo = repo.Listar().Last();
            repo.Remover(ultimo.Id);
            Console.WriteLine($"Cliente \"{ultimo.Nome}\" removido.\n");

            Console.WriteLine("=== LISTA FINAL DE CLIENTES ===");
            foreach (var c in repo.Listar())
            {
                Console.WriteLine($"{c.Id} - {c.Nome} - {c.Email}");
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade3Curso()
        {
            Console.WriteLine("========== ATIVIDADE 3: CURSO ==========");
            var repo = new CursoRepository();

            Console.WriteLine("=== INSERINDO 5 CURSOS ===");
            repo.Adicionar(new Curso { Nome = "Lógica de Programação", CargaHoraria = 40 });
            repo.Adicionar(new Curso { Nome = "Banco de Dados", CargaHoraria = 80 });
            repo.Adicionar(new Curso { Nome = "Algoritmos", CargaHoraria = 60 });
            repo.Adicionar(new Curso { Nome = "Desenvolvimento Web", CargaHoraria = 100 });
            repo.Adicionar(new Curso { Nome = "Estrutura de Dados", CargaHoraria = 80 });
            Console.WriteLine("Cursos inseridos.\n");

            Console.WriteLine("=== FILTRANDO POR CARGA MÍNIMA (>= 80h) ===");
            foreach (var c in repo.FiltrarPorCargaMinima(80))
            {
                Console.WriteLine($"{c.Nome} - {c.CargaHoraria}h");
            }
            Console.WriteLine();

            Console.WriteLine("=== ORDENANDO POR NOME ===");
            foreach (var c in repo.OrdenarPorNome())
            {
                Console.WriteLine($"{c.Nome} - {c.CargaHoraria}h");
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade4ItemEstoque()
        {
            Console.WriteLine("========== ATIVIDADE 4: ITEM DE ESTOQUE ==========");
            var repo = new ItemEstoqueRepository();

            Console.WriteLine("=== INSERINDO ITENS ===");
            repo.Adicionar(new ItemEstoque { Nome = "Papel A4", Quantidade = 50 });
            repo.Adicionar(new ItemEstoque { Nome = "Toner", Quantidade = 5 });
            repo.Adicionar(new ItemEstoque { Nome = "Grampeador", Quantidade = 12 });
            Console.WriteLine("Itens inseridos.\n");

            Console.WriteLine("=== LISTANDO ESTOQUE ===");
            foreach (var i in repo.Listar())
            {
                Console.WriteLine($"{i.Id} - {i.Nome} - Qtd: {i.Quantidade}");
            }
            Console.WriteLine();

            Console.WriteLine("=== BAIXA DE ESTOQUE ===");
            var papel = repo.Listar().First(i => i.Nome == "Papel A4");
            repo.BaixarEstoque(papel.Id, 10);
            Console.WriteLine($"Baixa de 10 unidades em {papel.Nome}.\n");

            Console.WriteLine("=== DESAFIO: IMPEDIR ESTOQUE NEGATIVO ===");
            var toner = repo.Listar().First(i => i.Nome == "Toner");
            try
            {
                repo.BaixarEstoque(toner.Id, 99);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Rejeitado: " + ex.Message);
            }
            Console.WriteLine();

            Console.WriteLine("=== LISTAR ESTOQUE BAIXO (<= 10) ===");
            foreach (var i in repo.ListarEstoqueBaixo(10))
            {
                Console.WriteLine($"{i.Nome} - Qtd: {i.Quantidade}");
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade5Professor()
        {
            Console.WriteLine("========== ATIVIDADE 5: PROFESSOR E CURSOS (1:N) ==========");
            var repo = new ProfessorRepository();

            Console.WriteLine("=== INSERINDO PROFESSOR COM CURSOS ===");
            var professor = new Professor
            {
                Nome = "Carlos Silva",
                Cursos = new System.Collections.Generic.List<Curso>
                {
                    new Curso { Nome = "C# Básico", CargaHoraria = 40 },
                    new Curso { Nome = "Entity Framework", CargaHoraria = 30 }
                }
            };
            repo.Adicionar(professor);
            Console.WriteLine("Professor e cursos inseridos.\n");

            Console.WriteLine("=== LISTANDO PROFESSORES COM INCLUDE ===");
            foreach (var p in repo.ListarComCursos())
            {
                Console.WriteLine($"Professor: {p.Nome}");
                foreach (var c in p.Cursos)
                {
                    Console.WriteLine($"  - {c.Nome} ({c.CargaHoraria}h)");
                }
            }
            Console.WriteLine();
        }

        private static void ExecutarAtividade6Pedido()
        {
            Console.WriteLine("========== ATIVIDADE 6: PEDIDO E ITENS (1:N) ==========");
            var repo = new PedidoRepository();

            Console.WriteLine("=== INSERINDO PEDIDO COM ITENS ===");
            var pedido = new Pedido
            {
                Data = DateTime.Now,
                Itens = new System.Collections.Generic.List<ItemPedido>
                {
                    new ItemPedido { Produto = "Notebook", Quantidade = 1 },
                    new ItemPedido { Produto = "Mouse", Quantidade = 2 },
                    new ItemPedido { Produto = "Teclado", Quantidade = 3 }
                }
            };
            repo.Adicionar(pedido);
            Console.WriteLine("Pedido inserido.\n");

            Console.WriteLine("=== LISTANDO PEDIDOS COM ITENS ===");
            foreach (var p in repo.ListarComItens())
            {
                Console.WriteLine($"Pedido #{p.Id} - {p.Data:dd/MM/yyyy HH:mm}");
                foreach (var i in p.Itens)
                {
                    Console.WriteLine($"  - {i.Produto} x {i.Quantidade}");
                }
            }
            Console.WriteLine();

            Console.WriteLine("=== DESAFIO: TOTAL DE ITENS DO PEDIDO ===");
            Console.WriteLine($"Total de itens: {repo.TotalItens(pedido.Id)}");
            Console.WriteLine();
        }
    }
}
