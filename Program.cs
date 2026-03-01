using System;
using System.Collections.Generic;

interface IPaymentStrategy
{
    void Pay(double amount);
}
class CardPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine("Оплата картой выполнена.");
        Console.WriteLine("Сумма: " + amount + " тг");
    }
}
class PayPalPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine("Оплата через PayPal выполнена.");
        Console.WriteLine("Сумма: " + amount + " тг");
    }
}
class CryptoPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine("Оплата криптовалютой выполнена.");
        Console.WriteLine("Сумма: " + amount + " тг");
    }
}
class PaymentContext
{
    private IPaymentStrategy strategy;

    public void SetStrategy(IPaymentStrategy newStrategy)
    {
        strategy = newStrategy;
    }

    public void Pay(double amount)
    {
        strategy.Pay(amount);
    }
}
class Program
{
    static void Main()
    {
        PaymentContext context = new PaymentContext();

        Console.WriteLine("Выберите способ оплаты:");
        Console.WriteLine("1 - Карта");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - Криптовалюта");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
            context.SetStrategy(new CardPayment());
        else if (choice == 2)
            context.SetStrategy(new PayPalPayment());
        else if (choice == 3)
            context.SetStrategy(new CryptoPayment());
        else
        {
            Console.WriteLine("Ошибка выбора");
            return;
        }

        Console.WriteLine("Введите сумму:");
        double amount = double.Parse(Console.ReadLine());

        context.Pay(amount);
    }
}
interface IObserver
{
    void Update(double rate);
}
interface ISubject
{
    void AddObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void Notify();
}

class CurrencyExchange : ISubject
{
    private List<IObserver> observers = new List<IObserver>();
    private double rate;

    public void SetRate(double newRate)
    {
        rate = newRate;
        Notify();
    }

    public void AddObserver(IObserver observer)
    {
        observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in observers)
        {
            observer.Update(rate);
        }
    }
}
class Bank : IObserver
{
    public void Update(double rate)
    {
        Console.WriteLine("Банк получил новый курс: " + rate);
    }
}
class ExchangeOffice : IObserver
{
    public void Update(double rate)
    {
        Console.WriteLine("Обменник обновил курс: " + rate);
    }
}
class Investor : IObserver
{
    public void Update(double rate)
    {
        Console.WriteLine("Инвестор следит за курсом: " + rate);
    }
}
class Program1
{
    static void Main1()
    {
        CurrencyExchange exchange = new CurrencyExchange();

        Bank bank = new Bank();
        ExchangeOffice office = new ExchangeOffice();
        Investor investor = new Investor();

        exchange.AddObserver(bank);
        exchange.AddObserver(office);
        exchange.AddObserver(investor);

        Console.WriteLine("Введите новый курс валюты:");
        double rate = double.Parse(Console.ReadLine());

        exchange.SetRate(rate);
    }
}