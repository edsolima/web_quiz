using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Web_Quiz.Models;

namespace Web_Quiz.Controllers
{
    public class QuizController : Controller
    {
        private List<Pergunta> ObterPerguntas()
        {
            return new List<Pergunta>
            {
                new Pergunta { Enunciado = "Qual time venceu a Copa do Mundo de 2018?", Opcoes = new List<string> { "Brasil", "França", "Alemanha", "Argentina" }, RespostaCorreta = 1 },
                new Pergunta { Enunciado = "Quem é o maior artilheiro da história do futebol?", Opcoes = new List<string> { "Pelé", "Cristiano Ronaldo", "Lionel Messi", "Romário" }, RespostaCorreta = 1 },
                new Pergunta { Enunciado = "Em que ano o Brasil ganhou sua primeira Copa do Mundo?", Opcoes = new List<string> { "1950", "1958", "1962", "1970" }, RespostaCorreta = 1 },
                new Pergunta { Enunciado = "Qual é o estádio do Real Madrid?", Opcoes = new List<string> { "Camp Nou", "Santiago Bernabéu", "Old Trafford", "Allianz Arena" }, RespostaCorreta = 1 },
                new Pergunta { Enunciado = "Quem ganhou a Bola de Ouro em 2022?", Opcoes = new List<string> { "Karim Benzema", "Lionel Messi", "Cristiano Ronaldo", "Neymar" }, RespostaCorreta = 0 }
            };
        }

        public IActionResult Index()
        {
            var perguntas = ObterPerguntas();
            return View(perguntas);
        }

        [HttpPost]
        public IActionResult Index(List<int> respostas)
        {
            var perguntas = ObterPerguntas();
            for (int i = 0; i < perguntas.Count; i++)
            {
                perguntas[i].RespostaUsuario = respostas[i];
            }
            return View("Resultado", perguntas);
        }
    }
}