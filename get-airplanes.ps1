function Get-AirplanesPerCountry {
    # Define the API endpoint
    $url = "https://opensky-network.org/api/states/all"
    
    # Make a GET request to the API
    $response = Invoke-RestMethod -Uri $url -Method Get
    
    # Check if the request was successful
    if ($response) {
        # Initialize a hashtable to store the count of airplanes per country
        $countryCounts = @{}
        
        # Extract the country information for each airplane
        foreach ($state in $response.states) {
            $country = $state[2]  # The country is at index 2 in the state array
            
            if ($countryCounts.ContainsKey($country)) {
                $countryCounts[$country] += 1
            } else {
                $countryCounts[$country] = 1
            }
        }
        
        # Convert the hashtable to JSON
        $json = $countryCounts | ConvertTo-Json
        
        # Save the JSON to a file
        $json | Out-File -FilePath "airplanes_per_country.json"
        
        Write-Output "Aggregated results saved to airplanes_per_country.json"
    } else {
        Write-Output "Failed to retrieve data from the API"
    }
  }

  # Call the function
  Get-AirplanesPerCountry