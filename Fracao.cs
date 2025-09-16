public class Fracao
{
    // Área de Teste
    // private string _teste = "";
    // public string Teste
    // {
    //     get
    //     {
    //         return _teste;
    //     }
    // }

    // Atributos
    private int _numerador;
    private int _denominador;

    // Construtores
    public Fracao(string fracao) : this(
        int.Parse(fracao.Split("/")[0]), // Numerador
        int.Parse(fracao.Split("/")[1])) { } // Denominador

    public Fracao(double fracao) : this(
        (int)(fracao * Math.Pow(10, fracao.ToString().Split(',')[1].Length)), // Numerador
        (int)Math.Pow(10, fracao.ToString().Split(",")[1].Length)) { } // Denominador

    public Fracao(int numerador) : this(numerador, 1) { }

    public Fracao(int numerador, int denominador)
    {
        for (var i = numerador; i > 1; i--)
        {
            if (numerador % i == 0 && denominador % i == 0)
            {
                numerador /= i;
                denominador /= i;
                i = numerador;
            }
        }
        _numerador = numerador;
        _denominador = denominador;
    }

    // Propriedades
    public int Numerador
    {
        get
        {
            return _numerador;
        }
    }

    public int Denominador
    {
        get
        {
            return _denominador;
        }
    }

    // Métodos

    // ToString
    public override string ToString()
    {
        return $"{Numerador}/{Denominador}";
    }

    // Somar
    public Fracao Somar(Fracao outro)
    {
        for (var i = _denominador; i <= _denominador * outro._denominador; i++)
        {
            if (i % _denominador == 0 && i % outro._denominador == 0)
            {
                _numerador = _numerador * (i / _denominador) + outro._numerador * (i / outro._denominador);
                _denominador = i;
                break;
            }
        }
        return new Fracao(_numerador, _denominador);
    }

    public Fracao Somar(int inteiro) => new Fracao(_numerador + inteiro * _denominador, _denominador);

    // +
    public static Fracao operator +(Fracao a, Fracao b)
    {
        for (var i = a._denominador; i <= (a._denominador * b._denominador); i++)
        {
            if (i % a._denominador == 0 && i % b._denominador == 0)
            {
                a._numerador = a._numerador * (i / a._denominador) + b._numerador * (i / b._denominador);
                a._denominador = i;
                break;
            }
        }
        return new Fracao(a._numerador, a._denominador);
    }

    public static Fracao operator +(Fracao a, int inteiro) => new Fracao(a._numerador + inteiro * a._denominador, a._denominador);

    public static Fracao operator +(Fracao a, double fracao)
    {
        var b = new Fracao(fracao);
        return a + b;
    }

    public static Fracao operator +(Fracao a, string fracao)
    {
        var b = new Fracao(fracao);
        return a + b;
    }

    // Igualdade ou Diferença
    public override bool Equals(object? o)
    {
        if (o is Fracao outro)
        {
            return _numerador == outro._numerador && _denominador == outro._denominador;
        }
        return false;
    }

    public static bool operator ==(Fracao a, Fracao b) => a._numerador == b._numerador && a._denominador == b._denominador;

    public static bool operator !=(Fracao a, Fracao b) => a._numerador != b._numerador || a._denominador != b._denominador;

    public static bool operator <(Fracao a, Fracao b) => a._numerador * b._denominador < b._numerador * a._denominador;

    public static bool operator >(Fracao a, Fracao b) => a._numerador * b._denominador > b._numerador * a._denominador;

    public static bool operator <=(Fracao a, Fracao b) => a._numerador * b._denominador <= b._numerador * a._denominador;

    public static bool operator >=(Fracao a, Fracao b) => a._numerador * b._denominador >= b._numerador * a._denominador;

    // Tipos de Fração
    public bool IsPropria => _numerador < _denominador;

    public bool IsImpropria => _numerador > _denominador;

    public bool IsAparente => _numerador % _denominador == 0;

    public bool IsUnitaria => _numerador == 1;
}