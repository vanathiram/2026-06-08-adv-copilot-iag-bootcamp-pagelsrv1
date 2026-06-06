# Lab 1.2 - Aviation Incident Analysis ✈ Troubleshooting a Bug with GitHub Copilot

When you are testing the new feature and exploring other features in the project, you discovered a bug. You reach out to your team members, but they are all finishing up their days and are not available to help you. You noticed that there is a bug in the same file where you added the new feature. You decided to use GitHub Copilot Chat to help you fix the bug.

## Learning objectives

- Fix issues using GitHub Copilot Chat by explaining the issue and reproduction steps

## Estimated time to complete

- 20 min

## Task 0: Aerial surveillance

In this Lab 1.2, you will use GitHub Copilot Chat to help you fix a bug in the backend project. This Lab does not require Aerial surveillance. The 
previous Lab 1.1 should have provided you with the necessary information to understand the project and fix the bug.

<br/>

## Task 1: Troubleshooting a bug

You discovered a bug in the project where it returns the wrong flight by id.
Your task is to fix the bug in the project.

Here are the reproduction steps:

1. Run the backend project locally
2. Go to the browser and navigate to `http://localhost:1903/flights/2`

  ```
  http://localhost:1903/flights/2
  ```

3. Notice that it returned the flight with the id of `3` instead of `2`

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- First, reproduce the bug by following the reproduction steps.

</details>

<details>
  <summary>Click to open Hint 2</summary>

- Run the backend locally by running the following command:

  ```sh
  cd wright-brothers-backend/WrightBrothersApi
  dotnet run
  ```

</details>

<details>
  <summary>Click to open Hint 3</summary>

- Open GitHub Copilot Chat and explain the issue and reproduction steps.

</details>

<br/>

---

<br/>

**Expert solutions**

<details>
  <summary>Click to open Expert Solution 1</summary>

<br/>

- Open GitHub Copilot Chat (Ask Mode or Agent Mode) and describe the bug with reproduction steps:

  ```
  I found a bug in the project where it returns the wrong flight by id.
  Here are the reproduction steps:
  1. Run the backend project locally
  2. Navigate to http://localhost:1903/flights/2
  3. It returns the flight with id 3 instead of 2

  Can you help me find and fix this bug?
  ```

- GitHub Copilot will identify the root cause in `FlightRepository.cs`. The `GetFlightById` method uses `Flights.ElementAt(id)` which retrieves by **index** (zero-based) rather than by the `Id` property. Flight ID 2 is at index 1 — so `/flights/1` is fine, but `/flights/2` returns the element at index 2, which has ID 3.

- The fix:

  ```csharp
  // In wright-brothers-backend/WrightBrothersApi/Repositories/FlightRepository.cs
  public Flight GetFlightById(int id)
  {
      return Flights.FirstOrDefault(f => f.Id == id);
  }
  ```

- After applying the fix, run the backend and verify `GET /flights/2` now returns the flight with ID 2.

</details>

<br/>
<details>
  <summary>Click to open Expert Solution 2</summary>

  Use Copilot Agent Mode with prompt:

  ```
  There's a bug in the FlightsController. When I go to /flights/2, the app returns the wrong flight — it shows the flight with ID 3 instead of 2.

  Please investigate and fix the bug so that the correct flight is returned when requesting by ID. Make any updates necessary to resolve this.
  ```

</details>

<br/>

---

<br/>

## Task 2: The Disappearing Plane Bug

After fixing the flight bug, you test the planes API. You add a new plane via `POST /planes` and get a `201 Created` response. But when you call `GET /planes` immediately after — the new plane is gone.

Your task is to reproduce this bug, identify the root cause, and fix it.

**Reproduction steps:**

1. Run the backend project locally
2. Call `POST /planes` with a new plane body:

    ```json
    {
      "id": 99,
      "name": "Wright Model B",
      "year": 1910,
      "description": "Improved version of the Model A.",
      "rangeInKm": 60
    }
    ```

3. You receive `201 Created` — success!
4. Now call `GET /planes`
5. Notice the new plane is **not in the list**

<br/>

---

<br/>

**Hints**

<details>
  <summary>Click to open Hint 1</summary>

- Use the REST Client extension (or Swagger at `http://localhost:1903/swagger`) to reproduce the steps above.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Once reproduced, open Copilot Chat and describe the problem:

  ```
  I add a plane via POST /planes and get 201 Created, but when I call GET /planes immediately after,
  the new plane is not in the list. Why is this happening? Where is the data going?
  ```

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Look at how `PlanesController` stores its data vs how `FlightsController` stores its data. What's different about them?

</details>

<br/>

---

<br/>

**Expert Solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Use Copilot Agent Mode with the following prompt:

  ```
  There's a bug in PlanesController. I add a plane via POST /planes and get 201 Created,
  but when I call GET /planes the new plane is not there. The data disappears between requests.

  Please investigate the root cause and fix it. Look at how FlightsController handles data
  persistence for a reference pattern to follow.
  ```

- **Root cause:** The original `PlanesController` stored planes in `private readonly List<Plane> Planes = new List<Plane> { ... }` — an **instance field**. ASP.NET Core creates a new controller instance for every HTTP request. Each new request gets a fresh list initialized from the hardcoded values, so any `POST` writes are immediately discarded when the request ends.

- **Fix:** Introduce `IPlaneRepository` and `PlaneRepository`, register it as a **singleton** in `Program.cs`, and inject it into `PlanesController` — exactly as `IFlightRepository` is used in `FlightsController`.

  ```csharp
  // Program.cs — add after the FlightRepository registration
  builder.Services.AddSingleton<IPlaneRepository, PlaneRepository>();
  ```

  ```csharp
  // PlanesController.cs — constructor injection
  public PlanesController(ILogger<PlanesController> logger, IPlaneRepository planeRepository)
  {
      _logger = logger;
      _planeRepository = planeRepository;
  }
  ```

- After applying the fix, the singleton repository instance persists across requests and the plane data survives between calls.

</details>

<br/>

---

<br/>

## Task 3: Implement Missing API Endpoints

The frontend application makes API calls that don't have corresponding backend implementations. This means the plane detail page and the aerodynamics features will fail silently or throw errors in Lab 3.

Your task is to find the missing endpoints by examining the frontend service files and implement them in the backend.

> [!NOTE]
> The `IPlaneRepository` you created in Task 2 now gives you the perfect foundation to add the `calculateFlightPath` endpoint.

<br/>

---

<br/>

**Hints**

<details>
  <summary>Click to open Hint 1</summary>

- Look at `wright-brothers-frontend/src/services/FlightService.ts` — what endpoints does it call that might not exist in the backend?

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Look at `wright-brothers-frontend/src/services/PlaneService.ts` — same question.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Once you've identified the missing endpoints, use Copilot Agent Mode to implement them:

  ```
  The frontend service files call backend endpoints that don't exist yet.
  Examine wright-brothers-frontend/src/services/FlightService.ts and
  wright-brothers-frontend/src/services/PlaneService.ts to identify the missing endpoints,
  then implement them in the correct backend controllers.
  ```

</details>

<br/>

---

<br/>

**Expert Solution**

<details>
  <summary>Click to open Expert Solution</summary>

**Missing endpoint 1:** `POST /flights/{planeId}/calculateAerodynamics` — called by `FlightService.ts`

Add to `FlightsController.cs`:

```csharp
[HttpPost("{planeId}/calculateAerodynamics")]
public ActionResult<object> CalculateAerodynamics(int planeId)
{
    var flights = _flightRepository.GetAllFlights();
    var totalFlights = Math.Max(1, flights.Count);
    var liftToDragRatio = Math.Round(4.0 + (totalFlights * 0.5), 2);
    var dragCoefficient = Math.Round(0.045 - (totalFlights * 0.002), 4);
    var stallSpeedKph = Math.Round(28.0 + (planeId * 2.5), 1);

    return Ok(new
    {
        planeId,
        liftToDragRatio,
        dragCoefficient,
        stallSpeedKph,
        maxSpeedKph = Math.Round(stallSpeedKph * 1.8, 1)
    });
}
```

**Missing endpoint 2:** `POST /planes/calculateFlightPath` — called by `PlaneService.ts`

Add to `PlanesController.cs`:

```csharp
[HttpPost("calculateFlightPath")]
public ActionResult<object> CalculateFlightPath([FromBody] Plane plane)
{
    if (plane == null) return BadRequest("Plane data is required.");

    var waypointCount = Math.Max(2, plane.RangeInKm / 10);
    var cruisingAltitudeMeters = plane.Year < 1910 ? 150 : 3000;
    var estimatedSpeedKph = plane.Year < 1910 ? 48 : 120;

    return Ok(new
    {
        planeName = plane.Name,
        totalRangeKm = plane.RangeInKm,
        estimatedSpeedKph,
        cruisingAltitudeMeters,
        waypointCount
    });
}
```

</details>

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
