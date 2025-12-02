// Design Pattern: Observer Pattern
// Type: Behavioral Pattern
// Why it's useful: The Observer pattern lets one object broadcast updates to any number
//  of other objects without hard coding those connections. It basically switches things
//  from a "polling" model to a "push" model, which keeps the code cleaner and avoids
//  tight coupling.
// UML Example: https://refactoring.guru/design-patterns/observer
// Why I picked it: I like that it makes communication between objects way more flexible.
//  I could see myself using this in future projects where different parts of an app
//  need to react to changes (like a game UI updating when the player’s health changes).

using System;
using System.Collections.Generic;

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

public interface IObserver
{
    void Update(int newValue);
}

public class DataSource : ISubject
{
    private readonly List<IObserver> _observers = new();
    private int _value;

    public int Value
    {
        get => _value;
        set
        {
            _value = value;
            Notify();
        }
    }

    public void Attach(IObserver observer) => _observers.Add(observer);
    public void Detach(IObserver observer) => _observers.Remove(observer);

    public void Notify()
    {
        foreach (var obs in _observers)
        {
            obs.Update(_value);
        }
    }
}

public class Display : IObserver
{
    private readonly string _label;

    public Display(string label)
    {
        _label = label;
    }

    public void Update(int newValue)
    {
        Console.WriteLine($"{_label} updated: {newValue}");
    }
}

public class Program
{
    public static void Main()
    {
        var source = new DataSource();

        var display1 = new Display("Screen A");
        var display2 = new Display("Screen B");

        source.Attach(display1);
        source.Attach(display2);

        source.Value = 10;
        source.Value = 25;
    }
}
