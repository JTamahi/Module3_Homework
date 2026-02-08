using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module3_Homework
{
    internal class Program
    {
        //============================================

        // TASK 1
        public class Order
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public double Price { get; set; }
        }
        public class CalculatePrice
        {
            public double CalculateTotalPrice(Order order)
            {
                // Рассчет стоимости с учетом скидок
                return order.Quantity * order.Price * 0.9;
            }
        }
        public class PaymentProcess
        {
            public void ProcessPayment(string paymentDetails)
            {
                // Логика обработки платежа
                Console.WriteLine("Payment processed using: " + paymentDetails);
            }
        }
        public class SendEmail
        {
            public void SendConfirmationEmail(string email)
            {
                // Логика отправки уведомления
                Console.WriteLine("Confirmation email sent to: " + email);
            }
        }
        //============================================

        //TASK 2

        public class Employee
        {
            public string Name { get; set; }
            public double BaseSalary { get; set; }
            public string EmployeeType { get; set; } // "Permanent", "Contract", "Intern"
        }

        public interface ICalculateSalary
        {
            double CalculateSalary(Employee employee);
        }

        class PermanentCalculate : ICalculateSalary
        {
            public double CalculateSalary(Employee employee)
            {
                return employee.BaseSalary * 1.2; // Permanent employee gets 20% bonus
            }
        }
        class ContractCalculate : ICalculateSalary
        {
            public double CalculateSalary(Employee employee)
            {
                return employee.BaseSalary * 1.1; // Contract employee gets 10% bonus
            }
        }
        class InternCalculate : ICalculateSalary
        {
            public double CalculateSalary(Employee employee)
            {
                return employee.BaseSalary * 0.8; // Intern gets 80% of the base salary
            }
        }

        //============================================

        //TASK 3

        public interface IPrint
        {
            void Print(string content);
        }
        public interface IScan
        {
            void Scan(string content);
        }
        public interface IFax
        {
            void Fax(string content);
        }

        public class AllInOnePrinter : IPrint, IScan, IFax
        {
            public void Print(string content)
            {
                Console.WriteLine("Printing: " + content);
            }

            public void Scan(string content)
            {
                Console.WriteLine("Scanning: " + content);
            }

            public void Fax(string content)
            {
                Console.WriteLine("Faxing: " + content);
            }
        }

        public class BasicPrinter : IPrint
        {
            public void Print(string content)
            {
                Console.WriteLine("Printing: " + content);
            }
        }

        //============================================

        //TASK 4

        public interface INotificationSender
        {
            void SendNotification(string message);
        }

        public class EmailSender : INotificationSender
        {
            public void SendNotification(string message)
            {
                Console.WriteLine("Email sent: " + message);
            }
        }

        public class SmsSender : INotificationSender
        {
            public void SendNotification(string message)
            {
                Console.WriteLine("SMS sent: " + message);
            }
        }

        public class NotificationService
        {
            INotificationSender notificationSender;

            public NotificationService(INotificationSender notificationSender)
            {
                this.notificationSender = notificationSender;
            }
            public void SendNotification(string message)
            {
                notificationSender.SendNotification(message);
            }
        }

        //============================================

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, C#!");
        }
    }
}
