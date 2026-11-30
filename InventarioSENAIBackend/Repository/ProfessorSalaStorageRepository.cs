
using InventarioSENAIBackend.Models;
using InventarioSENAIBackend.Storage;

namespace InventarioSENAIBackend.Repository
{
    public class ProfessorSalaStorageRepository
    {
        private readonly StorageService _storage;
        private const string Arquivo = "professores_salas.json";

        public ProfessorSalaStorageRepository(StorageService storage)
        {
            _storage = storage;
        }

        public async Task<List<ProfessorSala>> ObterTodosAsync()
        {
            return await _storage.LerAsync<ProfessorSala>(Arquivo);
        }

        public async Task<ProfessorSala?> ObterPorIdAsync(int id)
        {
            var vinculos = await ObterTodosAsync();

            return vinculos.FirstOrDefault(
                p => p.IdProfessorSala == id
            );
        }

        public async Task<List<ProfessorSala>> ObterPorSalaAsync(int idSala)
        {
            var vinculos = await ObterTodosAsync();

            return vinculos
                .Where(p => p.IdSala == idSala)
                .ToList();
        }

        public async Task<List<ProfessorSala>> ObterPorUsuarioAsync(int idUsuario)
        {
            var vinculos = await ObterTodosAsync();

            return vinculos
                .Where(p => p.IdUsuario == idUsuario)
                .ToList();
        }

        public async Task<ProfessorSala> AdicionarAsync(ProfessorSala vinculo)
        {
            var vinculos = await ObterTodosAsync();

            vinculo.IdProfessorSala = vinculos.Count == 0
                ? 1
                : vinculos.Max(p => p.IdProfessorSala) + 1;

            vinculos.Add(vinculo);

            await _storage.SalvarAsync(Arquivo, vinculos);

            return vinculo;
        }

        public async Task<bool> AtualizarAsync(ProfessorSala vinculo)
        {
            var vinculos = await ObterTodosAsync();

            int indice = vinculos.FindIndex(
                p => p.IdProfessorSala == vinculo.IdProfessorSala
            );

            if (indice == -1)
                return false;

            vinculos[indice] = vinculo;

            await _storage.SalvarAsync(Arquivo, vinculos);

            return true;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var vinculos = await ObterTodosAsync();

            var vinculo = vinculos.FirstOrDefault(
                p => p.IdProfessorSala == id
            );

            if (vinculo == null)
                return false;

            vinculos.Remove(vinculo);

            await _storage.SalvarAsync(Arquivo, vinculos);

            return true;
        }
    }
}
