# Lab 4.2 - Advanced Manufacturing ✈ Proof of Concepting with GitHub Copilot

You did it, you have successfully created automation for your application to validate the code, build the application, and deploy it to a (production) server. Your team is impressed with the progress you've made and the time you've saved by automating these tasks. To prepare for a future feature, your team lead has asked you to refine a user story from the backlog that describes reading flight data from a public API in order to enrich the application with additional information. You decide to use GitHub Copilot to help with Proof of Concepting that feature in order to show that it is feasible and to get a head start on the implementation.

## Estimated time to complete

- 20 min

## Learning objectives

- Use GitHub Copilot to help with Proof of Concepting a feature

- Use GitHub Copilot to generate scripts to achieve a functional goal

## Task 1: Count Airplanes in the Airspace

Create a script that reads public flight data and counts the total number of airplanes currently in the airspace.

> [!NOTE]
> The OpenSky Network API (`https://opensky-network.org/api/states/all`) **no longer allows anonymous access** — it returns `401 Unauthorized` for unauthenticated requests. This is intentional. Your task includes discovering this error and adding a graceful fallback so the script still demonstrates the feature without requiring credentials.

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to create a script using the OpenSky API:

```
https://opensky-network.org/api/states/all
```

Run the script. You will receive a `401 Unauthorized` error. This is expected — OpenSky requires authentication for this endpoint. Use Agent Mode to add a fallback:

```
The OpenSky API returns 401 for anonymous requests. Add a SAMPLE_STATES fallback array with at least 5 realistic entries that match the OpenSky state vector format, so the script still runs and demonstrates the feature.
```

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- GitHub Copilot will most likely generate Python code. Tell Copilot to create a script in your language of choice, like bash, powershell, etc.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- Run the script by following the instructions provided by GitHub Copilot 

- Check the output to see if the script is working as expected.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Open GitHub Copilot Chat and enter the following prompt:

  ```
  Create a PowerShell script that reads the total number of airplanes currently in the airspace
  using the OpenSky API (https://opensky-network.org/api/states/all).
  If the API returns a 401 error, fall back to SAMPLE_STATES — a hardcoded array with at least
  5 realistic OpenSky state vector entries — and print the total count using the sample data.
  ```

- GitHub Copilot will generate a PowerShell script with a fallback. The key pattern looks like:

  ```powershell
  # Fallback sample data when OpenSky API returns 401
  $SAMPLE_STATES = @(
      @("abc123", "N12345 ", "US", 1717200000, 1717200000, -87.6298, 41.8781, 10000, $false, 250, 45, $null, $null, $null, "1234", $false, 0),
      @("def456", "BA0117 ", "GB", 1717200000, 1717200000, -0.4543, 51.4775, 11000, $false, 270, 90, $null, $null, $null, "5600", $false, 0),
      @("ghi789", "LH0400 ", "DE", 1717200000, 1717200000, 8.5622, 50.0379, 9000, $false, 220, 180, $null, $null, $null, "3400", $false, 0),
      @("jkl012", "AF0001 ", "FR", 1717200000, 1717200000, 2.3522, 48.8566, 12000, $false, 300, 270, $null, $null, $null, "6700", $false, 0),
      @("mno345", "KL0601 ", "NL", 1717200000, 1717200000, 4.9041, 52.3676, 8000, $false, 200, 0, $null, $null, $null, "2100", $false, 0)
  )

  $url = "https://opensky-network.org/api/states/all"
  try {
      $response = Invoke-RestMethod -Uri $url -Method Get -ErrorAction Stop
      $states = $response.states
  } catch {
      Write-Warning "OpenSky API unavailable (likely 401). Using sample data."
      $states = $SAMPLE_STATES
  }

  Write-Output "Total airplanes in the airspace: $($states.Count)"
  ```

- Copy the script to `get-airplanes.ps1` in the root of your repository and run it:

  ```bash
  pwsh get-airplanes.ps1
  ```

</details>

<br/>

---

<br/>

## Task 2: Aggregate by Country

Adjust the script so that it aggregates per country the amount of airplanes that are currently in the airspace using GitHub Copilot

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to aggregate the amount of airplanes per country:

  ```
  Change the script to aggregate the amount of airplanes per country
  ```


</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Make sure to run the script and check the output to see if the script outputs a list of countries with the amount of airplanes in the airspace.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Continue the conversation with Copilot and ask to aggregate the amount of airplanes per country:

  ```
  Change the script to aggregate the amount of airplanes per country. Keep the existing SAMPLE_STATES fallback from Task 1.

  Example output:
  United States - 123
  Luxembourg - 12
  Finland - 1234
  ```

- GitHub Copilot will suggest the following PowerShell script:

  ```powershell
  # Fallback sample data when OpenSky API returns 401
  $SAMPLE_STATES = @(
      @("abc123", "N12345 ", "US", 1717200000, 1717200000, -87.6298, 41.8781, 10000, $false, 250, 45, $null, $null, $null, "1234", $false, 0),
      @("def456", "BA0117 ", "GB", 1717200000, 1717200000, -0.4543, 51.4775, 11000, $false, 270, 90, $null, $null, $null, "5600", $false, 0),
      @("ghi789", "LH0400 ", "DE", 1717200000, 1717200000, 8.5622, 50.0379, 9000, $false, 220, 180, $null, $null, $null, "3400", $false, 0),
      @("jkl012", "AF0001 ", "FR", 1717200000, 1717200000, 2.3522, 48.8566, 12000, $false, 300, 270, $null, $null, $null, "6700", $false, 0),
      @("mno345", "KL0601 ", "NL", 1717200000, 1717200000, 4.9041, 52.3676, 8000, $false, 200, 0, $null, $null, $null, "2100", $false, 0)
  )

  $url = "https://opensky-network.org/api/states/all"
  try {
      $response = Invoke-RestMethod -Uri $url -Method Get -ErrorAction Stop
      $states = $response.states
  } catch {
      Write-Warning "OpenSky API unavailable (likely 401). Using sample data."
      $states = $SAMPLE_STATES
  }

  $countryCounts = @{}
  foreach ($state in $states) {
      $countryCode = $state[2]
      if ($countryCode) {
          if ($countryCounts.ContainsKey($countryCode)) {
              $countryCounts[$countryCode] += 1
          } else {
              $countryCounts[$countryCode] = 1
          }
      }
  }

  foreach ($country in $countryCounts.Keys) {
      Write-Output "$country - $($countryCounts[$country])"
  }
  ```

- Copy the PowerShell script to a new file `get-airplanes-per-country.ps1` in the root of your repository.

- Open a terminal and run the script by executing the following command:

  ```bash
  pwsh get-airplanes-per-country.ps1
  ```

- The script should output the amount of airplanes per country in the airspace in the following format:

  ```
  United States - 3241
  Luxembourg - 31
  Finland - 48
  ...
  ```

</details>

<br/>

---

<br/>

## Task 3: Save Results to JSON

Parse the results of the aggregation to JSON and save it to a file using GitHub Copilot

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to parse the results of the aggregation to JSON and save it to a file:

  ```
  Parse the results of the aggregation to JSON and save it to a file named airplanes-per-country.json
  ```

</details>


<br/>

<details>
  <summary>Click to open Hint 2</summary>
  
- Make sure to run the script and check the output to see if the script outputs a JSON file with the amount of airplanes per country.

</details>

<br/>

<details>
  <summary>Click to open Hint 3</summary>

- In PowerShell, `ConvertTo-Json` converts a hashtable to JSON and `Out-File` writes it to disk. If Copilot doesn't use these automatically, prompt it:

  ```
  Use ConvertTo-Json to convert the country counts hashtable and save the result to airplanes-per-country.json
  ```

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

- Continue the conversation and ask to save results to JSON:

  ```
  Parse the results of the aggregation to JSON and save it to a file
  ```


- GitHub Copilot will suggest the following PowerShell script:

  ```powershell
  # Define the URL for the public flight data API
  $url = "https://opensky-network.org/api/states/all"

  try {
      # Fetch the flight data
      $response = Invoke-RestMethod -Uri $url -Method Get
      
      # Extract the 'states' array from the JSON response
      $states = $response.states
      
      # Initialize a hashtable to store the count of airplanes per country
      $countryAirplaneCount = @{}
      
      # Iterate over each state entry
      foreach ($state in $states) {
          # The country is the 2nd element in each state array
          $country = $state[2]
          
          if ($country) {
              if ($countryAirplaneCount.ContainsKey($country)) {
                  $countryAirplaneCount[$country]++
              } else {
                  $countryAirplaneCount[$country] = 1
              }
          }
      }
      
      # Convert the hashtable to JSON
      $jsonResult = $countryAirplaneCount | ConvertTo-Json
      
      # Define the output file path
      $outputFilePath = "airplanes_per_country.json"
      
      # Save the JSON to a file
      $jsonResult | Out-File -FilePath $outputFilePath -Encoding utf8
      
      Write-Output "Results saved to $outputFilePath"
      
  } catch {
      Write-Error "Error fetching flight data: $_"
  }
  ```

- Copy the PowerShell script to the already existing `get-airplanes-per-country.ps1` in the root of your repository.

- Open a terminal and run the script by executing the following command:

  ```bash
  pwsh get-airplanes-per-country.ps1
  ```

- The script should have saved the aggregated results to a file `airplanes_per_country.json` in the root of your repository.

- Open the JSON file to see the amount of airplanes per country in the airspace.

</details>

<br/>

## Task 4: Build a Visual Flight Tracker with Leaflet.js

The team wants a visual proof of concept — an HTML page that shows aircraft on a map. Your task is to use Agent Mode to generate a self-contained `flight_leaflet_demo.html` file that:

- Displays a Leaflet.js world map
- Has a country dropdown to filter aircraft by origin country
- Renders circle markers for each aircraft colored by whether the plane is on the ground (green) or airborne (blue)
- Includes a tooltip on each marker showing callsign, country, altitude, and speed
- Uses embedded `SAMPLE_STATES` fallback data when the OpenSky API is unavailable (401)

<br/>

---

<br/>

**Hints**

<details>
  <summary>Click to open Hint 1</summary>

- Use Copilot Agent Mode with a detailed prompt describing all the requirements above. The more specific you are, the better the generated code.

</details>

<br/>

<details>
  <summary>Click to open Hint 2</summary>

- Include `SAMPLE_STATES` in the prompt: tell Copilot to embed fallback data for at least 5 countries so the demo works without any API key or credentials.

</details>

<br/>

---

<br/>

**Expert Solution**

<details>
  <summary>Click to open Expert Solution</summary>

- Use Copilot Agent Mode with this prompt:

  ```
  Create a self-contained flight_leaflet_demo.html file that:
  1. Uses Leaflet.js (CDN) to display a world map centered at [20, 0] zoom 2
  2. Has a country dropdown that filters visible aircraft by origin country
  3. Tries to fetch live data from https://opensky-network.org/api/states/all
     - If the fetch fails (e.g., 401), falls back to SAMPLE_STATES
  4. SAMPLE_STATES must have at least 5 entries covering different countries (US, GB, DE, FR, NL)
     Each entry follows the OpenSky format: [icao24, callsign, origin_country, ..., longitude, latitude, ..., on_ground, velocity, ...]
  5. Renders a circleMarker for each aircraft:
     - Blue if airborne (on_ground == false)
     - Green if on ground (on_ground == true)
  6. Tooltip shows: callsign, country, altitude (meters), speed (m/s)
  7. The file must work by opening it directly in a browser with no server needed
  ```

- Open the generated `flight_leaflet_demo.html` in your browser. You should see a map with colored markers. The country dropdown filters the markers.

</details>

<br/>

---

<br/>

## Task 5 (Bonus): Authenticated OpenSky Requests

The sample data is useful for demos, but to get real live data you need to authenticate with OpenSky.

- Create a free account at [https://opensky-network.org/](https://opensky-network.org/)
- Use Agent Mode to update your script to pass credentials via a Basic Auth header

<br/>

**Expert Solution**

<details>
  <summary>Click to open Expert Solution</summary>

  ```powershell
  # Basic auth — replace with your OpenSky credentials
  $username = "your_username"
  $password = "your_password"
  $base64Auth = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("$username`:$password"))

  $url = "https://opensky-network.org/api/states/all"
  $headers = @{ Authorization = "Basic $base64Auth" }

  $response = Invoke-RestMethod -Uri $url -Method Get -Headers $headers
  Write-Output "Total airplanes: $($response.states.Count)"
  ```

  > [!NOTE]
  > Authenticated requests allow up to 400 API calls per day on a free account. Anonymous requests are no longer supported.

</details>

<br/>

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;

---

➡️ Continue to [Lab 4.3 • Copilot CLI](../Lab%204.3%20-%20Copilot%20CLI/README.md)
