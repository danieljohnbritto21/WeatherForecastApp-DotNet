async function loadData() {
    const city = document.getElementById("cityInput").value;
    const date = document.getElementById("dateInput").value;
    const container = document.getElementById("container");

    if (!city || !date) {
        container.innerHTML = "<p>Please enter city & date</p>";
        return;
    }

    container.innerHTML = "<p>Loading...</p>";

    try {
        const res = await fetch(`/weatherforecast?city=${city}&date=${date}`);
        
        if (!res.ok) {
            throw new Error("Error");
        }

        const data = await res.json();

        if (data.length === 0) {
            container.innerHTML = "<p>No forecast available for this date ❌</p>";
            return;
        }

        let html = "";

        data.forEach(item => {
            html += `
                <div class="card">
                    <div>${item.date}</div>
                    <h2>${item.temperatureC}°C</h2>
                    <p>${item.description}</p>
                </div>
            `;
        });

        container.innerHTML = html;

    } catch (err) {
        console.error(err);
        container.innerHTML = "<p>City not found ❌</p>";
    }
}