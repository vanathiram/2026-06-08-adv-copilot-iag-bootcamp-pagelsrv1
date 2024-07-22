public interface IFlightRepository
{
    void AddFlight(Flight flight);
    
    Flight GetFlightById(int id);

    List<Flight> GetAllFlights();

    void UpdateFlight(Flight flight);
}