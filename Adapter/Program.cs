
public class PaymentAdapterPattern
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }

    public class PayPalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Проведение платежа на сумму {amount}");
        }
    }

    public class StripePaymentService
    {
        public void MakeTransaction(double totalAmount)
        {
            Console.WriteLine($"Транзакция на сумму {totalAmount} выполнена.");
        }
    }
    
    public class SquarePaymentGateway
    {
        public void Charge(decimal chargeAmount)
        {
             Console.WriteLine($"Списание на сумму {chargeAmount} подтверждено.");
        }
    }

    public class StripePaymentAdapter : IPaymentProcessor
    {
        private readonly StripePaymentService _stripeService;

        public StripePaymentAdapter(StripePaymentService stripeService)
        {
            _stripeService = stripeService;
        }

        public void ProcessPayment(double amount)
        {
            _stripeService.MakeTransaction(amount);
        }
    }
    
    public class SquarePaymentAdapter : IPaymentProcessor
    {
        private readonly SquarePaymentGateway _squareGateway;
        
        public SquarePaymentAdapter(SquarePaymentGateway squareGateway)
        {
            _squareGateway = squareGateway;
        }
        
        public void ProcessPayment(double amount)
        {
            _squareGateway.Charge((decimal)amount);
        }
    }

    public static void Main(string[] args)
    {

        IPaymentProcessor payPalProcessor = new PayPalPaymentProcessor();
        payPalProcessor.ProcessPayment(123.45);
        Console.WriteLine();

        StripePaymentService stripeService = new StripePaymentService();
        IPaymentProcessor stripeAdapter = new StripePaymentAdapter(stripeService);
        stripeAdapter.ProcessPayment(234.56);
        Console.WriteLine();
        
        SquarePaymentGateway squareGateway = new SquarePaymentGateway();
        IPaymentProcessor squareAdapter = new SquarePaymentAdapter(squareGateway);
        squareAdapter.ProcessPayment(456.78);
        Console.WriteLine();
        
        ProcessOrder(new PayPalPaymentProcessor(), 100);
        ProcessOrder(new StripePaymentAdapter(new StripePaymentService()), 200);
        ProcessOrder(new SquarePaymentAdapter(new SquarePaymentGateway()), 300);
    }
    
    public static void ProcessOrder(IPaymentProcessor processor, double amount)
    {
        Console.WriteLine($"Обработка заказа на сумму {amount}");
        processor.ProcessPayment(amount);
        Console.WriteLine("Заказ успешно обработан.\n");
    }
}