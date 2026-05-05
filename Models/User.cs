namespace Notification_System.Models
{
    internal partial class User
    {
        public int Id {get;set;}
        public string Name {get;set;} = string.Empty;
        public string Email {get;set;} = string.Empty;
        public string PhoneNumber {get;set;} = string.Empty;
        

        // public override string ToString()
        // {
        //     return $"Name : {Name}\nEmail : {Email}\nPhone Number : {PhoneNumber}";
        // }
    }
}