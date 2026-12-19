using Tyuiu.SobjaninMI.Sprint7.Project.V8.Lib;

namespace Tyuiu.SobjaninMI.Sprint7.Project.V8.Test;

[TestClass]
public class DataServiceTest
{
    private readonly DataService service = new DataService();

    [TestMethod]
    public void FilterAndSort()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Vehicle { Plate = "А123БВ72", Brand = "ГАЗель", Capacity = 3, IsReady = true },
            new Vehicle { Plate = "Б234ВА72", Brand = "ГАЗ", Capacity = 2, IsReady = false },
            new Vehicle { Plate = "В345АБ72", Brand = "ГАЗ", Capacity = 1, IsReady = true }
        };

        List<Vehicle> result = service.FindVehicles(vehicles, "газ", true, true);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("В345АБ72", result[0].Plate);
        Assert.AreEqual("А123БВ72", vehicles[0].Plate);
    }

    [TestMethod]
    public void Statistics()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Vehicle { Capacity = 1.5m, IsReady = true },
            new Vehicle { Capacity = 2.5m }
        };

        FleetStatistics result = service.GetStatistics(vehicles);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result.Ready);
        Assert.AreEqual(4m, result.Sum);
        Assert.AreEqual(2m, result.Average);
        Assert.AreEqual(1.5m, result.Min);
        Assert.AreEqual(2.5m, result.Max);
        Assert.AreEqual(0m, service.GetStatistics(new List<Vehicle>()).Average);
    }

    [TestMethod]
    public void DuplicatePlate()
    {
        Vehicle first = new Vehicle { Plate = "А123БВ72", Brand = "ГАЗ", Capacity = 3 };
        Vehicle duplicate = new Vehicle { Plate = "а123бв72", Brand = "Ford", Capacity = 1.5m };
        List<Vehicle> vehicles = new List<Vehicle> { first };

        Assert.IsNotNull(service.GetError(vehicles, duplicate, null));
        Assert.IsNull(service.GetError(vehicles, duplicate, first));
    }

    [TestMethod]
    public void SaveAndOpenCsv()
    {
        string path = Path.GetTempFileName();
        try
        {
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Vehicle { Plate = "А123БВ72", Brand = "ГАЗ; \"Соболь\"", Capacity = 1.5m, IsReady = true }
            };

            service.SaveCsv(path, vehicles);
            List<Vehicle> result = service.OpenCsv(path);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(vehicles[0].Brand, result[0].Brand);
            Assert.AreEqual(vehicles[0].Capacity, result[0].Capacity);
            Assert.IsTrue(result[0].IsReady);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
