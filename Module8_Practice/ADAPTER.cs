using System;

class Program
{
    static void Main(string[] args)
    {
        DeliveryServiceFactory factory = new DeliveryServiceFactory();
        
        Console.WriteLine("=== внутренняя служба доставки ===");
        IInternalDeliveryService internalService = factory.GetDeliveryService("internal");
        internalService.DeliverOrder("ORD-001");
        Console.WriteLine(internalService.GetDeliveryStatus("ORD-001"));
        Console.WriteLine($"стоимость: {internalService.CalculateDeliveryCost("ORD-001")} тг\n");
        
        Console.WriteLine("=== внешняя служба A ===");
        IInternalDeliveryService serviceA = factory.GetDeliveryService("externalA");
        serviceA.DeliverOrder("ORD-002");
        Console.WriteLine(serviceA.GetDeliveryStatus("ORD-002"));
        Console.WriteLine($"стоимость: {serviceA.CalculateDeliveryCost("ORD-002")} тг\n");
        
        Console.WriteLine("=== внешняя служба B ===");
        IInternalDeliveryService serviceB = factory.GetDeliveryService("externalB");
        serviceB.DeliverOrder("ORD-003");
        Console.WriteLine(serviceB.GetDeliveryStatus("ORD-003"));
        Console.WriteLine($"стоимость: {serviceB.CalculateDeliveryCost("ORD-003")} тг\n");
        
        Console.WriteLine("=== внешняя служба C ===");
        IInternalDeliveryService serviceC = factory.GetDeliveryService("externalC");
        serviceC.DeliverOrder("ORD-004");
        Console.WriteLine(serviceC.GetDeliveryStatus("ORD-004"));
        Console.WriteLine($"стоимость: {serviceC.CalculateDeliveryCost("ORD-004")} тг\n");
    }
}

public interface IInternalDeliveryService
{
    void DeliverOrder(string orderId);
    string GetDeliveryStatus(string orderId);
    double CalculateDeliveryCost(string orderId);
}

public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliverOrder(string orderId)
    {
        Console.WriteLine($"[внутренняя служба] доставка заказа {orderId}");
        LogDelivery($"заказ {orderId} отправлен внутренней службой");
    }
    
    public string GetDeliveryStatus(string orderId)
    {
        return $"[внутренняя служба] статус заказа {orderId}: в пути";
    }
    
    public double CalculateDeliveryCost(string orderId)
    {
        return 500;
    }
    
    private void LogDelivery(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");
    }
}

public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemId)
    {
        Console.WriteLine($"[служба A] отправка товара #{itemId}");
    }
    
    public string TrackShipment(int shipmentId)
    {
        return $"[служба A] отслеживание отправки #{shipmentId}: доставляется";
    }
    
    public double GetShippingCost(int itemId)
    {
        return 750;
    }
}

public class ExternalLogisticsServiceB
{
    public void SendPackage(string packageInfo)
    {
        Console.WriteLine($"[служба B] отправка посылки: {packageInfo}");
    }
    
    public string CheckPackageStatus(string trackingCode)
    {
        return $"[служба B] статус посылки {trackingCode}: на складе";
    }
    
    public double CalculateShippingPrice(string packageInfo)
    {
        return 600;
    }
}

public class ExternalLogisticsServiceC
{
    public void DispatchOrder(string orderDetails)
    {
        Console.WriteLine($"[служба C] отправка заказа: {orderDetails}");
    }
    
    public string GetOrderTracking(string orderRef)
    {
        return $"[служба C] трекинг заказа {orderRef}: в процессе доставки";
    }
    
    public double EstimateDeliveryCost(string orderDetails)
    {
        return 850;
    }
}

public class LogisticsAdapterA : IInternalDeliveryService
{
    private ExternalLogisticsServiceA externalService;
    
    public LogisticsAdapterA(ExternalLogisticsServiceA externalService)
    {
        this.externalService = externalService;
    }
    
    public void DeliverOrder(string orderId)
    {
        try
        {
            int itemId = int.Parse(orderId.Replace("ORD-", ""));
            Console.WriteLine($"[адаптер A] преобразование заказа {orderId}");
            externalService.ShipItem(itemId);
            LogDelivery($"заказ {orderId} передан в службу A");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ошибка адаптера A] {ex.Message}");
        }
    }
    
    public string GetDeliveryStatus(string orderId)
    {
        try
        {
            int shipmentId = int.Parse(orderId.Replace("ORD-", ""));
            return externalService.TrackShipment(shipmentId);
        }
        catch (Exception ex)
        {
            return $"[ошибка] {ex.Message}";
        }
    }
    
    public double CalculateDeliveryCost(string orderId)
    {
        try
        {
            int itemId = int.Parse(orderId.Replace("ORD-", ""));
            return externalService.GetShippingCost(itemId);
        }
        catch
        {
            return 0;
        }
    }
    
    private void LogDelivery(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");
    }
}

public class LogisticsAdapterB : IInternalDeliveryService
{
    private ExternalLogisticsServiceB externalService;
    
    public LogisticsAdapterB(ExternalLogisticsServiceB externalService)
    {
        this.externalService = externalService;
    }
    
    public void DeliverOrder(string orderId)
    {
        try
        {
            Console.WriteLine($"[адаптер B] преобразование заказа {orderId}");
            externalService.SendPackage($"посылка для заказа {orderId}");
            LogDelivery($"заказ {orderId} передан в службу B");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ошибка адаптера B] {ex.Message}");
        }
    }
    
    public string GetDeliveryStatus(string orderId)
    {
        try
        {
            return externalService.CheckPackageStatus(orderId);
        }
        catch (Exception ex)
        {
            return $"[ошибка] {ex.Message}";
        }
    }
    
    public double CalculateDeliveryCost(string orderId)
    {
        return externalService.CalculateShippingPrice($"посылка {orderId}");
    }
    
    private void LogDelivery(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");
    }
}

public class LogisticsAdapterC : IInternalDeliveryService
{
    private ExternalLogisticsServiceC externalService;
    
    public LogisticsAdapterC(ExternalLogisticsServiceC externalService)
    {
        this.externalService = externalService;
    }
    
    public void DeliverOrder(string orderId)
    {
        try
        {
            Console.WriteLine($"[адаптер C] преобразование заказа {orderId}");
            externalService.DispatchOrder($"детали заказа {orderId}");
            LogDelivery($"заказ {orderId} передан в службу C");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ошибка адаптера C] {ex.Message}");
        }
    }
    
    public string GetDeliveryStatus(string orderId)
    {
        try
        {
            return externalService.GetOrderTracking(orderId);
        }
        catch (Exception ex)
        {
            return $"[ошибка] {ex.Message}";
        }
    }
    
    public double CalculateDeliveryCost(string orderId)
    {
        return externalService.EstimateDeliveryCost($"заказ {orderId}");
    }
    
    private void LogDelivery(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");
    }
}

public class DeliveryServiceFactory
{
    public IInternalDeliveryService GetDeliveryService(string serviceType)
    {
        switch (serviceType.ToLower())
        {
            case "internal":
                return new InternalDeliveryService();
                
            case "externala":
                return new LogisticsAdapterA(new ExternalLogisticsServiceA());
                
            case "externalb":
                return new LogisticsAdapterB(new ExternalLogisticsServiceB());
                
            case "externalc":
                return new LogisticsAdapterC(new ExternalLogisticsServiceC());
                
            default:
                throw new ArgumentException($"неизвестный тип службы: {serviceType}");
        }
    }
}