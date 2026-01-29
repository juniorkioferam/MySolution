namespace MyConsoleApp
{
    internal class Program
    {
        /* 
         Esta é uma aplicação de teste,
        sendo usada apenas para fins de teste,
        Onde estamos testando linhas e 
        Blocos de comentários
        */

        static void Main(string[] args)
        {
            // Esse Codigo Vai mostra a mensagem Olá mundo

        
            #region Escreve as primeiras cinco mensagens
            Console.WriteLine("Olá, Mundo!");
            Console.WriteLine("Primeiro Comando!");
            Console.WriteLine("Segundo Comando!");
            Console.WriteLine("Terceiro Comando!");
            Console.WriteLine("Quarto Comando!");
            #endregion

       
            #region Escrever outras cinco Linhas de Comando
            Console.WriteLine("Demais Comando!");
            Console.WriteLine("Demais Comando!");
            Console.WriteLine("Demais Comando!");
            Console.WriteLine("Demais Comando!");
            Console.WriteLine("Demais Comando!");
            #endregion
        }
    }
}
