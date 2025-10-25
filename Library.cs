using System;
using System.Collections.Generic;

public class Library
{
    private readonly List<LibraryItem> _items = new();

    public delegate void ItemEventHandler(LibraryItem item, string message);
    public event ItemEventHandler? ItemAdded;
    public event ItemEventHandler? ThresholdExceeded;

    public static int TotalItemsCount { get; private set; } = 0;
    public int Threshold { get; set; } = 5;

    public void AddItem(LibraryItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        _items.Add(item);
        TotalItemsCount = _items.Count;

        ItemAdded?.Invoke(item, $"Item '{item.Title}' added. Total items: {TotalItemsCount}");

        if (_items.Count >= Threshold)
        {
            ThresholdExceeded?.Invoke(item, $"Threshold reached: {TotalItemsCount} items (threshold: {Threshold})");
        }
    }

    public void ShowAll()
    {
        foreach (var it in _items)
        {
            it.DisplayInfo();
            System.Console.WriteLine(new string('-', 40));
        }
    }

    public IReadOnlyList<LibraryItem> Items => _items.AsReadOnly();
}
