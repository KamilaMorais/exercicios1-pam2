using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using copaHAS.Models;
using copaHAS.Models.Enuns;

namespace copaHAS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogadoresExercicioController : ControllerBase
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

    //método a
        [HttpGet("GetByNome/{nome}")]
        public IActionResult GetByNome(string nome)
        {
            List<Jogador> lista = ListaJogadores.FindAll(j => j.Nome.ToLower().Contains(nome.ToLower()));
            Jogador jo = ListaJogadores.Find(j => j.Nome.ToLower().Contains(nome.ToLower()));

            if (jo == null){
                return BadRequest("NotFound");
            }

            return Ok(lista);
        }

    //método b
        [HttpGet("GetTitulares")]
        public IActionResult GetTitulares()
        {
            List<Jogador> lista = ListaJogadores.FindAll(j => j.Status == Models.Enuns.StatusJogador.Titular);
            return Ok(lista.OrderByDescending(j => j.NumeroCamisa).ToList());
        }

    //método c
        [HttpGet("GetEstatisticas")]
        public IActionResult GetEstatisticas()
        {
            int qtdJogadores = ListaJogadores.Count();
            int somaCamisa = ListaJogadores.Sum(j => j.NumeroCamisa); 

            return Ok("Quantidade de jogadores: " + qtdJogadores + ", Soma de suas camisas: " + somaCamisa);
        }

    //método d
        [HttpPost("PostValidacao")]
        public IActionResult PostValidacao(Jogador j)
        {
            if (j.NumeroCamisa > 100)
            {
               return BadRequest("Numero da camisa não permitido!"); 
            }

            ListaJogadores.Add(j);
            return Ok(ListaJogadores);
        }

    //método e
        [HttpPost("PostValidacaoNome")]
        public IActionResult PostValidacaoNome(Jogador j)
        {
            if (j.Posicao != "Goleiro" && j.NumeroCamisa == 1)
                return BadRequest("Jogador não pode ter '1' como camisa, ele não é goleiro."); 
            ListaJogadores.Add(j);
            return Ok(ListaJogadores);
        }

    //método f
        [HttpGet("GetByStatus/{status}")]
        public IActionResult GetByStatus(string status)
        {
            StatusJogador s = StatusJogador.Nenhum;
            switch (status.ToLower())
            {
                case "titular":
                    s = StatusJogador.Titular;
                    break;
                case "reserva":
                    s = StatusJogador.Reserva;
                    break;
                case "naorelacionado":
                    s = StatusJogador.NaoRelacionado;
                    break;
                default:
                    return BadRequest("Status Inexistente");
            }

            List<Jogador> lista = ListaJogadores.FindAll(j => j.Status == s);
            return Ok(lista);
        }

    }
}