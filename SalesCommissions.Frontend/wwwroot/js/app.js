const API_URL = 'https://localhost:7202/api/commissions/calculate';

// Theme Logic
const themeToggle = document.getElementById('themeToggle');
const htmlElement = document.documentElement;
const sunIcon = document.getElementById('sunIcon');
const moonIcon = document.getElementById('moonIcon');

// Load saved theme
const savedTheme = localStorage.getItem('theme') || 'light';
htmlElement.setAttribute('data-theme', savedTheme);
updateThemeIcons(savedTheme);

themeToggle.addEventListener('click', () => {
    const currentTheme = htmlElement.getAttribute('data-theme');
    const newTheme = currentTheme === 'light' ? 'dark' : 'light';
    
    htmlElement.setAttribute('data-theme', newTheme);
    localStorage.setItem('theme', newTheme);
    updateThemeIcons(newTheme);
});

function updateThemeIcons(theme) {
    if (theme === 'dark') {
        sunIcon.style.display = 'none';
        moonIcon.style.display = 'block';
    } else {
        sunIcon.style.display = 'block';
        moonIcon.style.display = 'none';
    }
}

// Calculation Logic
const calculateBtn = document.getElementById('calculateBtn');
const btnText = document.getElementById('btnText');
const spinner = document.getElementById('spinner');
const resultCard = document.getElementById('resultCard');
const errorDiv = document.getElementById('error');
const errorMessage = document.getElementById('errorMessage');

calculateBtn.addEventListener('click', async () => {
    const country = document.getElementById('country').value;
    const totalSalesInput = document.getElementById('totalSales').value;
    const discountsInput = document.getElementById('discounts').value;
    
    const totalSales = parseFloat(totalSalesInput);
    const discounts = parseFloat(discountsInput);

    // Reset UI
    hideError();
    resultCard.style.opacity = '0';
    resultCard.style.pointerEvents = 'none';

    // Validation
    if (!country || totalSalesInput === '' || discountsInput === '') {
        showError('Por favor, complete todos los campos mandatorios.');
        return;
    }

    if (isNaN(totalSales) || isNaN(discounts) || totalSales < 0 || discounts < 0) {
        showError('Por favor, ingrese valores numéricos válidos y positivos.');
        return;
    }

    if (discounts > totalSales) {
        showError('El monto de descuentos no puede exceder las ventas brutas.');
        return;
    }

    // Start loading
    setLoading(true);

    try {
        const response = await fetch(API_URL, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ country, totalSales, discounts })
        });

        const data = await response.json();

        if (!response.ok) {
            showError(data.message || 'Ocurrió un error al procesar el cálculo.');
            setLoading(false);
            return;
        }

        // Update Results
        document.getElementById('resCountry').textContent = data.country;
        document.getElementById('resNetSales').textContent = `$${data.netSales.toLocaleString(undefined, {minimumFractionDigits: 2, maximumFractionDigits: 2})}`;
        document.getElementById('resRate').textContent = `${(data.commissionRate * 100).toFixed(0)}%`;
        document.getElementById('resAmount').textContent = `$${data.commissionAmount.toLocaleString(undefined, {minimumFractionDigits: 2, maximumFractionDigits: 2})}`;
        
        // Show Results with animation
        resultCard.style.opacity = '1';
        resultCard.style.pointerEvents = 'auto';

    } catch (error) {
        showError('Error de conexión. Asegúrese de que el servicio API esté activo.');
    } finally {
        setLoading(false);
    }
});

function setLoading(isLoading) {
    if (isLoading) {
        btnText.style.display = 'none';
        spinner.style.display = 'block';
        calculateBtn.disabled = true;
    } else {
        btnText.style.display = 'block';
        spinner.style.display = 'none';
        calculateBtn.disabled = false;
    }
}

function showError(message) {
    errorMessage.textContent = message;
    errorDiv.style.display = 'flex';
}

function hideError() {
    errorDiv.style.display = 'none';
}