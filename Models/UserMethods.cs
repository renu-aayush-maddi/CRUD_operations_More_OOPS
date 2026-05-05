//partial class


namespace Notification_System.Models
{
     internal partial class User
    {
    public override string ToString()
        {
            return $"Name : {Name}\nEmail : {Email}\nPhone Number : {PhoneNumber}";
        }
    }
}