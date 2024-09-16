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
    
    # Print the results
    foreach ($country in $countryAirplaneCount.Keys) {
        Write-Output "$country - $($countryAirplaneCount[$country])"
    }
    
} catch {
    Write-Error "Error fetching flight data: $_"
}