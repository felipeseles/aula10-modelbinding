using Microsoft.AspNetCore.Mvc;
using CadastroAluno.Models;

namespace CadastroAluno.Controllers
{
    public class AlunoController : Controller
    {
        // GET: /Aluno/Cadastrar — Exibe o formulário vazio
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        // POST: /Aluno/Cadastrar — Recebe os dados do formulário
        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            // Verifica se todas as validações das Data Annotations passaram
            if (!ModelState.IsValid)
            {
                // Retorna o formulário com os erros de validação
                return View(aluno);
            }

            // Dados válidos — redireciona para a página de confirmação
            return View("Confirmacao", aluno);
        }
    }
}
