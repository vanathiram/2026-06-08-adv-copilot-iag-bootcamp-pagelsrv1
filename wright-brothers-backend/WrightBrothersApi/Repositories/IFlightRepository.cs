namespace WrightBrothersApi.Repositories
{
    public interface IFlightRepository
    {
        List<Flight> GetAllFlights();

        Flight GetFlightById(int id);

        void AddFlight(Flight flight);

        void UpdateFlight(Flight flight);
    }
}