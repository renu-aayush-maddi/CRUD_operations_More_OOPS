using Notification_System.Models;
using Notification_System.Notifications;
using Notification_System.Services;
using Notification_System.Repositories;

namespace Notification_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

             UserRepository repository = new UserRepository();
            NotificationService service = new NotificationService();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== NOTIFICATION MENU ===");

                Console.WriteLine("1.Add User");
                Console.WriteLine("2.View All Users");
                Console.WriteLine("3.Update User");
                Console.WriteLine("4.Delete User");
                Console.WriteLine("5.Send Email To All Users");
                Console.WriteLine("6.Send SMS To All Users");
                Console.WriteLine("7.Exit");
                Console.WriteLine("Enter Choice");

                int choice;

                while (!int.TryParse(Console.ReadLine(),out choice))
                {
                    Console.WriteLine("Invalid Input");
                }

                switch (choice)
                {
                    case 1:
                        User user = new User();
                        Console.WriteLine("Enter User Name");
                        user.Name = Console.ReadLine();

                        Console.WriteLine("Enter Email");
                        user.Email = Console.ReadLine();

                        Console.WriteLine("Enter Phone Number");
                        user.PhoneNumber = Console.ReadLine();

                        repository.Add(user);

                        Console.WriteLine("User Added Successfully");

                        break;

                    case 2:
                        var users = repository.GetAll();
                        if (users.Count == 0)
                        {
                            Console.WriteLine("No Users Available");
                            break;
                        }

                        Console.WriteLine("\n=== USERS LIST ===");

                        foreach (var item in users)
                        {
                            Console.WriteLine(item);
                            System.Console.WriteLine("-------------");
                        }
                        break;

                    case 3:
                        
                        Console.WriteLine("Enter User ID");

                        int updateId;

                        while (!int.TryParse(Console.ReadLine(),out updateId))
                        {
                            Console.WriteLine("Invalid ID");
                        }

                        User? existingUser = repository.Get(updateId);

                        if (existingUser == null)
                        {
                            Console.WriteLine("User Not Found");
                            break;
                        }

                        User updatedUser = new User();

                        updatedUser.Id = updateId;

                        Console.WriteLine("Enter new Name");
                        updatedUser.Name = Console.ReadLine() ??"";

                        Console.WriteLine("Enter new Email");
                        updatedUser.Email = Console.ReadLine() ??"";

                        Console.WriteLine("Enter new Phone");
                        updatedUser.PhoneNumber = Console.ReadLine() ??"";

                        repository.Update(updateId,updatedUser);

                        Console.WriteLine("User Updated");

                        break;


                    case 4:

                        Console.WriteLine("Enter User ID");

                        int deleteId;

                        while (!int.TryParse(Console.ReadLine(),out deleteId))
                        {
                            Console.WriteLine("Invalid ID");
                        }

                        var deletedUser = repository.Delete(deleteId);

                        if (deletedUser == null)
                        {
                            Console.WriteLine("User Not Found");
                        }else
                        {
                            Console.WriteLine("User Deleted");
                        }
                        break;

                        case 5:

                            var emailUsers = repository.GetAll();

                            if (emailUsers == null)
                            {
                                Console.WriteLine("No Users");
                                break;
                            }

                            Console.WriteLine("Enter Email Message");

                            string emailMessage = Console.ReadLine() ?? "";

                            foreach (var item in emailUsers)
                            {
                            EmailNotification email = new EmailNotification(item);
                            service.Send(email, emailMessage);
                            }
                            break;
                        case 6:

                            var smsUsers = repository.GetAll();

                            if (smsUsers == null)
                            {
                                Console.WriteLine("No Users");
                                break;
                            }

                            Console.WriteLine("Enter SMS Message");

                            string smsMessage = Console.ReadLine() ?? "";

                            foreach (var item in smsUsers)
                            {
                                SMSNotification sms = new SMSNotification(item);
                                service.Send(sms,smsMessage);
                            }
                            break;

                    case 7:
                        running = false;
                        Console.WriteLine("Application Closed");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}