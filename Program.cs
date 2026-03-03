Console.WriteLine("Bem-vindo, digite uma temperatura em graus Celsius para ser convertido em Fahrenheit ou Kelvin.");
string input = Console.ReadLine();
if (double.TryParse(input, out double celsius))
{
    double fahrenheit = (celsius * 9 / 5) + 32;
    double kelvin = celsius + 273.15;

    Console.WriteLine($"{celsius}°C é igual a {fahrenheit}°F e {kelvin}k.");
}
else
{
    Console.WriteLine("Entrada inválida. Por favor,digite um número válido para a temperatura em graus Celsius.");
}