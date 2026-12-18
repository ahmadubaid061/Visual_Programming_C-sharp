using System;
using System.Collections;

namespace ActivityApp
{
    class ActivityRecord
    {
        public string ActivityName;
        public string MemberName;

        public ActivityRecord(string activityName, string memberName)
        {
            ActivityName = activityName;
            MemberName = memberName;
        }
    }

    class ActivityManager
    {
        Hashtable records = new Hashtable();

        public void AddRecord(string activityName, string memberName)
        {
            if (records.ContainsKey(memberName))
            {
                Console.WriteLine("Member '" + memberName + "' is already enrolled.");
                return;
            }

            records.Add(memberName, new ActivityRecord(activityName, memberName));
        }

        public ActivityRecord GetRecord(string memberName)
        {
            if (records.ContainsKey(memberName))
            {
                return (ActivityRecord)records[memberName];
            }

            return null;
        }

        public void DisplayAll()
        {
            foreach (DictionaryEntry entry in records)
            {
                ActivityRecord r = (ActivityRecord)entry.Value;
                Console.WriteLine("Activity: " + r.ActivityName);
                Console.WriteLine("Member:   " + r.MemberName);
                Console.WriteLine("-------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ActivityManager manager = new ActivityManager();

            manager.AddRecord("Football", "Ubaid");
            manager.AddRecord("Chess", "Ahmad");
            manager.AddRecord("Debate", "GUllab");

            Console.WriteLine("All Activity Records:");
            manager.DisplayAll();

            Console.WriteLine("\nRecord for member 'Ahmad':");
            ActivityRecord r = manager.GetRecord("Ahmad");

            if (r != null)
            {
                Console.WriteLine("Activity: " + r.ActivityName);
                Console.WriteLine("Member:   " + r.MemberName);
            }

            Console.ReadKey();
        }
    }
}