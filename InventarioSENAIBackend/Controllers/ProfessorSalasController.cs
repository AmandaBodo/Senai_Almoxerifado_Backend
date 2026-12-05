using Microsoft.AspNetCore.Mvc;
using InventarioSENAIBackend.Models;
using InventarioSENAIBackend.Dtos;
using InventarioSENAIBackend.Repository;

namespace InventarioSENAIBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessorSalasController : ControllerBase
    {
        private readonly ProfessorSalaStorageRepository _professorSalaRepository;
        private readonly UsuarioStorageRepository _usuarioRepository;
        private readonly SalaStorageRepository _salaRepository;

        public ProfessorSalasController(
            ProfessorSalaStorageRepository professorSalaRepository,
            UsuarioStorageRepository usuarioRepository,
            SalaStorageRepository salaRepository)
        {
            _professorSalaRepository = professorSalaRepository;
            _usuarioRepository = usuarioRepository;
            _salaRepository = salaRepository;
        }

        [HttpGet("sala/{idSala}")]
        public async Task<IActionResult> GetProfessoresDaSala(int idSala)
        {
            var sala = await _salaRepository.ObterPorIdAsync(idSala);

            if (sala == null)
                return NotFound(new
                {
                    mensagem = "Sala não encontrada."
                });

            var vinculos = await _professorSalaRepository.ObterPorSalaAsync(idSala);

            var resultado = new List<object>();

            foreach (var vinculo in vinculos)
            {
                var usuario = await _usuarioRepository.ObterPorIdAsync(
                    vinculo.IdUsuario
                );

                if (usuario == null)
                    continue;

                resultado.Add(new
                {
                    vinculo.IdProfessorSala,
                    usuario.IdUsuario,
                    usuario.Nome,
                    usuario.Email,
                    vinculo.IdSala,
                    vinculo.EhResponsavelPrincipal,
                    vinculo.DataVinculo
                });
            }

            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarProfessor(
            ProfessorSalaRequest request)
        {
            var solicitante = await _usuarioRepository.ObterPorIdAsync(
                request.IdUsuarioSolicitante
            );

            if (solicitante == null || solicitante.Status != "Ativo")
                return BadRequest(new
                {
                    mensagem = "Usuário solicitante não encontrado ou inativo."
                });

            if (solicitante.Perfil != "Administrador" &&
                solicitante.Perfil != "Professor")
                return StatusCode(403, new
                {
                    mensagem = "Perfil sem permissão."
                });

            var professor = await _usuarioRepository.ObterPorIdAsync(
                request.IdUsuario
            );

            if (professor == null ||
                professor.Status != "Ativo" ||
                professor.Perfil != "Professor")
                return BadRequest(new
                {
                    mensagem = "O usuário informado não é um professor ativo."
                });

            var sala = await _salaRepository.ObterPorIdAsync(request.IdSala);

            if (sala == null || sala.Status != "Ativa")
                return BadRequest(new
                {
                    mensagem = "Sala não encontrada ou inativa."
                });

            var vinculos = await _professorSalaRepository.ObterPorSalaAsync(
                request.IdSala
            );

            if (vinculos.Any(v => v.IdUsuario == request.IdUsuario))
                return BadRequest(new
                {
                    mensagem = "Este professor já pertence à sala."
                });

            var responsavelAtual = vinculos.FirstOrDefault(
                v => v.EhResponsavelPrincipal
            );

            bool solicitanteEhAdministrador =
                solicitante.Perfil == "Administrador";

            bool solicitanteEhResponsavel = vinculos.Any(
                v => v.IdUsuario == solicitante.IdUsuario &&
                     v.EhResponsavelPrincipal
            );

            if (!solicitanteEhAdministrador && !solicitanteEhResponsavel)
                return StatusCode(403, new
                {
                    mensagem = "Somente o responsável principal ou o administrador pode gerenciar a equipe."
                });

            if (responsavelAtual == null && !request.EhResponsavelPrincipal)
                return BadRequest(new
                {
                    mensagem = "O primeiro professor da sala deve ser o responsável principal."
                });

            if (request.EhResponsavelPrincipal && responsavelAtual != null)
                return BadRequest(new
                {
                    mensagem = "A sala já possui um responsável principal. Utilize a transferência de responsabilidade."
                });

            var vinculo = new ProfessorSala
            {
                IdUsuario = request.IdUsuario,
                IdSala = request.IdSala,
                EhResponsavelPrincipal = request.EhResponsavelPrincipal,
                DataVinculo = DateTime.Now
            };

            var novoVinculo = await _professorSalaRepository.AdicionarAsync(
                vinculo
            );

            return Created(
                $"api/ProfessorSalas/sala/{request.IdSala}",
                novoVinculo
            );
        }

        [HttpDelete("{idVinculo}")]
        public async Task<IActionResult> RemoverProfessor(
            int idVinculo,
            [FromQuery] int idUsuarioSolicitante)
        {
            var vinculo = await _professorSalaRepository.ObterPorIdAsync(
                idVinculo
            );

            if (vinculo == null)
                return NotFound(new
                {
                    mensagem = "Vínculo não encontrado."
                });

            var solicitante = await _usuarioRepository.ObterPorIdAsync(
                idUsuarioSolicitante
            );

            if (solicitante == null || solicitante.Status != "Ativo")
                return BadRequest(new
                {
                    mensagem = "Usuário solicitante não encontrado ou inativo."
                });

            var vinculos = await _professorSalaRepository.ObterPorSalaAsync(
                vinculo.IdSala
            );

            bool solicitanteEhAdministrador =
                solicitante.Perfil == "Administrador";

            bool solicitanteEhResponsavel = vinculos.Any(
                v => v.IdUsuario == solicitante.IdUsuario &&
                     v.EhResponsavelPrincipal
            );

            if (!solicitanteEhAdministrador && !solicitanteEhResponsavel)
                return StatusCode(403, new
                {
                    mensagem = "Somente o responsável principal ou o administrador pode remover professores."
                });

            if (vinculo.EhResponsavelPrincipal)
                return BadRequest(new
                {
                    mensagem = "Transfira a responsabilidade principal antes de remover este professor."
                });

            bool removido = await _professorSalaRepository.RemoverAsync(
                idVinculo
            );

            if (!removido)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{idSala}/responsavel")]
        public async Task<IActionResult> TransferirResponsabilidade(
            int idSala,
            ProfessorSalaRequest request)
        {
            var sala = await _salaRepository.ObterPorIdAsync(idSala);

            if (sala == null)
                return NotFound(new
                {
                    mensagem = "Sala não encontrada."
                });

            var solicitante = await _usuarioRepository.ObterPorIdAsync(
                request.IdUsuarioSolicitante
            );

            if (solicitante == null || solicitante.Status != "Ativo")
                return BadRequest(new
                {
                    mensagem = "Usuário solicitante não encontrado ou inativo."
                });

            var vinculos = await _professorSalaRepository.ObterPorSalaAsync(
                idSala
            );

            bool solicitanteEhAdministrador =
                solicitante.Perfil == "Administrador";

            bool solicitanteEhResponsavel = vinculos.Any(
                v => v.IdUsuario == solicitante.IdUsuario &&
                     v.EhResponsavelPrincipal
            );

            if (!solicitanteEhAdministrador && !solicitanteEhResponsavel)
                return StatusCode(403, new
                {
                    mensagem = "Somente o responsável principal ou o administrador pode transferir a responsabilidade."
                });

            var novoResponsavel = vinculos.FirstOrDefault(
                v => v.IdUsuario == request.IdUsuario
            );

            if (novoResponsavel == null)
                return BadRequest(new
                {
                    mensagem = "O novo responsável precisa pertencer à equipe da sala."
                });

            var usuarioNovoResponsavel = await _usuarioRepository.ObterPorIdAsync(
                request.IdUsuario
            );

            if (usuarioNovoResponsavel == null ||
                usuarioNovoResponsavel.Status != "Ativo" ||
                usuarioNovoResponsavel.Perfil != "Professor")
                return BadRequest(new
                {
                    mensagem = "O novo responsável precisa ser um professor ativo."
                });

            foreach (var vinculo in vinculos)
            {
                vinculo.EhResponsavelPrincipal =
                    vinculo.IdUsuario == request.IdUsuario;

                bool atualizado = await _professorSalaRepository.AtualizarAsync(
                    vinculo
                );

                if (!atualizado)
                    return StatusCode(500, new
                    {
                        mensagem = "Não foi possível atualizar a responsabilidade."
                    });
            }

            return Ok(new
            {
                mensagem = "Responsabilidade transferida com sucesso."
            });
        }
    }
}
