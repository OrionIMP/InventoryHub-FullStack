async function loadInventory() {
    const statusElement = document.getElementById('status');
    
    try {
        // PERFORMANCE OPTIMIZATION: Using async/await for non-blocking UI
        const response = await fetch('http://localhost:5123/api/inventory');
        
        if (!response.ok) throw new Error("Network response was not ok");
        
        const data = await response.json(); // Parsing the JSON structure
        displayProducts(data);
        statusElement.innerText = "Inventory synchronized.";
    } catch (error) {
        // DEBUGGING: Catching integration errors
        console.error("Integration Error:", error);
        statusElement.innerText = "Connection to Back-end failed.";
    }
}

function displayProducts(products) {
    const list = document.getElementById('inventory-list');
    list.innerHTML = products.map(p => `
        <li>${p.name} - ${p.category} ($${p.price}) | Stock: ${p.stock}</li>
    `).join('');
}
