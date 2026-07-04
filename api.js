// ══════════════════════════════════════════════════════════════
//  api.js — Live API connector
//  Calls the ASP.NET backend which reads/writes SQL Server.
//  Falls back to in-memory DB[] if backend is not running.
// ══════════════════════════════════════════════════════════════

'use strict';

const API_BASE = 'http://localhost:5000/api';
let   API_LIVE = true;   // set true after first successful ping

// ── Ping the backend on load ───────────────────────────────────
async function pingBackend() {
    try {
        const r = await fetch(`${API_BASE}/stations?search=`, { signal: AbortSignal.timeout(2000) });
        if (r.ok) {
            API_LIVE = true;
            document.getElementById('dbStatus').title   = 'Connected to SQL Server';
            document.getElementById('dbStatus').innerHTML =
                '<span class="db-dot" style="background:var(--green)"></span><span class="db-text">SQL Server ✓</span>';
            console.log('✅ Backend API online — using live SQL Server data');
        }
    } catch {
        API_LIVE = false;
        document.getElementById('dbStatus').title   = 'Backend offline — using demo data';
        document.getElementById('dbStatus').innerHTML =
            '<span class="db-dot" style="background:var(--yellow)"></span><span class="db-text">Demo Mode</span>';
        console.warn('⚠️ Backend offline — using in-memory demo data');
    }
}

// ── Generic fetch helpers ──────────────────────────────────────
async function apiGet(endpoint, params = {}) {
    const qs  = new URLSearchParams(params).toString();
    const url = `${API_BASE}/${endpoint}${qs ? '?' + qs : ''}`;
    const res = await fetch(url);
    if (!res.ok) throw new Error(`API error ${res.status}`);
    const json = await res.json();
    return json.Data;
}

async function apiPost(endpoint, body) {
    const res = await fetch(`${API_BASE}/${endpoint}`, {
        method:  'POST',
        headers: { 'Content-Type': 'application/json' },
        body:    JSON.stringify(body)
    });
    return res.json();
}

async function apiPut(endpoint, id, body) {
    const res = await fetch(`${API_BASE}/${endpoint}/${id}`, {
        method:  'PUT',
        headers: { 'Content-Type': 'application/json' },
        body:    JSON.stringify(body)
    });
    return res.json();
}

async function apiDelete(endpoint, id) {
    const res = await fetch(`${API_BASE}/${endpoint}/${id}`, { method: 'DELETE' });
    return res.json();
}

// ── Live search: fires on input, debounced ─────────────────────
const debounceTimers = {};
function liveSearch(input, endpoint, renderFn) {
    clearTimeout(debounceTimers[endpoint]);
    debounceTimers[endpoint] = setTimeout(async () => {
        if (!API_LIVE) { filterTable(input, endpoint + '-table'); return; }
        try {
            const data = await apiGet(endpoint, { search: input.value });
            renderFn(data);
        } catch (e) {
            filterTable(input, endpoint + '-table');
        }
    }, 280);
}

// ── Dashboard stats from API ───────────────────────────────────
async function loadDashboardStats() {
    if (!API_LIVE) return;
    try {
        const stats = await apiGet('dashboard/stats');
        if (!stats) return;
        const el = (id, val) => { const e = document.getElementById(id); if (e) e.textContent = val; };
        el('stat-cases',     stats.TotalCases);
        el('stat-criminals', stats.TotalCriminals);
        el('stat-officers',  stats.TotalOfficers);
        el('stat-closed',    stats.ClosedCases);
    } catch { /* fallback to static */ }
}

// ── Override saveRecord to use API when live ───────────────────
async function saveRecordApi() {
    if (!API_LIVE) { saveRecord(); return; }

    const form = modalForms[currentTable];
    if (!form) return;

    const data = {};
    form.fields.forEach(f => {
        const el = document.getElementById(`field_${f.name}`);
        if (!el) return;
        let val = el.value.trim();
        if (f.type === 'number') val = parseFloat(val) || 0;
        if (el.tagName === 'SELECT' && (val === 'true' || val === 'false')) val = val === 'true';
        data[f.name] = val;
    });

    // map endpoint name
    const endpointMap = {
        cases:'cases', criminals:'criminals', victims:'victims', officers:'officers',
        witnesses:'witnesses', arrests:'arrests', bail:'bail', evidence:'evidence',
        vehicles:'vehicles', weapons:'weapons', stations:'stations',
        crimetypes:'crimetypes', wanted:'wanted'
    };
    const ep = endpointMap[currentTable];
    if (!ep) { saveRecord(); return; }

    try {
        let result;
        if (currentEditId) {
            result = await apiPut(ep, currentEditId, data);
        } else {
            result = await apiPost(ep, data);
        }
        if (result && result.Success) {
            showToast(currentEditId ? 'Record updated in SQL Server ✓' : 'Record saved to SQL Server ✓');
            closeModal();
            renderPage(getActivePage());
        } else {
            showToast('Server error: ' + (result?.Message || 'Unknown'), 'error');
        }
    } catch (e) {
        showToast('API error — falling back to demo mode', 'error');
        saveRecord();
    }
}

// ── Override deleteRecord to use API when live ─────────────────
async function deleteRecordApi(table, id) {
    if (!API_LIVE) { deleteRecord(table, id); return; }
    if (!confirm('Delete this record from SQL Server? This cannot be undone.')) return;

    const endpointMap = {
        cases:'cases', criminals:'criminals', victims:'victims', officers:'officers',
        witnesses:'witnesses', arrests:'arrests', bail:'bail', evidence:'evidence',
        vehicles:'vehicles', weapons:'weapons', stations:'stations',
        crimetypes:'crimetypes', wanted:'wanted'
    };
    const ep = endpointMap[table];
    if (!ep) { deleteRecord(table, id); return; }

    try {
        const result = await apiDelete(ep, id);
        if (result && result.Success) {
            showToast('Record deleted from SQL Server ✓', 'error');
            renderPage(getActivePage());
        } else {
            showToast('Delete failed: ' + (result?.Message || ''), 'error');
        }
    } catch {
        showToast('API error — falling back', 'error');
        deleteRecord(table, id);
    }
}

// ── Init on page load ──────────────────────────────────────────
window.addEventListener('DOMContentLoaded', () => {
    pingBackend().then(() => {
        if (API_LIVE) loadDashboardStats();
    });
});
