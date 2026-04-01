public interface INotifiable
{
    void sendNotification(string message);
}

public abstract class Person
{
    private string name;
    private int id;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine(" Name খালি রাখা যাবে না!");
                return;
            }
            name = value;
        }
    }
    public int Id
    {
        get { return id; }
        set {
            if(value <= 0)
            {
                Console.WriteLine(" ID positive হতে হবে!");
                return;
            }
            id = value;
        }
    }

    public Person(string name, int id)
    {
        this.name = name;
        this.id = id;
    }

    public abstract void printInfo();
}

public class Student : Person, INotifiable
{
    private double marks;

    public double Marks
    {
        get { return marks; }
        set
        {
            if(value<0 && value > 100)
            {
                Console.WriteLine(" Marks 0-100 এর মধ্যে হতে হবে!");
                return;
            }
            marks = value;
        }
    }
    public string parentPhoneNumber;
    public Student(string name, int id, double marks, string parentPhoneNumber) : base(name, id)
    {
        this.marks = marks;
        this.parentPhoneNumber = parentPhoneNumber;
    }

    public string getGrade()
    {
        if (Marks >= 80) return "A+";
        if (Marks >= 70) return "A";
        if (Marks >= 60) return "B";
        if (Marks >= 50) return "C";
        return "F";
    }
    public override void printInfo()
    {
        Console.WriteLine($"  [Student] Name: {Name}, ID: {Id}, Marks: {Marks}, Grade: {getGrade()}");
    } 
    public void sendNotification(string message)
    {
        Console.WriteLine($"  SMS to {parentPhoneNumber}: {message}");
    }
}

public class Teacher : Person, INotifiable
{
    public string subject {  get; set; }
    public string email { get; set; }

    public Teacher(string name, int id, string subject, string email) : base(name, id)
    {
        this.subject = subject;
        this.email = email;
    }

    public override void printInfo()
    {
        Console.WriteLine($"  [Teacher] Name: {Name}, ID: {Id}, Subject: {subject}");
    }
    public void sendNotification(string message)
    {
        Console.WriteLine($"  Email to {email}: {message}");
    }
}

public class School
{
    public string schoolName;
    private List<Person> people = new List<Person>();

    public School(string schoolName)
    {
        this.schoolName = schoolName;
    }

    public void AddPerson(Person p)
    {
        people.Add(p);
        Console.WriteLine($" '{p.Name}' added to {schoolName}!");
    }

    public void showAll()
    {
        Console.WriteLine($"\n--- {schoolName} — সবার তথ্য ---");
        if (people.Count == 0)
        {
            Console.WriteLine("  কেউ নেই! আগে Student বা Teacher যোগ করো।");
            return;
        }
        foreach (Person p in people)
        {
            p.printInfo();    
        }
        Console.WriteLine($"--- মোট: {people.Count} জন ---");
    }

    public Person searchbyID(int id)
    {
        foreach (Person p in people)
        {
            if (id == p.Id) return p;
        }
        return null;
    }

    public void notifyAll(string message)
    {
        Console.WriteLine($"\n Sending notification to everyone...");
        foreach(Person p in people)
        {
            if(p is INotifiable notifiable)
            {
                notifiable.sendNotification(message);
            }
        }
        Console.WriteLine(" Done!");
    }
}

public class Program
{
    static void Main(string[] args)
    {
        School school = new School("BN school and college ctg");
        bool running = true;

        Console.WriteLine(" Welcome to School Management System!\n");

        while (running)
        {
            Console.WriteLine("\n===== Menu =====");
            Console.WriteLine("1. Student যোগ করো");
            Console.WriteLine("2. Teacher যোগ করো");
            Console.WriteLine("3. সবার তথ্য দেখো");
            Console.WriteLine("4. ID দিয়ে খোঁজো");
            Console.WriteLine("5. সবাইকে Notification পাঠাও");
            Console.WriteLine("6. বের হও");
            Console.WriteLine("================");
            Console.Write("Choose (1-6): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent(school);
                    break;
                case "2":
                    AddTeacher(school);
                    break;
                case "3":
                    school.showAll();
                    break;
                case "4":
                    SearchPerson(school);
                    break;
                case "5":
                    Console.Write("Message: ");
                    string msg = Console.ReadLine();
                    school.notifyAll(msg);
                    break;
                case "6":
                    running = false;
                    Console.WriteLine("👋 Goodbye!");
                    break;
                default:
                    Console.WriteLine("❌ ভুল option! 1-6 এর মধ্যে দাও।");
                    break;
            }
        }
    }

    static void AddStudent(School school)
    {
        Console.Write("Student-এর নাম: ");
        string name = Console.ReadLine();

        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Marks (0-100): ");
        double marks = double.Parse(Console.ReadLine());

        Console.Write("Parent-এর Phone: ");
        string phone = Console.ReadLine();

        Student s = new Student(name, id, marks, phone);
        school.AddPerson(s);
    }

    static void AddTeacher(School school)
    {
        Console.Write("Teacher-এর নাম: ");
        string name = Console.ReadLine();

        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Subject: ");
        string subject = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Teacher t = new Teacher(name, id, subject, email);
        school.AddPerson(t);
    }

    static void SearchPerson(School school)
    {
        Console.Write("ID দাও: ");
        int id = int.Parse(Console.ReadLine());

        Person found = school.searchbyID(id);
        if (found != null)
        {
            Console.WriteLine("✅ Found!");
            found.printInfo();      
        }
        else
        {
            Console.WriteLine("❌ এই ID-তে কেউ নেই!");
        }
    }

}
