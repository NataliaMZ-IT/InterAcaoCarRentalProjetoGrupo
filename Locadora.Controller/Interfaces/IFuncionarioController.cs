using Locadora.Models;

namespace Locadora.Controller.Interfaces
{
    public interface IFuncionarioController
    {
        public interface IFuncionarioController
        {
            public void AdicionarFuncionario(Funcionario funcionario);
            public List<Funcionario> ListarTodosFuncionarios();
            public Funcionario BuscarFuncionarioPorEmail(string email);
            public void AtualizarFuncionario(string email, string nome, decimal salario);
            public void DeletarFuncionario(string email);
        }
    }
}

