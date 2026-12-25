using System;

namespace NotificationUsingDelegate
{
    public delegate void NotificationDelegate(string message);

    public class EventManager
    {
        public void SendNotification(string message)
        {
            Console.WriteLine(message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            EventManager eventManager = new EventManager();
            NotificationDelegate notify = eventManager.SendNotification;
            notify("Reminder: Your meeting is scheduled at 3 PM.");
            Console.ReadKey();
        }
    }
}