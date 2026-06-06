// Finance Billing Analytics Client Script

document.addEventListener('DOMContentLoaded', () => {
    // 1. Fetch and store JWT token on page load if authenticated
    initializeJwtToken();

    // 2. Setup Live Invoice Search
    const searchInput = document.getElementById('invoiceSearch');
    if (searchInput) {
        searchInput.addEventListener('keyup', (e) => {
            const query = e.target.value.toLowerCase();
            const rows = document.querySelectorAll('#invoiceTable tbody tr');
            rows.forEach(row => {
                const text = row.innerText.toLowerCase();
                row.style.display = text.includes(query) ? '' : 'none';
            });
        });
    }

});

// Helper: Fetch JWT token from cookie authenticated endpoint
async function initializeJwtToken() {
    const token = sessionStorage.getItem('jwtToken');
    if (!token) {
        await fetchTokenFromServer();
    }
}

async function fetchTokenFromServer() {
    try {
        const res = await fetch('/api/auth/token');
        if (res.ok) {
            const data = await res.json();
            if (data.token) {
                sessionStorage.setItem('jwtToken', data.token);
                console.log('JWT Token successfully initialized for API calls.');
                return data.token;
            }
        }
    } catch (e) {
        console.error('Error fetching JWT token from server:', e);
    }
    return null;
}
