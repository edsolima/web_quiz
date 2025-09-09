namespace Web_Quiz.Models
{
    public class Pergunta
    {
        public string Enunciado { get; set; }
        public List<string> Opcoes { get; set; }
        public int RespostaCorreta { get; set; }
        public int? RespostaUsuario { get; set; } 
    }
}