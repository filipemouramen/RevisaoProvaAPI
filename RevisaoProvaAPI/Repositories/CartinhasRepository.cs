using System.Collections.Generic;
using RevisaoProvaAPI.Models;

namespace RevisaoProvaAPI.Repositories
{
    public class CartinhasRepository : ICartinhaRepository
    {
        private static readonly List<Crianca> cartinhas = new List<Crianca>();

        public void AdicionarCartinha(Crianca crianca)
        {
            cartinhas.Add(crianca);
        }

        public void RemoverCartinha(Crianca crianca)
        {
            cartinhas.Remove(crianca);
        }

        public List<Crianca> ListarCartinhas()
        {
            return cartinhas;
        }
    }
}
