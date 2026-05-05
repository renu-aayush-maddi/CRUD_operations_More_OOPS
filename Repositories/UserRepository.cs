using Notification_System.Models;

namespace Notification_System.Repositories
{
    internal class UserRepository : AbstractRepository<int,User>
    {
        static int lastid = 0;
        public UserRepository()
        {
            items = new Dictionary<int,User>();
        }

        public override User Add(User item)
        {
            item.Id = ++lastid;

            items.Add(item.Id,item);

            return item;
        }
    }
}