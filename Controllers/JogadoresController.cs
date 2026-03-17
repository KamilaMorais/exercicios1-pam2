using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using copaHAS.Models;
using Microsoft.AspNetCore.Mvc;

namespace copaHAS.Controllers
{
    [ApiController]
    [Route("[controller]")] //tirar api/
    public class JogadoresController : ControllerBase
    {
    private static List<Jogador> ListaJogadores = new List<Jogador>()
    {
        // GOLEIROS
        new Jogador(){ Id=1, Nome="Hugo Souza", NumeroCamisa=1, Posicao="Goleiro", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=2, Nome="Matheus Donelli", NumeroCamisa=32, Posicao="Goleiro", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=3, Nome="Felipe Longo", NumeroCamisa=40, Posicao="Goleiro", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=4, Nome="Kauê Camargo", NumeroCamisa=51, Posicao="Goleiro", Status=Models.Enuns.StatusJogador.Reserva},

        // DEFENSORES
        new Jogador(){ Id=5, Nome="Matheuzinho", NumeroCamisa=2, Posicao="Lateral Direito", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=6, Nome="Hugo", NumeroCamisa=6, Posicao="Lateral Esquerdo", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=7, Nome="Félix Torres", NumeroCamisa=3, Posicao="Zagueiro", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=8, Nome="Cacá", NumeroCamisa=25, Posicao="Zagueiro", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=9, Nome="Gustavo Henrique", NumeroCamisa=13, Posicao="Zagueiro", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=10, Nome="André Ramalho", NumeroCamisa=5, Posicao="Zagueiro", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=11, Nome="Fabricio Angileri", NumeroCamisa=26, Posicao="Lateral Esquerdo", Status=Models.Enuns.StatusJogador.Reserva},

        // MEIO-CAMPO
        new Jogador(){ Id=12, Nome="Raniele", NumeroCamisa=14, Posicao="Volante", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=13, Nome="Rodrigo Garro", NumeroCamisa=10, Posicao="Meia", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=14, Nome="Breno Bidon", NumeroCamisa=27, Posicao="Meio Campo", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=15, Nome="Charles", NumeroCamisa=35, Posicao="Volante", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=16, Nome="Ryan", NumeroCamisa=37, Posicao="Volante", Status=Models.Enuns.StatusJogador.Reserva},

        // ATACANTES
        new Jogador(){ Id=17, Nome="Memphis Depay", NumeroCamisa=94, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Titular},
        new Jogador(){ Id=18, Nome="Pedro Raul", NumeroCamisa=20, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=19, Nome="Kayke", NumeroCamisa=38, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=20, Nome="Gui Negão", NumeroCamisa=39, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=21, Nome="Vitinho", NumeroCamisa=43, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Reserva},
        new Jogador(){ Id=22, Nome="Yuri Alberto", NumeroCamisa=9, Posicao="Atacante", Status=Models.Enuns.StatusJogador.Titular}
    };

        [HttpGet("GetAll")]        
        public IActionResult ObterJogadores() //resposta do servidor
        {
            List<Jogador> lista = ListaJogadores;
            return Ok(lista); //retorna o código 200
        }

        [HttpGet("Get")]
        public IActionResult GetFirst()
        {
            return Ok(ListaJogadores[0]);
        }

        [HttpPost]
        public IActionResult InserirJogador(Jogador j)
        {
            ListaJogadores.Add(j);
            return Ok(ListaJogadores);
        }

        [HttpGet("GetOrdenado")]
        public IActionResult GetOrdem()
        {
            List<Jogador> listaFinal = ListaJogadores.OrderBy(j => j.Nome).ToList();
            return Ok(listaFinal);
        }

        [HttpPut("AtualizarJogador")]
        public IActionResult Atualizar(Jogador j)
        {
            Jogador jEncontrado = ListaJogadores.Find(jBusca => jBusca.Id == j.Id);

            if(jEncontrado == null)
            {
                return BadRequest("Jogador não encontrado");
            }

            jEncontrado.Nome = j.Nome;
            jEncontrado.NumeroCamisa = j.NumeroCamisa;
            jEncontrado.Posicao = j.Posicao;
            jEncontrado.SelecaoId = j.SelecaoId;
            jEncontrado.Status = j.Status;

            return Ok(ListaJogadores);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            ListaJogadores.RemoveAll(j => j.Id == id);
            return Ok(ListaJogadores);
        }

        [HttpGet("GetByNomeAproximado/{nome}")]
        public IActionResult GetByNomeAproximado(string nome)
        {
            List<Jogador> lista = ListaJogadores.FindAll(j => j.Nome.ToLower().Contains(nome.ToLower()));

            return Ok(lista);
        }

    }
}