using WrightBrothersApi.Models;

namespace WrightBrothersApi.Repositories
{
    public interface IPlaneRepository
    {
        List<Plane> GetAllPlanes();

        Plane GetPlaneById(int id);

        Plane AddPlane(Plane plane);

        Plane UpdatePlane(Plane plane);
    }
}
