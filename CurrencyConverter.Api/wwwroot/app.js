const API_URL = "http://localhost:5101/api";

const fromSelect = document.getElementById("fromCurrency");
const toSelect = document.getElementById("toCurrency");
const amountInput = document.getElementById("amount");
const resultDiv = document.getElementById("result");
const convertBtn = document.getElementById("convertBtn");

// Load currencies on page load
document.addEventListener("DOMContentLoaded", loadCurrencies);

async function loadCurrencies() {
    try {
        const response = await fetch(`${API_URL}/currencies`);
        const currencies = await response.json();

        currencies.forEach(c => {
            if (c.isActive) {
                fromSelect.add(new Option(c.code, c.code));
                toSelect.add(new Option(c.code, c.code));
            }
        });
    } catch (error) {
        resultDiv.textContent = "Error loading currencies";
    }
}

convertBtn.addEventListener("click", async () => {
    const from = fromSelect.value;
    const to = toSelect.value;
    const amount = amountInput.value;

    if (!from || !to || amount <= 0) {
        resultDiv.textContent = "Please fill all fields correctly.";
        return;
    }

    try {
        const response = await fetch(
            `${API_URL}/converter?from=${from}&to=${to}&amount=${amount}`
        );

        if (!response.ok) {
            const error = await response.text();
            resultDiv.textContent = error;
            return;
        }

        const data = await response.json();

        resultDiv.textContent =
            `${data.originalAmount} ${data.from} = ${data.convertedAmount} ${data.to}`;
    } catch (error) {
        resultDiv.textContent = "Conversion failed.";
    }
});
