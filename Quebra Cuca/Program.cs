while (true)
{
    Console.Clear();
    Console.WriteLine("Digite um numero: ");
    double? numero = double.Parse(Console.ReadLine());

    string valorPosVirgulaPorExtenso = obterCentavos(numero);
    string valorPorExtenso = obterMilhao((int)numero);

    if (numero == 1)
        Console.WriteLine("um real");

    if (numero % 1 != 0)
    {
        Console.WriteLine(valorPorExtenso + " reais " + "e " + valorPosVirgulaPorExtenso + " centavos");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine(valorPorExtenso + " reais");
        Console.ReadLine();
    }
}

static string ObterValorUnidade(double? n)
{
    if (n == 1)
        return "um";

    else if (n == 2)
        return "dois";

    else if (n == 3)
        return "tres";

    else if (n == 4)
        return "quatro";

    else if (n == 5)
        return "cinco";

    else if (n == 6)
        return "seis";

    else if (n == 7)
        return "sete";

    else if (n == 8)
        return "oito";

    else if (n == 9)
        return "nove";

    else
        return "";
}

static string ObterValorDezena(double? n)
{
    if (n == 10)
        return "dez";

    else if (n == 11)
        return "onze";

    else if (n == 12)
        return "doze";

    else if (n == 13)
        return "treze";

    else if (n == 14)
        return "quartoze";

    else if (n == 15)
        return "quinze";

    else if (n == 16)
        return "dezeseis";

    else if (n == 17)
        return "dezesete";

    else if (n == 18)
        return "dezoito";

    else if (n == 19)
        return "dezenove";

    double? valorUnidade = n % 10;
    string valorUnidadePorExtenso = ObterValorUnidade(valorUnidade);
    string valorDezenaExtenso = string.Empty;

    if (n - valorUnidade == 0)
        valorDezenaExtenso = "";

    else if (n - valorUnidade == 90)
        valorDezenaExtenso = "noventa";

    else if (n - valorUnidade == 80)
        valorDezenaExtenso = "oitenta";

    else if (n - valorUnidade == 70)
        valorDezenaExtenso = "setenta";

    else if (n - valorUnidade == 60)
        valorDezenaExtenso = "secenta";

    else if (n - valorUnidade == 50)
        valorDezenaExtenso = "cinquenta";

    else if (n - valorUnidade == 40)
        valorDezenaExtenso = "quarenta";

    else if (n - valorUnidade == 30)
        valorDezenaExtenso = "trinta";

    else if (n - valorUnidade == 20)
        valorDezenaExtenso = "vinte";

    if (valorUnidadePorExtenso == string.Empty || valorDezenaExtenso == string.Empty)
        return valorDezenaExtenso + valorUnidadePorExtenso;

    return valorDezenaExtenso + " e " + valorUnidadePorExtenso;
}

static string ObterValorCentena(double? n)
{
    double? valorDezena = n % 100;
    string valorDezenaPorExtenso = ObterValorDezena(valorDezena);
    string valorCentenaExtenso = string.Empty;

    if (n - valorDezena == 0)
        valorCentenaExtenso = "";

    else if (n - valorDezena == 900)
        valorCentenaExtenso = "novecentos";

    else if (n - valorDezena == 800)
        valorCentenaExtenso = "oitocentos";

    else if (n - valorDezena == 700)
        valorCentenaExtenso = "setecentos";

    else if (n - valorDezena == 600)
        valorCentenaExtenso = "seicentos";

    else if (n - valorDezena == 500)
        valorCentenaExtenso = "quinhentos";

    else if (n - valorDezena == 400)
        valorCentenaExtenso = "quatrocentos";

    else if (n - valorDezena == 300)
        valorCentenaExtenso = "trezentos";

    else if (n - valorDezena == 200)
        valorCentenaExtenso = "duzentos";

    else if (n - valorDezena == 100 && valorDezena != 0)
        valorCentenaExtenso = "cento";

    else
        valorCentenaExtenso = "cem";

    if (valorCentenaExtenso == string.Empty || valorDezenaPorExtenso == string.Empty)
        return valorCentenaExtenso + valorDezenaPorExtenso;

    return valorCentenaExtenso + " e " + valorDezenaPorExtenso;
}

static string ObterMilhar(double? n)
{
    double? valorCentena = n % 1000;
    double? valorMilhar = n - valorCentena;
    double? valorMilharEmTresDigitos = valorMilhar / 1000;

    string valorCentenaPorExtenso = ObterValorCentena(valorCentena);
    string valorMilharPorExtenso = ObterValorCentena(valorMilharEmTresDigitos);

    if (valorCentenaPorExtenso == string.Empty && valorMilharPorExtenso == string.Empty)
        return valorMilharPorExtenso + valorCentenaPorExtenso;

    if (valorMilharPorExtenso == string.Empty)
        return valorMilharPorExtenso + valorCentenaPorExtenso;

    if (valorCentenaPorExtenso == string.Empty)
        return valorMilharPorExtenso + " mil" + valorCentenaPorExtenso;

    return valorMilharPorExtenso + " mil" + " e " + valorCentenaPorExtenso;
}

static string obterMilhao(double? n)
{
    double? valormilhar = n % 1000000;
    double? valorMilhao = n - valormilhar;
    double? valorMilhaoEmTresDigitos = valorMilhao / 1000000;

    string valormilharPorExtenso = ObterMilhar(valormilhar);
    string valorMilhaoPorExtenso = ObterValorCentena(valorMilhaoEmTresDigitos);

    if (valormilharPorExtenso == string.Empty && valorMilhaoPorExtenso == string.Empty)
        return valorMilhaoPorExtenso + valormilharPorExtenso;

    if (valorMilhaoPorExtenso == string.Empty)
        return valorMilhaoPorExtenso + valormilharPorExtenso;

    if (valormilharPorExtenso == string.Empty)
        return valorMilhaoPorExtenso + " milhao " + valormilharPorExtenso;

    return valorMilhaoPorExtenso + " milhao" + " e " + valormilharPorExtenso;
}

static string obterCentavos(double? n)
{
    double? numerosPorVirgula = n % 1;
    double? numerosPosVirgulaPraDezena = numerosPorVirgula * 100;

    return ObterValorDezena(numerosPosVirgulaPraDezena);
}
