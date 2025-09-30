using System.Collections.Generic;
using RevisaoProvaAPI.Models;

namespace RevisaoProvaAPI.Repositories
{
    public interface ICartinhaRepository
    {
        void AdicionarCartinha(Crianca crianca);
        void RemoverCartinha(Crianca crianca);
        List<Crianca> ListarCartinhas();
    }
}
