/**
 * Auth.js - Stable Implementation
 */
const API_BASE_URL = "https://localhost:7072/api";

// --- 1. LOGIN FUNCTION ---
async function handleLogin(event) {
    event.preventDefault(); 
    const emailEl = document.getElementById('email');
    const passwordEl = document.getElementById('password');

    // "Object is possibly null" error එක නැති කිරීමට checks යෙදීම
    if (emailEl instanceof HTMLInputElement && passwordEl instanceof HTMLInputElement) {
        try {
            const response = await fetch(`${API_BASE_URL}/Auth/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email: emailEl.value, password: passwordEl.value })
            });
            const data = await response.json();
            if (response.ok) {
                localStorage.setItem('adminToken', data.token);
                localStorage.setItem('userEmail', data.email);
                alert("Login Successful!");
                window.location.href = 'dashboard.html';
            } else {
                alert("Login Failed: " + (data.message || "Invalid Credentials"));
            }
        } catch (error) {
            console.error("Login Error:", error);
        }
    }
}

// --- 2. AUTHENTICATION CHECK ---
function checkAuth() {
    const token = localStorage.getItem('adminToken');
    if (!token) {
        window.location.href = 'login.html';
        return;
    }
    const email = localStorage.getItem('userEmail');
    const userWelcome = document.getElementById('userWelcome');
    if (userWelcome) userWelcome.innerText = `Welcome, ${email}`;
}

// --- 3. DASHBOARD STATS ---
async function loadDashboardStats() {
    const currentUserEmail = localStorage.getItem('userEmail');
    try {
        const response = await fetch(`${API_BASE_URL}/Events`);
        if (response.ok) {
            const events = await response.json();
            // Filter by creator
            const myEvents = events.filter(e => (e.createdBy || e.CreatedBy) === currentUserEmail);
            const el = document.getElementById('countEvents');
            if (el) el.innerText = myEvents.length.toString();
        }
    } catch (err) { console.error("Stats Error:", err); }
}

// --- 4. LOAD EVENT TABLE ---
async function loadEventsTable() {
    const tableBody = document.getElementById('event-table-body');
    const currentUserEmail = localStorage.getItem('userEmail');
    if (!tableBody) return;

    try {
        const response = await fetch(`${API_BASE_URL}/Events`);
        const allEvents = await response.json();
        const myEvents = allEvents.filter(e => (e.createdBy || e.CreatedBy) === currentUserEmail);

        tableBody.innerHTML = ""; 
        if (myEvents.length === 0) {
            tableBody.innerHTML = "<tr><td colspan='6' class='text-center'>No events found.</td></tr>";
            return;
        }

        myEvents.forEach(event => {
            const id = event.id || event.Id;
            const name = event.name || event.Name || 'N/A';
            const date = event.date || event.Date;
            const location = event.location || event.Location || 'N/A';
            const visibility = event.visibility || event.Visibility || 'Private';

            tableBody.innerHTML += `
                <tr>
                    <td>${id}</td>
                    <td class="fw-bold">${name}</td>
                    <td>${new Date(date).toLocaleDateString()}</td>
                    <td>${location}</td>
                    <td><span class="badge ${visibility === 'Public' ? 'bg-success' : 'bg-secondary'}">${visibility}</span></td>
                    <td>
                        <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditModal(${id})"><i class="fas fa-edit"></i></button>
                        <button class="btn btn-sm btn-outline-danger" onclick="deleteEvent(${id})"><i class="fas fa-trash"></i></button>
                    </td>
                </tr>`;
        });
    } catch (error) { console.error("Table Error:", error); }
}

// --- 5. SAVE EVENT (CREATE/UPDATE) ---
const eventForm = document.getElementById('eventForm');
if (eventForm) {
    eventForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        
        const idEl = document.getElementById('eventId');
        const nameEl = document.getElementById('eventName');
        const dateEl = document.getElementById('eventDate');
        const locEl = document.getElementById('eventLocation');
        const visEl = document.getElementById('eventVisibility');

        if (nameEl instanceof HTMLInputElement && dateEl instanceof HTMLInputElement && 
            locEl instanceof HTMLInputElement && visEl instanceof HTMLSelectElement) {
            
            const idValue = idEl instanceof HTMLInputElement ? idEl.value : "";
            const userEmail = localStorage.getItem('userEmail');

            const eventData = {
                name: nameEl.value,
                date: dateEl.value,
                location: locEl.value,
                visibility: visEl.value,
                createdBy: userEmail
            };

            const isEdit = idValue !== "";
            if (isEdit) eventData.id = parseInt(idValue);

            try {
                const res = await fetch(isEdit ? `${API_BASE_URL}/Events/${idValue}` : `${API_BASE_URL}/Events`, {
                    method: isEdit ? 'PUT' : 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(eventData)
                });
                if (res.ok) {
                    alert("Success!");
                    location.reload();
                }
            } catch (err) { console.error("Save Error:", err); }
        }
    });
}

// --- 6. OTHERS ---
function openAddModal() {
    const form = document.getElementById('eventForm');
    if (form instanceof HTMLFormElement) form.reset();
    const idEl = document.getElementById('eventId');
    if (idEl instanceof HTMLInputElement) idEl.value = "";
    document.getElementById('modalTitle').innerText = "Add New Event";
    // @ts-ignore
    new bootstrap.Modal(document.getElementById('eventModal')).show();
}

function handleLogout() {
    localStorage.clear();
    window.location.href = 'login.html';
} 