# Lab 4.2 - Advanced Manufacturing ✈ Proof of Concepting with GitHub Copilot

You did it, you have successfully created automation for your application to validate the code, build the application, and deploy it to a (production) server. Your team is impressed with the progress you've made and the time you've saved by automating these tasks. To prepare for a future feature, your team lead has asked you to refine a user story from the backlog that describes reading flight data from a public API in order to enrich the application with additional information. You decide to use GitHub Copilot to help with Proof of Concepting that feature in order to show that it is feasible and to get a head start on the implementation.

## Estimated time to complete

- 20 min

## Learning objectives

- Use GitHub Copilot to help with Proof of Concepting a feature

- Use GitHub Copilot to generate scripts to achieve a functional goal

## Task 0: Aerial surveillance

In this Lab 4.2, you will use GitHub Copilot to help with Proof of Concepting. This Lab does not require Aerial surveillance. The 
previous Labs should have provided you with all the necessary information to understand the concepts and complete the tasks.

## Task 1

Create a script that reads public flight data and count the total amount of airplanes that are currently in the airspace using GitHub Copilot

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to use the Public OpenSky API to get the data of the airplanes in the airspace. GitHub Copilot understands the API and can generate a script that reads the data.

```
https://opensky-network.org/api/states/all
```

This API provides the current state vector for all aircraft in the airspace. The data is updated every 5 seconds. A state vector consists of the following parameters. With this information, you can calculate the distance between two aircrafts, the speed of an aircraft, the altitude of an aircraft, etc.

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

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 4.2 - Task 1 Video](../../Videos/Lab4.2-Task1-thumbnail.png)](../../Videos/Lab4.2-Task1.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and insert the following prompt:

  ```
  Create a script that reads the total amount of airplanes that are currently in the airspace.
  ```

- GitHub Copilot will suggest the following Python script:

  ```python
  import requests

  def get_flight_data():
      # URL for the public flight data API
      url = "https://opensky-network.org/api/states/all"
      
      try:
          response = requests.get(url)
          response.raise_for_status()  # Raise an error for bad status codes
          data = response.json()
          
          # Extract the 'states' list from the JSON response
          states = data.get('states', [])
          
          # The number of airplanes is the length of the 'states' list
          airplane_count = len(states)
          
          print(f"Total number of airplanes currently in the airspace: {airplane_count}")
          
      except requests.exceptions.RequestException as e:
          print(f"Error fetching flight data: {e}")

  if __name__ == "__main__":
      get_flight_data()
  ```

- I am not a Python developer, so I will ask GitHub Copilot to generate a PowerShell script instead.

- Ask GitHub Copilot a follow-up question to generate a PowerShell script:

  ```
  Create the same script in PowerShell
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
      
      # The number of airplanes is the length of the 'states' array
      $airplaneCount = $states.Count
      
      # Print the total number of airplanes
      Write-Output "Total number of airplanes currently in the airspace: $airplaneCount"
      
  } catch {
      Write-Error "Error fetching flight data: $_"
  }
  ```

- Copy the PowerShell script to a new file `get-airplanes.ps1` in the root of your repository.

- Open a terminal and run the script by executing the following command:

  ```bash
  pwsh get-airplanes.ps1
  ```

- The script should output the total amount of airplanes in the airspace.

  ```
  Total airplanes in the airspace: 11192
  ```

</details>

<br/>

---

<br/>

## Task 2

Adjust the script so that it aggregates per country the amount of airplanes that are currently in the airspace using GitHub Copilot

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to aggregate the amount of airplanes per country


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

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 4.2 - Task 2 Video](../../Videos/Lab4.2-Task2-thumbnail.png)](../../Videos/Lab4.2-Task2.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and continue the conversation with GitHub Copilot and ask to aggregate the amount of airplanes per country:

  ```
  Change the script to aggregate the amount of airplanes per country

  Example output:
  United States - 123
  Luxembourg - 12
  Finland - 1234
  ```

  // TODO Screenshot on copilot history button to open earlier conversations

- GitHub Copilot will suggest the following PowerShell script:

  ```powershell
  # Define the URL for the public flight data API
  $url = "https://opensky-network.org/api/states/all"

  try {
      # Fetch the flight data
      $response = Invoke-RestMethod -Uri $url -Method Get
      
      # Extract the 'states' array from the JSON response
      $states = $response.states
      
      # Initialize a hashtable to store the count of airplanes per country code
      $countryCounts = @{}
      
      # Iterate over each state entry
      foreach ($state in $states) {
          # The country code is the second element in each state array
          $countryCode = $state[2]
          
          if ($countryCode) {
              if ($countryCounts.ContainsKey($countryCode)) {
                  $countryCounts[$countryCode] += 1
              } else {
                  $countryCounts[$countryCode] = 1
              }
          }
      }
      
      # Print the aggregated results
      foreach ($country in $countryCounts.Keys) {
          Write-Output "$country - $($countryCounts[$country])"
      }
      
  } catch {
      Write-Error "Error fetching flight data: $_"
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

## Task 3

Parse the results of the aggregration to JSON and Save it to a file using GitHub Copilot

<br/>

---

<br/>

**Hints**

Below you can find hints that can help you to solve the task at hand.

<details>
  <summary>Click to open Hint 1</summary>

- Ask GitHub Copilot to parse the results of the aggregation to JSON and save it to a file

</details>


<br/>

<details>
  <summary>Click to open Hint 2</summary>
  
- Make sure to run the script and check the output to see if the script outputs a JSON file with the amount of airplanes per country.

</details>

<br/>

---

<br/>

**Expert solution**

Below you can find an expert solution to the task at hand.

<details>
  <summary>Click to open Expert Solution</summary>

<br/>

**Click the thumbnail below to watch the expert solution video:**

<div style="max-width: 400px;">

  [![Click to Watch Lab 4.2 - Task 3 Video](../../Videos/Lab4.2-Task3-thumbnail.png)](../../Videos/Lab4.2-Task3.mp4)

</div>

**Below is the step-by-step guide on how the expert would solve the task:**

- Open GitHub Copilot Chat and continue the conversation with GitHub Copilot and ask to parse the results of the aggregation to JSON and save it to a file:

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

## Optional - Bonus Tasks

> [!CAUTION]
> Please be aware that this challenge does not include guardrails or provided solutions. You are encouraged to navigate and solve the tasks independently, which will help enhance your problem-solving skills and deepen your understanding of the frameworks and technologies involved.

For if you have time left and full of curiosity, you can try these bonus tasks:

1. Create a script that reads the JSON file generated in the previous task and visualizes the data using a chart (e.g., bar chart) to show the number of airplanes per country. You can use a tool like PowerShell with the PSWriteHTML module or a Python script with matplotlib or plotly.
Automate Data Collection:

2. Set up a scheduled task to run the PowerShell script at regular intervals (e.g., every hour) to collect and store the data over time. This can help in analyzing trends and patterns in air traffic.
Enhance Data with Additional Information:

3. Extend the script to include additional information about each airplane, such as its altitude, speed, and heading. This data can be included in the JSON file and used for more detailed analysis or visualization.

4. Anything else you can think of that would be interesting to explore with the data collected from the API.

<br/>

### Congratulations you've made it to the end! &#9992;

#### And with that, you've now concluded this module. We hope you enjoyed it! &#x1F60A;
