namespace BajajConferenceWithAsyncAwait
{
    internal class Program
    {
        static void Main(string[] args)
        {
            internal class Program
        {
            static async Task Main(string[] args)
            {
                try
                {
                    var nominations = await GetAllNominationsAsync();
                    Console.WriteLine();
                    var filteredEmployees = await GetFilteredNominationsAsync("Bangalore", nominations);
                    Console.WriteLine();
                    var flightBookingEmployeesList = await BookFlightTicketsAsync(filteredEmployees);
                    Console.WriteLine();
                    var hotelBookingEmployeesList = await BookHotelsAsync(flightBookingEmployeesList);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            private static Task<List<ConferenceDetails>> GetAllNominationsAsync()
            {
                return Task<List<ConferenceDetails>>.Run(() =>
                {
                    return new List<ConferenceDetails>()
            {
                new ConferenceDetails(){EmployeeId=1023,EmployeeName="Manisha K.",TravelingCity="Mumbai",Confirmation=true,Department="Human Resource"},
                new ConferenceDetails(){EmployeeId=1011,EmployeeName="Manish Kushik",TravelingCity="Delhi",Confirmation=true,Department="PMO"},
                new ConferenceDetails(){EmployeeId=3323,EmployeeName="Ramakant Debata",TravelingCity="Bhubaneshwar",Confirmation=true,Department="Sales"},
                new ConferenceDetails(){EmployeeId=3333,EmployeeName="Ajay Mark",TravelingCity="Bangalore",Confirmation=true,Department="Operations"},
                new ConferenceDetails(){EmployeeId=3333,EmployeeName="Pravinkumar R. D.",TravelingCity="Pune",Confirmation=true,Department="L & D Team"},
            };
                });
            }
            private static Task<List<ConferenceDetails>> GetFilteredNominationsAsync(string filterCity, List<ConferenceDetails> nominations)
            {
                foreach (var employee in nominations)
                {
                    Console.WriteLine($"Employee {employee.EmployeeName} from department {employee.Department} will attend the conference from city {employee.TravelingCity}!");
                }
                return Task.Run(() =>
                {
                    return nominations.Where(e => e.TravelingCity != filterCity).ToList();
                });
            }
            private static Task<List<ConferenceDetails>> BookFlightTicketsAsync(List<ConferenceDetails> nominations)
            {
                foreach (var employee in nominations)
                {
                    Console.WriteLine($"Employee {employee.EmployeeName} from department {employee.Department} will fly from {employee.TravelingCity} to Pune by Air India!");
                }
                return Task.Run(() =>
                {
                    return nominations;
                });
            }
            private static Task<List<ConferenceDetails>> BookHotelsAsync(List<ConferenceDetails> nominations)
            {
                foreach (var employee in nominations)
                {
                    Console.WriteLine($"Employee {employee.EmployeeName} from department {employee.Department} will be staying at IBIS Hotel Viman Nagar!");
                }
                return Task.Run(() =>
                {
                    return nominations;
                });
            }
        }

    }
}
