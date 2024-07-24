function Get-AirplanesInAirspace {
    # Define the API endpoint
    $url = "https://opensky-network.org/api/states/all"
    
    # Make a GET request to the API
    $response = Invoke-RestMethod -Uri $url -Method Get
    
    # Check if the request was successful
    if ($response) {
        # Extract the total number of airplanes
        $airplanes = $response.states
        $totalAirplanes = $airplanes.Count
        Write-Output "Total airplanes in the airspace: $totalAirplanes"
    } else {
        Write-Output "Failed to retrieve data from the API"
    }
}

# Call the function
Get-AirplanesInAirspace