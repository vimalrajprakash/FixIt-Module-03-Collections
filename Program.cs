
using System;
using System.Collections.Generic;

// Service Booking Model
public class ServiceBooking
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public decimal Amount { get; set; }
}

// Generic Repository
public class Repository<T>
{
    private readonly List<T> items = new();

    public void Add(T item)
    {
        items.Add(item);
    }

    public IReadOnlyList<T> GetAll()
    {
        return items.AsReadOnly();
    }

    public bool Remove(T item)
    {
        return items.Remove(item);
    }

    public int Count()
    {
        return items.Count;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("FIXIT - SERVICE HUB");
        Console.WriteLine("Module 3 - Collections & Generics");
        Console.WriteLine("================================");

        // 1. List<T>
        List<ServiceBooking> bookings = new()
        {
            new ServiceBooking
            {
                BookingId = 101,
                CustomerName = "Anbu",
                ServiceName = "AC Repair",
                Amount = 1200m
            },
            new ServiceBooking
            {
                BookingId = 102,
                CustomerName = "Babu",
                ServiceName = "Plumbing",
                Amount = 450m
            },
            new ServiceBooking
            {
                BookingId = 103,
                CustomerName = "Chitra",
                ServiceName = "Electrical",
                Amount = 1500m
            }
        };

        Console.WriteLine("\n1. Service Bookings - List");

        foreach (var booking in bookings)
        {
            Console.WriteLine(
                $"{booking.BookingId} | " +
                $"{booking.CustomerName} | " +
                $"{booking.ServiceName} | " +
                $"Rs.{booking.Amount:F2}");
        }

        // 2. Dictionary<TKey, TValue>
        Dictionary<string, decimal> services = new()
        {
            { "AC Repair", 1200m },
            { "Plumbing", 450m },
            { "Electrical", 1500m },
            { "TV Repair", 800m }
        };

        Console.WriteLine("\n2. Service Price Catalogue");

        foreach (var service in services)
        {
            Console.WriteLine(
                $"{service.Key}: Rs.{service.Value:F2}");
        }

        // Search for a service price
        if (services.TryGetValue("AC Repair", out decimal price))
        {
            Console.WriteLine($"AC Repair Price: Rs.{price:F2}");
        }

        // 3. Queue<T> - FIFO
        Queue<ServiceBooking> bookingQueue = new();

        foreach (var booking in bookings)
        {
            bookingQueue.Enqueue(booking);
        }

        Console.WriteLine("\n3. Booking Request Queue");
        Console.WriteLine($"Waiting Requests: {bookingQueue.Count}");

        if (bookingQueue.Count > 0)
        {
            var nextBooking = bookingQueue.Dequeue();

            Console.WriteLine(
                $"Processing Booking: {nextBooking.BookingId}");

            Console.WriteLine(
                $"Customer: {nextBooking.CustomerName}");
        }

        Console.WriteLine(
            $"Remaining Requests: {bookingQueue.Count}");

        // 4. Stack<T> - LIFO
        Stack<string> activityHistory = new();

        activityHistory.Push("Customer registered");
        activityHistory.Push("Service selected");
        activityHistory.Push("Booking created");

        Console.WriteLine("\n4. Activity History");
        Console.WriteLine($"Latest Activity: {activityHistory.Peek()}");

        Console.WriteLine(
            $"Removed Activity: {activityHistory.Pop()}");

        Console.WriteLine(
            $"Current Latest Activity: {activityHistory.Peek()}");

        // 5. HashSet<T>
        HashSet<string> categories = new()
        {
            "AC Repair",
            "Plumbing",
            "Electrical",
            "AC Repair",
            "TV Repair"
        };

        Console.WriteLine("\n5. Unique Service Categories");

        foreach (var category in categories)
        {
            Console.WriteLine(category);
        }

        Console.WriteLine(
            $"Unique Categories: {categories.Count}");

        // 6. Generic Repository
        Repository<ServiceBooking> repository = new();

        foreach (var booking in bookings)
        {
            repository.Add(booking);
        }

        Console.WriteLine("\n6. Generic Repository");

        Console.WriteLine(
            $"Stored Bookings: {repository.Count()}");

        foreach (var booking in repository.GetAll())
        {
            Console.WriteLine(
                $"{booking.BookingId} - {booking.CustomerName}");
        }

        repository.Remove(bookings[0]);

        Console.WriteLine(
            $"Bookings After Removal: {repository.Count()}");

        // Reusing the same generic class with string
        Repository<string> categoryRepository = new();

        categoryRepository.Add("AC Repair");
        categoryRepository.Add("Plumbing");

        Console.WriteLine(
            $"Stored Categories: {categoryRepository.Count()}");

        Console.WriteLine(
            "\nModule 3 Executed Successfully.");
    }
}
