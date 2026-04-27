using System.Reflection;

namespace Advanced_c__03;

internal class Program
{
    static void Main(string[] args)
    {
        // Exercise 1: Student Grade Manager
        // 1.	Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
        var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
        // 2.	Print the collection, Count, first and last grade
        Console.WriteLine(string.Join(", ", grades));
        Console.WriteLine(grades.Count);
        Console.WriteLine(grades.First());
        Console.WriteLine(grades.Last());
        // 3.	Sort the grades ascending, then print
        grades.Sort();
        Console.WriteLine(string.Join(", ", grades));
        // 4.	Get the first grade above 90 how
        var gradeAbove90 = grades.Find(g => g > 90);
        if (gradeAbove90 != 0)
        {
            Console.WriteLine(gradeAbove90);
        }
        else
        {
            Console.WriteLine("No grade above 90");
        }
        // 5.	Get all grades below 75 (failing grades)
        var fallingGrades = grades.FindAll(g => g < 75);
        if (fallingGrades.Count == 0)
        {
            Console.WriteLine("No grade bellow 90");
        }
        else
        {
            Console.WriteLine(string.Join(", ", fallingGrades));
        }
        // 6.	Remove all failing grades (below 75)
        grades.RemoveAll(g => g < 75);
        Console.WriteLine(string.Join(", ", grades));
        // 7.	Check if any grade equals 100
        Console.WriteLine(grades.Any(grade => grade == 100) ? "We have grade equal 100" : "We not have grade equal 100");
        //8.	Create a List<string> where each grade becomes "Grade: X"
        var newGrades = grades.Select(grades => $"Grade: {grades}").ToList();
        Console.WriteLine(string.Join(", ", newGrades));


        // Exercise 2: Leaderboard
        // Create a leaderboard that automatically sorts players by score
        //1.	Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
        var leaderboard = new SortedList<int, string>();
        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");
        // 2.	Print all entries (they should be sorted by score automatically)
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
        }
        // 3.	Access the first key and first value 
        Console.WriteLine($"First Key: {leaderboard.Keys[0]}, First Value: {leaderboard.Values[0]}");
        // 4.	Check if score 500 exists
        Console.WriteLine($"Score 500 exists: {leaderboard.ContainsKey(500)}");
        // 5.	Safely get the player with score 999
        leaderboard.TryGetValue(999, out string? player);
        Console.WriteLine($"Player 999: {player ?? "Not Found"}");
        // 6.	Remove the player with score 200 and print the updated list
        leaderboard.Remove(200);
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
        }

        // Exercise 3: Phone Book
        // Build a phone book application.
        // 1.	Create a Collection  with 4 contacts (name → phone number)
        var phoneBook = new Dictionary<string, string>
        {
            {"Ibrahim", "0123"}, {"Nourhan", "0456"}, {"Ahmed", "0789"}, {"Sara", "0111"}
        };
        // 2.	Add a new contact using [] syntax (add or update)
        phoneBook["Mona"] = "0222";
        //3.	Try adding a duplicate using .Add() — catch the exception and print the error
        try
        {
            phoneBook.Add("Ibrahim", "0123");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        //4.	Try adding a duplicate using .TryAdd() — print whether it succeeded
        bool added = phoneBook.TryAdd("Ibrahim", "0123");
        Console.WriteLine($"TryAdd Succeeded: {added}");
        //5.	Search for a contact that doesn’t exist
        var phone = phoneBook.GetValueOrDefault("NonExistent");
        Console.WriteLine($"NonExistent: {phone ?? "Not Found"}");
        // 6.	Get a contact with a fallback of "Not Found"
        phoneBook.TryGetValue("NonExistent", out string? number);
        Console.WriteLine($"NonExistent: {number ?? "Not Found"}");
        // 7.	Print all Keys on one line, then all Values on another line
        Console.WriteLine(string.Join(", ", phoneBook.Keys));
        Console.WriteLine(string.Join(", ", phoneBook.Values));


        // Exercise 4: Unique Email Validator
        // Use Collection to manage unique email addresses.
        // 1.	Create a HashSet<string> with a case-insensitive comparer: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        var emailSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // 2.	Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
        emailSet.Add("ahmed@test.com");
        emailSet.Add("AHMED@test.com");
        emailSet.Add("sara@test.com");
        emailSet.Add("Sara@Test.Com");
        // 3.	Print Count — how many are actually stored? Explain why.
        Console.WriteLine($"Count: {emailSet.Count}");
        // Explanation: Count is 2 because the StringComparer treats uppercase/lowercase 
        // as identical, and HashSets only store unique values.

        // 4.	Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
        var setA = new HashSet<int>() { 1, 2, 3, 4, 5 };
        var setB = new HashSet<int>() { 4,5,6,7,8};
        // 5.	Print the result of: UnionWith, IntersectWith, ExceptWith
        var setUnion = new HashSet<int>(setA);
        setUnion.UnionWith(setB);
        Console.WriteLine($"Union: {string.Join(", ", setUnion)}");
        var setIntersect = new HashSet<int>(setA);
        setIntersect.IntersectWith(setB);
        Console.WriteLine($"Intersect: {string.Join(", ", setIntersect)}");
        var expectSet = new HashSet<int>(setA);
        expectSet.ExceptWith(setB);
        Console.WriteLine($"Except: {string.Join(", ", expectSet)}");
        //  6.	Use IsSubsetOf to check if {1,2} is a subset of Set A
        bool isSubset= new HashSet<int>() { 1, 2 }.IsSubsetOf(setA);
        Console.WriteLine($"Is {{1,2}} a subset of Set A: {isSubset}");


        // Exercise 5: Print Queue Simulator
        // Simulate a printer queue 
        // Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
        var printQueue = new Queue<string>();
        printQueue.Enqueue("Report.pdf");
        printQueue.Enqueue("Invoice.pdf");
        printQueue.Enqueue("Letter.docx");
        printQueue.Enqueue("Resume.pdf");
        printQueue.Enqueue("Photo.jpg");
        //1.	Print the queue contents and Count
        Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
        Console.WriteLine($"Count: {printQueue.Count}");
        //2.	Use Peek to see which document will print next (without removing)
        Console.WriteLine("Next to print: " + printQueue.Peek());
        //3.	Process the queue: Dequeue each document and print "Printing: [name]"
       while (printQueue.Count > 0)
        {
            Console.WriteLine($"Printing: {printQueue.Dequeue()}");
        }
        // 4.	Try TryDequeue on the now-empty queue — what happens?
        bool success = printQueue.TryDequeue(out string? emptyResult);
        Console.WriteLine($"Dequeue Success: {success}");


        //Exercise 6: Browser History (Undo)
        // Simulate browser back/forward 
        //Create a Stack<string> for browser history
        var browserHistory = new Stack<string>();
        //1.	Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
        browserHistory.Push("google.com");
        browserHistory.Push("github.com");
        browserHistory.Push("stackoverflow.com");
        browserHistory.Push("youtube.com");
        browserHistory.Push("claude.ai");
        // 2.	Use Peek to see the current page (top of stack)
        Console.WriteLine("Current page: " + browserHistory.Peek());
        //3.	Press "back" 3 times using Pop — print each page you leave
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Going back from: {browserHistory.Pop()}");
        }
        //4.	Print the current page after going back
        Console.WriteLine("Current page after going back: " + browserHistory.Peek());
        //5.	Try TryPop on an empty stack — what happens?
        browserHistory.Clear();// remove remaining items to make it empty
        // TryPop returns false if the stack is empty, and popResult will be null in this case
        bool popSuccess = browserHistory.TryPop(out string? popResult);
        Console.WriteLine("TryPop Success: " + popSuccess);

    }
}
