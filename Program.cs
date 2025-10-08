string nomeAluno = "anna julia";

int notaGeral = 75;
double mediaExigida = 60;
const int Carga_Horaria = 60;
double notaDouble = Convert.ToDouble("notaGeral");
int a;
// Cast double to int.
a = (int)notaGeral;
Console.WriteLine(a);
Console.WriteLine(nomeAluno, notaGeral);
Console.ReadLine();
void ExibirCargaHoraria()
{
    Console.WriteLine(Carga_Horaria);
}
string ObterStatusPadrao()
{
    return "Em progresso";
}
bool VerificarAprovacao(int nota, double media)
{
    if (nota >= media)
        return true;
    return false;
}



