using Locadora.Models;
using Microsoft.Data.SqlClient;

namespace Locadora.Controller.Interfaces
{
    public interface ILocacaoFuncionario
    {
        public void AdicionarLocacaoFuncionario(int locacaoId, int funcionarioId, SqlConnection connection, SqlTransaction transaction);
        public void AdicionarLocacaoFuncionario(int locacaoId, int funcionarioId);
        public List<Locacao> ListarLocacoesPorFuncionario(string email);
        public List<Funcionario> ListarFuncionariosPorLocacao(int locacaoId);
        public void DeletarLocacaoFuncionario(int funcionarioId);
    }
}
