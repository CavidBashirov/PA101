"use strict"

async function getCategories() {
    const url = 'https://localhost:7102/api/Category/GetAll'; // Replace with your actual port
   
    try {
        const response = await fetch(url);

        // Check if the request was successful (status 200-299)
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const data = await response.json(); // Parse the JSON data
        console.log(data); // This will show your list of products/DTOs
        
    } catch (error) {
        console.error('There was an error fetching the data:', error);
    }
}


await getCategories();



