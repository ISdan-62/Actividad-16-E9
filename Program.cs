int numero = 1;
do
{
    if (numero % 2 == 0)
    {
        Console.WriteLine($"El numero: {numero} es par");
    }
    else
    {
        Console.WriteLine($"El numero: {numero} es impar");
    }
    numero++;
}  while (numero <=20);