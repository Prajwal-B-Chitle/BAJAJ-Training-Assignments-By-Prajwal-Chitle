namespace BajajConferenceApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Arrange Conference!");
        Task<List<ConferenceDetails>> conferenceNominations = Task<List<ConferenceDetails>>.Run(() =>
        {
            return new List<ConferenceDetails>()
    {
        new ConferenceDetails(){EmployeeId=1023,EmployeeName="Manisha K.",TravelingCity="Mumbai",confirmation=true,Department="Human Resource"},
        new ConferenceDetails(){EmployeeId=1011,EmployeeName="Manish Kushik",TravelingCity="Delhi",confirmation=true,Department="PMO"},
        new ConferenceDetails(){EmployeeId=3323,EmployeeName="Ramakant Debata",TravelingCity="Bhubaneshwar",confirmation=true,Department="Sales"},
        new ConferenceDetails(){EmployeeId=3333,EmployeeName="Ajay Mark",TravelingCity="Bangalore",confirmation=true,Department="Operations"},
        new ConferenceDetails(){EmployeeId=3333,EmployeeName="Pravinkumar R. D.",TravelingCity="Pune",confirmation=true,Department="L & D Team"},
    };
        })
            .ContinueWith(nominations =>
            {
                Console.WriteLine();
                foreach (var nomini in nominations.Result)
                {
                    Console.WriteLine($"Employee {nomini.EmployeeName} from department {nomini.Department} will attend the conference from city {nomini.TravelingCity}!");
                }
                return nominations.Result.Where(n => n.TravelingCity != "Pune").ToList();
            }).ContinueWith(employees =>
            {
                Console.WriteLine();
                foreach (var nomini in employees.Result)
                {
                    Console.WriteLine($"Employee {nomini.EmployeeName} from department {nomini.Department} will fly from {nomini.TravelingCity} to Pune by Air India!");
                }
                return employees.Result;
            }).ContinueWith(employees =>
            {
                Console.WriteLine();
                foreach (var nomini in employees.Result)
                {
                    Console.WriteLine($"Employee {nomini.EmployeeName} from department {nomini.Department} will be staying at IBIS Hotel Viman Nagar!");
                }
                return employees.Result;
            });
        conferenceNominations.Wait();
        Console.WriteLine("Conference Arrangement is completed!");
    }
}
