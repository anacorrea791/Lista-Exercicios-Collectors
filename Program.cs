internal class Program
{

    private static void Main(string[] args)
    {
        Console.WriteLine("*************Atividade 1 *******************");

        //Criando uma lista de string
        List<string> tarefas = new List<string>();
        tarefas.Add("Lavar a louça");
        tarefas.Add("Lavar o banheiro");
        tarefas.Add("Lavar o carro");
        tarefas.Add("Lavar a roupa");
        tarefas.Add("Lavar o cachorro");

        tarefas.Insert(2, "Lavar a casa");

        tarefas[4] = "Lavar a calçada";

        bool achou = tarefas.Contains("Lavar o carro");

        if (achou)

            Console.WriteLine("\nTarefa encontrada");


        else
            Console.WriteLine("\nTarefa não encontrada");

        tarefas.Remove("Lavar o cachorro");

        foreach (string item in tarefas)
        {
            Console.WriteLine(item);

        }

        Console.WriteLine("*************Atividade 2 *******************");
        Dictionary<string, int> Chave = new Dictionary<string, int>();

        Chave.Add("João", 12345678);
        Chave.Add("Maria", 87654321);
        Chave.Add("José", 11223344);
        Chave.Add("Ana", 55667788);
        Chave.Add("Pedro", 99887766);

        Console.WriteLine("\nAlterando o número de telefone de Maria");
        Chave["Maria"] = 99999999;
        foreach (var contato in Chave)
        {
            Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");
        }

        if (Chave.ContainsKey("Maria"))
        {
            Console.WriteLine($"\nO contato 'Maria' existe na agenda. Telefone: {Chave["Maria"]}");
        }
        else
        {
            Console.WriteLine("\nO contato 'Maria' não foi encontrado na agenda.");
        }


        Chave.Remove("Ana");


        Console.WriteLine("\nContatos restantes na agenda:");
        foreach (var contato in Chave)
        {
            Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");
        }


        Console.WriteLine("\nContatos restantes na agenda (usando var):");
        foreach (var item in Chave)
        {
            Console.WriteLine($"Nome: {item.Key}, Telefone: {item.Value}");
        }

        Console.WriteLine("************* Atividade 03 *************");

        Queue<string> fila = new Queue<string>();


        fila.Enqueue("Maria");
        fila.Enqueue("João");
        fila.Enqueue("Ana");
        fila.Enqueue("Carlos");
        fila.Enqueue("Paula");


        Console.WriteLine("\nClientes na fila:");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }


        string primeiroFila = fila.Dequeue();
        Console.WriteLine($"\n{primeiroFila} foi o primeiro e saiu da fila.");


        int posicao = 1;
        bool encontrou = false;
        foreach (var pessoa in fila)
        {
            if (pessoa == "João")
            {
                Console.WriteLine($"\nJoão ainda está na fila. Posição: {posicao}");
                encontrou = true;
                break;
            }
            posicao++;
        }
        if (!encontrou)
        {
            Console.WriteLine("\nJoão não está mais na fila.");
        }


        string segundoFila = fila.Dequeue();
        Console.WriteLine($"\n{segundoFila} também saiu da fila.");


        Console.WriteLine("\nClientes restantes na fila:");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }

        Console.WriteLine("************* Atividade 04 *************");


        Stack<string> historico = new Stack<string>();

        historico.Push("https://google.com");
        historico.Push("https://senai.br");
        historico.Push("https://microsoft.com");
        historico.Push("https://github.com");
        historico.Push("https://openai.com");


        Console.WriteLine("\nPáginas no histórico:");
        foreach (var pagina in historico)
        {
            Console.WriteLine(pagina);
        }


        string ultimaPagina = historico.Pop();
        Console.WriteLine($"\nA última página visitada que saiu do histórico foi: {ultimaPagina}");


        if (historico.Contains("https://senai.br"))
        {
            Console.WriteLine("\nA página https://senai.br está no histórico.");
        }
        else
        {
            Console.WriteLine("\nA página https://senai.br não está no histórico.");
        }


        string segundaPagina = historico.Pop();
        Console.WriteLine($"\nOutra página que saiu do histórico foi: {segundaPagina}");


        Console.WriteLine("\nPáginas restantes no histórico:");
        foreach (var pagina in historico)
        {
            Console.WriteLine(pagina);
        }


    }
}
