using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.SobjaninMI.Sprint7.Project.V8.Lib;

public class DataService
{
    private const string Header = "Госномер;Марка;Исправен;Грузоподъёмность";

    public string? GetError(List<Vehicle> vehicles, Vehicle car, Vehicle? editingCar)
    {
        if (car.Plate.Length == 0 || car.Brand.Length == 0)
        {
            return "Введи госномер и марку.";
        }

        if (car.Plate.Length > 20 || car.Brand.Length > 60)
        {
            return "Госномер должен быть до 20 символов, марка — до 60.";
        }

        if (car.Capacity < 0.01m || car.Capacity > 10000m || car.Capacity != Math.Round(car.Capacity, 2))
        {
            return "Грузоподъёмность должна быть от 0,01 до 10000 т с точностью до сотых.";
        }

        foreach (Vehicle item in vehicles)
        {
            if (item != editingCar && item.Plate.Equals(car.Plate, StringComparison.OrdinalIgnoreCase))
            {
                return "Такой госномер уже есть.";
            }
        }

        return null;
    }

    public List<Vehicle> FindVehicles(List<Vehicle> vehicles, string search, bool onlyReady, bool sort)
    {
        List<Vehicle> found = new List<Vehicle>();
        foreach (Vehicle car in vehicles)
        {
            if (onlyReady && car.IsReady == false)
            {
                continue;
            }

            if (car.Plate.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                car.Brand.Contains(search, StringComparison.OrdinalIgnoreCase))
            {
                found.Add(car);
            }
        }

        if (sort)
        {
            found.Sort(CompareCapacity);
        }

        return found;
    }

    private static int CompareCapacity(Vehicle first, Vehicle second)
    {
        return first.Capacity.CompareTo(second.Capacity);
    }

    public FleetStatistics GetStatistics(List<Vehicle> vehicles)
    {
        FleetStatistics result = new FleetStatistics();
        result.Count = vehicles.Count;
        if (result.Count == 0)
        {
            return result;
        }

        result.Min = vehicles[0].Capacity;
        result.Max = vehicles[0].Capacity;
        foreach (Vehicle car in vehicles)
        {
            result.Sum += car.Capacity;
            result.Min = Math.Min(result.Min, car.Capacity);
            result.Max = Math.Max(result.Max, car.Capacity);
            if (car.IsReady)
            {
                result.Ready++;
            }
        }

        result.Average = result.Sum / result.Count;
        return result;
    }

    public List<Vehicle> OpenCsv(string path)
    {
        List<Vehicle> vehicles = new List<Vehicle>();
        using TextFieldParser csv = new TextFieldParser(path, Encoding.UTF8);
        csv.SetDelimiters(";");
        csv.HasFieldsEnclosedInQuotes = true;

        if (csv.ReadLine() != Header)
        {
            throw new FormatException("Не совпадают названия столбцов CSV.");
        }

        while (csv.EndOfData == false)
        {
            long line = csv.LineNumber;
            string[]? fields = csv.ReadFields();
            if (fields == null || fields.Length != 4 ||
                bool.TryParse(fields[2], out bool isReady) == false ||
                decimal.TryParse(fields[3], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                    out decimal capacity) == false)
            {
                throw new FormatException($"Строка {line}: неверный формат записи.");
            }

            Vehicle car = new Vehicle();
            car.Plate = fields[0].Trim();
            car.Brand = fields[1].Trim();
            car.IsReady = isReady;
            car.Capacity = capacity;

            string? error = GetError(vehicles, car, null);
            if (error != null)
            {
                throw new FormatException($"Строка {line}: {error}");
            }

            vehicles.Add(car);
        }

        return vehicles;
    }

    public void SaveCsv(string path, List<Vehicle> vehicles)
    {
        List<string> lines = new List<string>();
        lines.Add(Header);
        foreach (Vehicle car in vehicles)
        {
            string capacity = car.Capacity.ToString(CultureInfo.InvariantCulture);
            lines.Add($"{Quote(car.Plate)};{Quote(car.Brand)};{car.IsReady};{capacity}");
        }

        // Заменяем CSV после того, как новый файл записан целиком.
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines, new UTF8Encoding(true));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static string Quote(string text)
    {
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
