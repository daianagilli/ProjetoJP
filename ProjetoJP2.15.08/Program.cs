using ProjetoJP2._15._08;
using ProjetoJP2._15._08;
using System.Data.SqlClient;

Conexao db = new Conexao();

db.Conectar();

AlunoRepositorio alunoRepositorio = new AlunoRepositorio(db.conn);

int opcoes = 0;

while (opcoes != 5)
{
    opcoes = Menu();
    Console.Clear();
    switch (opcoes)
    {
        case 1:
            CadastrarAluno();
            Console.Clear();
            break;
        case 2:
            BuscarAluno();
            Console.Clear();
            break;
        case 3:
            AlterarAluno();
            Console.Clear();
            break;
        case 4:
            ExcluirAluno();
            Console.Clear();
            break;
        case 5:
            Console.WriteLine("ENCERRANDO PROGRAMA....");
            break;
    }
}
Console.ReadKey();
static int Menu()
{
    Console.WriteLine("MENU DE OPÇÕES");
    Console.WriteLine("===================");
    Console.WriteLine("[1] Cadastrar Aluno");
    Console.WriteLine("[2] Consultar Aluno");
    Console.WriteLine("[3] Alterar dados do aluno");
    Console.WriteLine("[4] Excluir Aluno");
    Console.WriteLine("[5] Sair");

    int opcoes = int.Parse(Console.ReadLine());
    return opcoes;
}

void CadastrarAluno()
{
    Aluno aluno = new Aluno();

    Console.WriteLine("Preencha os dados solicitados do Aluno");

    Console.WriteLine("Nome Completo");
    aluno.Nome = Console.ReadLine();

    Console.WriteLine("Idade");
    aluno.Idade = int.Parse(Console.ReadLine());

    Console.WriteLine("Cpf");
    aluno.Cpf = Console.ReadLine();

    Console.WriteLine("Data de Nascimento");
    aluno.DataNascimento = DateOnly.Parse(Console.ReadLine());

    Console.WriteLine("CEP");
    aluno.Cep = Console.ReadLine();

    Console.WriteLine("Endereço"); 
    aluno.Endereco = Console.ReadLine();

    Console.WriteLine("Numero");
    aluno.Numero = Console.ReadLine();

    Console.WriteLine("Bairro");
    aluno.Bairro = Console.ReadLine();

    Console.WriteLine("Cidade");
    aluno.Cidade = Console.ReadLine();

    Console.WriteLine("Estado");
    aluno.Estado = Console.ReadLine();

    Console.WriteLine("Nota 1");
    aluno.Nota1 = double.Parse(Console.ReadLine());

    Console.WriteLine("Nota 2");
    aluno.Nota2 = double.Parse(Console.ReadLine());

    var retorno = alunoRepositorio.InserirAluno(aluno);

    Console.WriteLine(retorno);
    Console.ReadLine();

}

void BuscarAluno()
{
    Aluno aluno = new Aluno();

    Console.WriteLine("Informe o nome do aluno que deseja buscar:");
    aluno.Nome = Console.ReadLine();

    var alunos = alunoRepositorio.BuscarAlunos();

    aluno = alunos.Where(x => x.Nome.Contains(aluno.Nome)).FirstOrDefault();

    Console.WriteLine($"Dados de {aluno.Nome}");
    Console.WriteLine($"Idade {aluno.Idade} anos");
    Console.WriteLine($"Cpf {aluno.Cpf}");
    Console.WriteLine($"CEP: {aluno.Cep}");
    Console.WriteLine($"Endereço: {aluno.Endereco}");
    Console.WriteLine($"Número: {aluno.Numero}");
    Console.WriteLine($"Bairro: {aluno.Bairro}");
    Console.WriteLine($"Cidade: {aluno.Cidade}");
    Console.WriteLine($"Estado: {aluno.Estado}");
    Console.WriteLine($"Nota 1: {aluno.Nota1}");
    Console.WriteLine($"Nota 2: {aluno.Nota2}");

    Console.ReadLine() ;
}

void AlterarAluno()
{
    Console.WriteLine("Informe o nome do aluno que deseja alterar:");
    string nomeBusca = Console.ReadLine();

    var alunos = alunoRepositorio.BuscarAlunos();
    var aluno = alunos.FirstOrDefault(x => x.Nome.Contains(nomeBusca));

    if (aluno == null)
    {
        Console.WriteLine("Aluno não encontrado.");
        return;
    }

    Console.WriteLine("Informe os novos dados (pressione Enter para manter o valor atual):");

    Console.WriteLine($"Nome atual: {aluno.Nome}");
    string novoNome = Console.ReadLine();
    if (!string.IsNullOrEmpty(novoNome)) aluno.Nome = novoNome;

    Console.WriteLine($"Idade atual: {aluno.Idade}");
    string novaIdade = Console.ReadLine();
    if (!string.IsNullOrEmpty(novaIdade)) aluno.Idade = int.Parse(novaIdade);

    var retorno = alunoRepositorio.AtualizarAluno(aluno);
    Console.WriteLine(retorno);
    Console.ReadLine();
}

void ExcluirAluno()
{
    Console.WriteLine("Informe o nome do aluno que deseja excluir:");
    string nomeBusca = Console.ReadLine();

    var alunos = alunoRepositorio.BuscarAlunos();
    var aluno = alunos.FirstOrDefault(x => x.Nome.Contains(nomeBusca));

    if (aluno == null)
    {
        Console.WriteLine("Aluno não encontrado.");
        return;
    }

    Console.WriteLine($"Tem certeza que deseja excluir o aluno {aluno.Nome}? (s/n)");
    string confirmacao = Console.ReadLine();

    if (confirmacao.ToLower() == "s")
    {
        var retorno = alunoRepositorio.ExcluirAluno(aluno.Cpf); 
        Console.WriteLine(retorno);
    }
    else
    {
        Console.WriteLine("Operação cancelada.");
    }

    Console.ReadLine();
}