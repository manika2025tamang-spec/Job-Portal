// Display Welcome Message
function displayWelcomeMessage() {
    const user = JSON.parse(localStorage.getItem("currentUser"));
    if (!user) window.location.href = "login.html";
    document.getElementById("welcomeMessage").innerText = `Welcome, ${user.username}!`;
}

// ===== Transaction Chart =====
function renderTransactionChart() {
    const user = JSON.parse(localStorage.getItem("currentUser"));
    if (!user || user.transactions.length === 0) return;

    const ctx = document.getElementById("transactionChart").getContext("2d");
    const labels = user.transactions.map(tx => tx.date);
    const data = user.transactions.map(tx => tx.amount);

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Transaction Amount',
                data: data,
                backgroundColor: '#0055a5'
            }]
        },
        options: {
            responsive: true,
            scales: {
                y: { beginAtZero: true }
            }
        }
    });
}

// ===== Investment Chart =====
function renderInvestmentChart() {
    const ctx = document.getElementById("investmentChart").getContext("2d");
    const years = [1,2,3,4,5];
    const principal = 1000;
    const rate = 0.05;
    const values = years.map(y => principal * Math.pow(1+rate, y));

    new Chart(ctx, {
        type: 'line',
        data: {
            labels: years.map(y => `Year ${y}`),
            datasets: [{
                label: 'Investment Growth',
                data: values,
                borderColor: '#28a745',
                fill: false,
                tension: 0.3
            }]
        },
        options: {
            responsive: true,
            scales: { y: { beginAtZero: true } }
        }
    });
}

// Call charts on dashboard
document.addEventListener("DOMContentLoaded", () => {
    if (document.getElementById("welcomeMessage")) {
        displayWelcomeMessage();
        renderTransactionChart();
        renderInvestmentChart();
    }
});



