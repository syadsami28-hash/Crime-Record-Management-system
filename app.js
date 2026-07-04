// ══════════════════════════════════════════════════════════════
//  APP.JS — Crime Record Management System
//  Full CRUD  ·  Charts  ·  Search  ·  Dark/Light Theme
// ══════════════════════════════════════════════════════════════

'use strict';

// ── helpers ──────────────────────────────────────────────────
const $ = id => document.getElementById(id);
const name_officer = id => { const o = DB.officers.find(x=>x.id===id); return o ? o.name : `Officer #${id}`; };
const name_criminal = id => { const c = DB.criminals.find(x=>x.id===id); return c ? c.name : `Criminal #${id}`; };
const name_station = id => { const s = DB.stations.find(x=>x.id===id); return s ? s.name : `Station #${id}`; };
const name_crime = id => { const c = DB.crimeTypes.find(x=>x.id===id); return c ? c.name : `Crime #${id}`; };
const fmt_rs = n => 'Rs ' + Number(n).toLocaleString('en-PK');
const fmt_date = s => s ? s.split('T')[0] : '—';
let nextId = () => Date.now();

// ── clock ─────────────────────────────────────────────────────
function startClock() {
  function tick() {
    const now = new Date();
    const el = $('clock');
    if (el) el.textContent = now.toLocaleTimeString('en-PK',{hour:'2-digit',minute:'2-digit',second:'2-digit'});
  }
  tick(); setInterval(tick, 1000);
}

// ── theme ─────────────────────────────────────────────────────
function toggleTheme() {
  const html = document.documentElement;
  const isDark = html.getAttribute('data-theme') === 'dark';
  html.setAttribute('data-theme', isDark ? 'light' : 'dark');
  $('theme-icon').textContent  = isDark ? '☾' : '☀';
  $('theme-label').textContent = isDark ? 'Dark Mode' : 'Light Mode';
  // re-render charts with new colours
  Object.values(chartInstances).forEach(c => { c.options.plugins.legend.labels.color = isDark ? '#5c6280':'#8890a8'; c.update(); });
}

// ── sidebar toggle ───────────────────────────────────────────
function toggleSidebar() {
  document.getElementById('sidebar').classList.toggle('collapsed');
}

// ── page navigation ───────────────────────────────────────────
const pageTitles = {
  dashboard:'Dashboard', cases:'Cases & FIR', arrests:'Arrests & Bail',
  evidence:'Evidence', criminals:'Criminals', victims:'Victims',
  witnesses:'Witnesses', officers:'Officers', wanted:'Most Wanted',
  vehicles:'Vehicles', weapons:'Weapons', stations:'Police Stations',
  crimetypes:'Crime Types'
};

function showPage(name, linkEl) {
  document.querySelectorAll('.page').forEach(p => p.classList.remove('active'));
  document.querySelectorAll('.nav-item').forEach(n => n.classList.remove('active'));
  const pg = $(`page-${name}`);
  if (pg) pg.classList.add('active');
  if (linkEl) linkEl.classList.add('active');
  $('page-title').textContent = pageTitles[name] || name;
  renderPage(name);
  return false;
}

function renderPage(name) {
  switch(name) {
    case 'dashboard':   renderDashboard(); break;
    case 'cases':       renderCases(); renderFIR(); break;
    case 'arrests':     renderArrests(); renderBail(); break;
    case 'evidence':    renderEvidence(); break;
    case 'criminals':   renderCriminals(); break;
    case 'victims':     renderVictims(); break;
    case 'witnesses':   renderWitnesses(); break;
    case 'officers':    renderOfficers(); break;
    case 'wanted':      renderWanted(); break;
    case 'vehicles':    renderVehicles(); break;
    case 'weapons':     renderWeapons(); break;
    case 'stations':    renderStations(); break;
    case 'crimetypes':  renderCrimeTypes(); break;
  }
}

// ── tab switching ─────────────────────────────────────────────
function switchTab(btn, page, tabId) {
  btn.closest('.page').querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
  btn.classList.add('active');
  btn.closest('.page').querySelectorAll('.tab-content').forEach(t => t.classList.remove('active'));
  $(tabId).classList.add('active');
}

// ── badge helpers ─────────────────────────────────────────────
function statusBadge(status) {
  const map = {
    'Open':               'badge-yellow',
    'Under Investigation':'badge-blue',
    'Closed':             'badge-green',
    'Dismissed':          'badge-gray',
    'In Custody':         'badge-red',
    'On Bail':            'badge-orange',
    'Released':           'badge-gray',
    'Escaped':            'badge-purple',
    'Active':             'badge-red',
    'Captured':           'badge-green',
    'Deceased':           'badge-gray',
    'Removed':            'badge-gray',
    'Stored':             'badge-blue',
    'Submitted to Court': 'badge-green',
    'Missing':            'badge-red',
    'Destroyed':          'badge-gray',
    'Recovered':          'badge-green',
    'Submitted':          'badge-blue',
    'Revoked':            'badge-red',
    'Expired':            'badge-gray',
  };
  const cls = map[status] || 'badge-gray';
  return `<span class="badge ${cls}">${status}</span>`;
}
function severityBadge(s) {
  const map = {Critical:'badge-red',High:'badge-orange',Medium:'badge-yellow',Low:'badge-green'};
  return `<span class="badge ${map[s]||'badge-gray'}">${s}</span>`;
}
function yesNo(v, reverse=false) {
  const yes = reverse ? 'badge-red' : 'badge-green';
  const no  = reverse ? 'badge-green' : 'badge-gray';
  return `<span class="badge ${v?yes:no}">${v?'Yes':'No'}</span>`;
}
function injuryBadge(s) {
  const map = {None:'badge-green',Minor:'badge-yellow',Serious:'badge-orange',Fatal:'badge-red'};
  return `<span class="badge ${map[s]||'badge-gray'}">${s}</span>`;
}
function credBadge(s) {
  const map = {High:'badge-green',Moderate:'badge-yellow',Low:'badge-red'};
  return `<span class="badge ${map[s]||'badge-gray'}">${s}</span>`;
}
function dangerBadge(s) {
  const map = {Extreme:'badge-red',High:'badge-orange',Medium:'badge-yellow',Low:'badge-green'};
  return `<span class="badge ${map[s]||'badge-gray'}">${s}</span>`;
}

// ── action buttons ────────────────────────────────────────────
function actionBtns(table, id) {
  return `<div style="display:flex;gap:6px">
    <button class="action-btn btn-edit" onclick="editRecord('${table}',${id})">✎ Edit</button>
    <button class="action-btn btn-del"  onclick="(typeof API_LIVE!=='undefined'&&API_LIVE)?deleteRecordApi('${table}',${id}):deleteRecord('${table}',${id})">✕ Del</button>
  </div>`;
}

// ═══════════════════════════════════════
//  RENDER FUNCTIONS
// ═══════════════════════════════════════

// ── Dashboard ─────────────────────────────────────────────────
let chartInstances = {};

function renderDashboard() {
  // stat updates
  $('stat-cases').textContent    = DB.cases.length;
  $('stat-criminals').textContent= DB.criminals.length;
  $('stat-officers').textContent = DB.officers.length;
  $('stat-closed').textContent   = DB.cases.filter(c=>c.status==='Closed').length;

  // wanted quick
  const wantedEl = $('wanted-quick');
  if (wantedEl) {
    const active = DB.wanted.filter(w=>w.status==='Active').slice(0,6);
    wantedEl.innerHTML = active.map(w => {
      const cr = DB.criminals.find(x=>x.id===w.criminalId);
      return `<div class="wanted-card-mini">
        <div class="wc-name">${cr?cr.name:'Unknown'}</div>
        <span class="wc-badge ${w.danger.toLowerCase()}">${w.danger}</span>
        <div class="wc-reward">${fmt_rs(w.reward)} reward</div>
        <div style="font-size:10px;color:var(--text3);margin-top:4px">Last: ${w.lastSeen}</div>
      </div>`;
    }).join('');
  }

  // Chart: case status
  buildChart('chartStatus', 'doughnut',
    ['Open','Under Investigation','Closed','Dismissed'],
    [DB.cases.filter(c=>c.status==='Open').length,
     DB.cases.filter(c=>c.status==='Under Investigation').length,
     DB.cases.filter(c=>c.status==='Closed').length,
     DB.cases.filter(c=>c.status==='Dismissed').length],
    ['#eab308','#3b82f6','#22c55e','#6b7280']
  );

  // Chart: severity
  const sevCounts = {Critical:0,High:0,Medium:0,Low:0};
  DB.crimeTypes.forEach(ct => sevCounts[ct.severity]++);
  buildChart('chartSeverity', 'pie',
    Object.keys(sevCounts), Object.values(sevCounts),
    ['#ef4444','#f97316','#eab308','#22c55e']
  );

  // Chart: province
  const prov = {};
  DB.stations.forEach(s => { prov[s.province] = (prov[s.province]||0)+1; });
  buildChart('chartProvince', 'bar',
    Object.keys(prov), Object.values(prov),
    ['#3b82f6','#a855f7','#22c55e','#eab308','#ef4444']
  );

  // Chart: monthly
  const months = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
  const monthly2023 = Array(12).fill(0);
  const monthly2024 = Array(12).fill(0);
  DB.cases.forEach(c => {
    const d = new Date(c.date);
    if (d.getFullYear()===2023) monthly2023[d.getMonth()]++;
    if (d.getFullYear()===2024) monthly2024[d.getMonth()]++;
  });
  buildLineChart('chartMonthly', months,
    [{label:'2023',data:monthly2023,color:'#ef4444'},{label:'2024',data:monthly2024,color:'#3b82f6'}]
  );
}

function buildChart(id, type, labels, data, colors) {
  if (chartInstances[id]) chartInstances[id].destroy();
  const ctx = $(id);
  if (!ctx) return;
  chartInstances[id] = new Chart(ctx, {
    type,
    data: {
      labels,
      datasets: [{
        data,
        backgroundColor: colors,
        borderColor: 'transparent',
        borderWidth: 0,
        hoverOffset: 6
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: { position:'bottom', labels:{ color:'var(--text2)', font:{size:11, family:'DM Mono'}, padding:16, usePointStyle:true, pointStyleWidth:8 } }
      },
      scales: type==='bar' ? {
        x:{ grid:{color:'rgba(255,255,255,0.04)'}, ticks:{color:'var(--text3)',font:{size:11}} },
        y:{ grid:{color:'rgba(255,255,255,0.04)'}, ticks:{color:'var(--text3)',font:{size:11}} }
      } : {}
    }
  });
}

function buildLineChart(id, labels, datasets) {
  if (chartInstances[id]) chartInstances[id].destroy();
  const ctx = $(id);
  if (!ctx) return;
  chartInstances[id] = new Chart(ctx, {
    type:'line',
    data: {
      labels,
      datasets: datasets.map(d => ({
        label: d.label,
        data: d.data,
        borderColor: d.color,
        backgroundColor: d.color + '18',
        fill: true,
        tension: 0.4,
        pointRadius: 4,
        pointHoverRadius: 6
      }))
    },
    options: {
      responsive:true, maintainAspectRatio:false,
      plugins:{ legend:{ labels:{ color:'var(--text2)', font:{size:11,family:'DM Mono'}, usePointStyle:true } } },
      scales:{
        x:{ grid:{color:'rgba(255,255,255,0.04)'}, ticks:{color:'var(--text3)',font:{size:11}} },
        y:{ grid:{color:'rgba(255,255,255,0.04)'}, ticks:{color:'var(--text3)',font:{size:11}}, beginAtZero:true }
      }
    }
  });
}

// ── Cases ─────────────────────────────────────────────────────
function renderCases() {
  const tb = $('cases-tbody');
  if (!tb) return;
  tb.innerHTML = DB.cases.map(c => `<tr>
    <td class="mono">${c.num}</td>
    <td>${name_crime(c.crimeType)}</td>
    <td>${name_station(c.stationId)}</td>
    <td title="${c.location}">${c.location.substring(0,30)}${c.location.length>30?'…':''}</td>
    <td class="mono">${fmt_date(c.date)}</td>
    <td>${statusBadge(c.status)}</td>
    <td>${actionBtns('cases',c.id)}</td>
  </tr>`).join('');
}

// ── FIR data (static for demo) ────────────────────────────────
const firData = [
  {id:1,num:'FIR-LHR-2023-001',caseId:1, complainant:'Muhammad Salman Khan',  filed:'2023-01-16',approved:true},
  {id:2,num:'FIR-KHI-2023-001',caseId:2, complainant:'Zubaida Sultana Mirza', filed:'2023-02-21',approved:true},
  {id:3,num:'FIR-RWP-2023-001',caseId:3, complainant:'Hina Rashid Bajwa',     filed:'2023-03-11',approved:true},
  {id:4,num:'FIR-PSH-2023-001',caseId:4, complainant:'Farooq Ahmed Siddiqui', filed:'2023-04-06',approved:true},
  {id:5,num:'FIR-FSD-2023-001',caseId:5, complainant:'Amina Bibi Akhtar',     filed:'2023-05-13',approved:true},
  {id:6,num:'FIR-LHR-2023-002',caseId:6, complainant:'Sadia Noor Chaudhry',   filed:'2023-06-19',approved:true},
  {id:7,num:'FIR-QTA-2023-001',caseId:7, complainant:'Parveen Akhtar Syed',   filed:'2023-07-23',approved:true},
  {id:8,num:'FIR-LHR-2023-003',caseId:8, complainant:'Aneela Zafar Bokhari',  filed:'2023-08-31',approved:true},
  {id:9,num:'FIR-HYD-2023-001',caseId:9, complainant:'Shaukat Ali Leghari',   filed:'2023-09-15',approved:true},
  {id:10,num:'FIR-ISB-2023-001',caseId:10,complainant:'Nasreen Fatima Shah',  filed:'2023-10-02',approved:true},
  {id:11,num:'FIR-LHR-2023-004',caseId:11,complainant:'Iqbal Hussain Tiwana', filed:'2023-11-06',approved:true},
  {id:12,num:'FIR-KHI-2023-002',caseId:12,complainant:'Nasreen Fatima Shah',  filed:'2023-11-21',approved:true},
  {id:13,num:'FIR-LHR-2024-001',caseId:13,complainant:'Kashif Mehmood Warraich',filed:'2024-01-09',approved:true},
  {id:14,num:'FIR-ISB-2024-001',caseId:14,complainant:'Nasreen Fatima Shah',  filed:'2024-02-15',approved:true},
  {id:15,num:'FIR-PSH-2024-001',caseId:15,complainant:'Ghulam Rasool Jatt',   filed:'2024-03-02',approved:true},
];

function renderFIR() {
  const tb = $('fir-tbody');
  if (!tb) return;
  tb.innerHTML = firData.map(f => `<tr>
    <td class="mono">${f.num}</td>
    <td class="mono">CASE-#${f.caseId}</td>
    <td>${f.complainant}</td>
    <td class="mono">${fmt_date(f.filed)}</td>
    <td>${yesNo(f.approved)}</td>
    <td>${actionBtns('fir',f.id)}</td>
  </tr>`).join('');
}

// ── Arrests ───────────────────────────────────────────────────
function renderArrests() {
  const tb = $('arrests-tbody');
  if (!tb) return;
  tb.innerHTML = DB.arrests.map(a => `<tr>
    <td class="mono">#${a.id}</td>
    <td>${name_criminal(a.criminalId)}</td>
    <td class="mono">CASE-#${a.caseId}</td>
    <td>${name_officer(a.officerId)}</td>
    <td class="mono">${fmt_date(a.date)}</td>
    <td>${statusBadge(a.custody)}</td>
    <td>${a.jail||'—'}</td>
    <td>${actionBtns('arrests',a.id)}</td>
  </tr>`).join('');
}

function renderBail() {
  const tb = $('bail-tbody');
  if (!tb) return;
  tb.innerHTML = DB.bail.map(b => `<tr>
    <td class="mono">#${b.id}</td>
    <td class="mono">Arrest #${b.arrestId}</td>
    <td class="mono">${fmt_rs(b.amount)}</td>
    <td>${b.court}</td>
    <td>${b.judge}</td>
    <td class="mono">${fmt_date(b.expiry)}</td>
    <td>${statusBadge(b.status)}</td>
    <td>${actionBtns('bail',b.id)}</td>
  </tr>`).join('');
}

// ── Evidence ──────────────────────────────────────────────────
function renderEvidence() {
  const tb = $('evidence-tbody');
  if (!tb) return;
  tb.innerHTML = DB.evidence.map(e => `<tr>
    <td class="mono">#${e.id}</td>
    <td class="mono">CASE-#${e.caseId}</td>
    <td><span class="badge badge-blue">${e.type}</span></td>
    <td title="${e.desc}">${e.desc.substring(0,40)}${e.desc.length>40?'…':''}</td>
    <td>${name_officer(e.officerId)}</td>
    <td class="mono">${fmt_date(e.date)}</td>
    <td>${statusBadge(e.status)}</td>
    <td>${actionBtns('evidence',e.id)}</td>
  </tr>`).join('');
}

// ── Criminals ─────────────────────────────────────────────────
function renderCriminals() {
  const tb = $('criminals-tbody');
  if (!tb) return;
  tb.innerHTML = DB.criminals.map(c => `<tr>
    <td class="mono">#${c.id}</td>
    <td style="font-weight:600;color:var(--text)">${c.name}</td>
    <td class="mono">${c.cnic}</td>
    <td>${c.gender==='M'?'Male':'Female'}</td>
    <td>${c.nationality}</td>
    <td class="mono">${c.blood||'—'}</td>
    <td class="mono">${fmt_date(c.dob)}</td>
    <td>${yesNo(c.wanted, true)}</td>
    <td>${actionBtns('criminals',c.id)}</td>
  </tr>`).join('');
}

// ── Victims ───────────────────────────────────────────────────
function renderVictims() {
  const tb = $('victims-tbody');
  if (!tb) return;
  tb.innerHTML = DB.victims.map(v => `<tr>
    <td class="mono">#${v.id}</td>
    <td style="font-weight:600;color:var(--text)">${v.name}</td>
    <td class="mono">${v.cnic||'—'}</td>
    <td>${v.gender==='M'?'Male':'Female'}</td>
    <td class="mono">${v.contact}</td>
    <td>${v.occ||'—'}</td>
    <td>${injuryBadge(v.injury)}</td>
    <td>${actionBtns('victims',v.id)}</td>
  </tr>`).join('');
}

// ── Witnesses ─────────────────────────────────────────────────
function renderWitnesses() {
  const tb = $('witnesses-tbody');
  if (!tb) return;
  tb.innerHTML = DB.witnesses.map(w => `<tr>
    <td class="mono">#${w.id}</td>
    <td style="font-weight:600;color:var(--text)">${w.name}</td>
    <td class="mono">${w.cnic||'ANON'}</td>
    <td class="mono">${w.contact}</td>
    <td>${w.relation||'—'}</td>
    <td>${yesNo(w.anon, true)}</td>
    <td>${yesNo(w.prot, true)}</td>
    <td>${credBadge(w.credibility)}</td>
    <td>${actionBtns('witnesses',w.id)}</td>
  </tr>`).join('');
}

// ── Officers ──────────────────────────────────────────────────
function renderOfficers() {
  const tb = $('officers-tbody');
  if (!tb) return;
  tb.innerHTML = DB.officers.map(o => `<tr>
    <td class="mono">${o.badge}</td>
    <td style="font-weight:600;color:var(--text)">${o.name}</td>
    <td><span class="badge badge-blue">${o.rank}</span></td>
    <td class="mono">${o.cnic}</td>
    <td class="mono">${o.contact}</td>
    <td>${name_station(o.stationId)}</td>
    <td class="mono">${fmt_date(o.joined)}</td>
    <td class="mono">${fmt_rs(o.salary)}</td>
    <td>${yesNo(o.active)}</td>
    <td>${actionBtns('officers',o.id)}</td>
  </tr>`).join('');
}

// ── Most Wanted ───────────────────────────────────────────────
function renderWanted() {
  // cards at top
  const cards = $('wanted-cards');
  if (cards) {
    const active = DB.wanted.filter(w=>w.status==='Active');
    cards.innerHTML = active.map(w => {
      const cr = DB.criminals.find(x=>x.id===w.criminalId);
      return `<div class="wanted-card-full">
        <div class="wcf-header">
          <span class="wcf-name">${cr?cr.name:'Unknown'}</span>
          ${dangerBadge(w.danger)}
        </div>
        <div class="wcf-location">📍 Last seen: ${w.lastSeen} &nbsp;·&nbsp; ${fmt_date(w.lastDate)}</div>
        <div class="wcf-reason">${w.reason}</div>
        <div class="wcf-reward">${fmt_rs(w.reward)} Reward</div>
      </div>`;
    }).join('');
  }
  // table
  const tb = $('wanted-tbody');
  if (!tb) return;
  tb.innerHTML = DB.wanted.map(w => {
    const cr = DB.criminals.find(x=>x.id===w.criminalId);
    return `<tr>
      <td class="mono">#${w.id}</td>
      <td style="font-weight:600;color:var(--text)">${cr?cr.name:'Unknown'}</td>
      <td>${dangerBadge(w.danger)}</td>
      <td class="mono">${fmt_rs(w.reward)}</td>
      <td>${w.lastSeen}</td>
      <td>${statusBadge(w.status)}</td>
      <td>${actionBtns('wanted',w.id)}</td>
    </tr>`;
  }).join('');
}

// ── Vehicles ──────────────────────────────────────────────────
function renderVehicles() {
  const tb = $('vehicles-tbody');
  if (!tb) return;
  tb.innerHTML = DB.vehicles.map(v => `<tr>
    <td class="mono">${v.reg}</td>
    <td>${v.type}</td>
    <td>${v.make}</td>
    <td>${v.model}</td>
    <td>
      <span style="display:inline-flex;align-items:center;gap:6px">
        <span style="width:12px;height:12px;border-radius:50%;background:${v.color.toLowerCase()};border:1px solid var(--border2);display:inline-block"></span>
        ${v.color}
      </span>
    </td>
    <td>${v.owner}</td>
    <td>${yesNo(v.stolen, true)}</td>
    <td>${actionBtns('vehicles',v.id)}</td>
  </tr>`).join('');
}

// ── Weapons ───────────────────────────────────────────────────
function renderWeapons() {
  const tb = $('weapons-tbody');
  if (!tb) return;
  tb.innerHTML = DB.weapons.map(w => `<tr>
    <td class="mono">#${w.id}</td>
    <td style="font-weight:600;color:var(--text)">${w.type}</td>
    <td>${w.make||'—'}</td>
    <td class="mono">${w.serial||'—'}</td>
    <td>${yesNo(w.licensed)}</td>
    <td>${statusBadge(w.recovery)}</td>
    <td>${w.storage||'—'}</td>
    <td>${actionBtns('weapons',w.id)}</td>
  </tr>`).join('');
}

// ── Stations ──────────────────────────────────────────────────
function renderStations() {
  const cards = $('stations-cards');
  if (cards) {
    cards.innerHTML = DB.stations.map(s => `<div class="station-card">
      <div class="station-name">${s.name}</div>
      <div class="station-city">📍 ${s.city}, ${s.district}</div>
      <div class="station-meta">
        <span>🏛 ${s.province}</span>
        <span>📞 ${s.contact}</span>
        <span>👤 ${s.incharge}</span>
        <span style="color:var(--text3);font-size:10px">Est. ${fmt_date(s.est)}</span>
      </div>
    </div>`).join('');
  }
  const tb = $('stations-tbody');
  if (!tb) return;
  tb.innerHTML = DB.stations.map(s => `<tr>
    <td class="mono">${s.code}</td>
    <td style="font-weight:600;color:var(--text)">${s.name}</td>
    <td>${s.city}</td>
    <td>${s.district}</td>
    <td>${s.province}</td>
    <td>${s.incharge}</td>
    <td class="mono">${s.contact}</td>
    <td>${actionBtns('stations',s.id)}</td>
  </tr>`).join('');
}

// ── Crime Types ───────────────────────────────────────────────
function renderCrimeTypes() {
  const tb = $('crimetypes-tbody');
  if (!tb) return;
  tb.innerHTML = DB.crimeTypes.map(c => `<tr>
    <td class="mono">#${c.id}</td>
    <td style="font-weight:600;color:var(--text)">${c.name}</td>
    <td>${severityBadge(c.severity)}</td>
    <td class="mono">${c.code}</td>
    <td class="mono">${c.maxYrs} yrs</td>
    <td>${yesNo(c.bailable)}</td>
    <td title="${c.desc}">${c.desc.substring(0,45)}${c.desc.length>45?'…':''}</td>
    <td>${actionBtns('crimetypes',c.id)}</td>
  </tr>`).join('');
}

// ═══════════════════════════════════════
//  SEARCH / FILTER
// ═══════════════════════════════════════
function filterTable(input, tableId) {
  const q = input.value.toLowerCase().trim();
  const rows = document.querySelectorAll(`#${tableId} tbody tr`);
  rows.forEach(row => {
    row.style.display = row.textContent.toLowerCase().includes(q) ? '' : 'none';
  });
}

function filterBySelect(sel, tableId, colIndex) {
  const val = sel.value.toLowerCase();
  const rows = document.querySelectorAll(`#${tableId} tbody tr`);
  rows.forEach(row => {
    const cell = row.cells[colIndex];
    if (!val || (cell && cell.textContent.toLowerCase().includes(val))) {
      row.style.display = '';
    } else {
      row.style.display = 'none';
    }
  });
}

// ═══════════════════════════════════════
//  CRUD — MODAL SYSTEM
// ═══════════════════════════════════════
let currentTable = '', currentEditId = null;

const modalForms = {
  cases: {
    title: 'Case',
    fields: [
      {name:'num',        label:'Case Number',   type:'text',     full:false, ph:'CASE-LHR-2024-001'},
      {name:'crimeType',  label:'Crime Type',    type:'select',   full:false, opts: ()=>DB.crimeTypes.map(c=>`<option value="${c.id}">${c.name}</option>`).join('')},
      {name:'stationId',  label:'Station',       type:'select',   full:false, opts: ()=>DB.stations.map(s=>`<option value="${s.id}">${s.name}</option>`).join('')},
      {name:'investigator',label:'Investigator', type:'select',   full:false, opts: ()=>DB.officers.map(o=>`<option value="${o.id}">${o.name}</option>`).join('')},
      {name:'date',       label:'Incident Date', type:'date',     full:false},
      {name:'status',     label:'Status',        type:'select',   full:false, opts:()=>'<option>Open</option><option>Under Investigation</option><option>Closed</option><option>Dismissed</option>'},
      {name:'location',   label:'Location',      type:'text',     full:true,  ph:'Street, City'},
      {name:'court',      label:'Court Case No', type:'text',     full:false, ph:'SC-LHR-2024-001'},
    ]
  },
  criminals: {
    title: 'Criminal',
    fields: [
      {name:'name',       label:'Full Name',     type:'text',     full:true,  ph:'Full Name'},
      {name:'cnic',       label:'CNIC',          type:'text',     full:false, ph:'XXXXXXXXXXXXX'},
      {name:'dob',        label:'Date of Birth', type:'date',     full:false},
      {name:'gender',     label:'Gender',        type:'select',   full:false, opts:()=>'<option value="M">Male</option><option value="F">Female</option>'},
      {name:'nationality',label:'Nationality',   type:'text',     full:false, ph:'Pakistani'},
      {name:'blood',      label:'Blood Group',   type:'text',     full:false, ph:'O+'},
      {name:'address',    label:'Address',       type:'text',     full:true,  ph:'Full address'},
      {name:'wanted',     label:'Is Wanted',     type:'select',   full:false, opts:()=>'<option value="false">No</option><option value="true">Yes</option>'},
    ]
  },
  victims: {
    title: 'Victim',
    fields: [
      {name:'name',       label:'Full Name',     type:'text',   full:true,  ph:'Full Name'},
      {name:'cnic',       label:'CNIC',          type:'text',   full:false, ph:'XXXXXXXXXXXXX'},
      {name:'dob',        label:'Date of Birth', type:'date',   full:false},
      {name:'gender',     label:'Gender',        type:'select', full:false, opts:()=>'<option value="M">Male</option><option value="F">Female</option>'},
      {name:'contact',    label:'Contact No',    type:'text',   full:false, ph:'0300-XXXXXXX'},
      {name:'occ',        label:'Occupation',    type:'text',   full:false, ph:'Engineer'},
      {name:'injury',     label:'Injury Status', type:'select', full:false, opts:()=>'<option>None</option><option>Minor</option><option>Serious</option><option>Fatal</option>'},
      {name:'address',    label:'Address',       type:'text',   full:true,  ph:'Full address'},
    ]
  },
  officers: {
    title: 'Officer',
    fields: [
      {name:'badge',      label:'Badge Number',  type:'text',   full:false, ph:'LHR-O-016'},
      {name:'name',       label:'Full Name',     type:'text',   full:false, ph:'Full Name'},
      {name:'rank',       label:'Rank',          type:'select', full:false, opts:()=>'<option>Constable</option><option>Head Constable</option><option>Sub-Inspector</option><option>Inspector</option><option>DSP</option><option>SP</option><option>SSP</option>'},
      {name:'cnic',       label:'CNIC',          type:'text',   full:false, ph:'XXXXXXXXXXXXX'},
      {name:'contact',    label:'Contact',       type:'text',   full:false, ph:'0300-XXXXXXX'},
      {name:'stationId',  label:'Station',       type:'select', full:false, opts:()=>DB.stations.map(s=>`<option value="${s.id}">${s.name}</option>`).join('')},
      {name:'joined',     label:'Joining Date',  type:'date',   full:false},
      {name:'gender',     label:'Gender',        type:'select', full:false, opts:()=>'<option value="M">Male</option><option value="F">Female</option>'},
      {name:'salary',     label:'Salary (Rs)',   type:'number', full:false, ph:'85000'},
    ]
  },
  witnesses: {
    title: 'Witness',
    fields: [
      {name:'name',       label:'Full Name',       type:'text',   full:true,  ph:'Full Name'},
      {name:'cnic',       label:'CNIC',            type:'text',   full:false, ph:'XXXXXXXXXXXXX'},
      {name:'contact',    label:'Contact',         type:'text',   full:false, ph:'0300-XXXXXXX'},
      {name:'relation',   label:'Relation to Case',type:'text',   full:false, ph:'Neighbour'},
      {name:'credibility',label:'Credibility',     type:'select', full:false, opts:()=>'<option>High</option><option>Moderate</option><option>Low</option>'},
      {name:'address',    label:'Address',         type:'text',   full:true,  ph:'Full address'},
    ]
  },
  arrests: {
    title: 'Arrest',
    fields: [
      {name:'criminalId', label:'Criminal',        type:'select', full:false, opts:()=>DB.criminals.map(c=>`<option value="${c.id}">${c.name}</option>`).join('')},
      {name:'caseId',     label:'Case',            type:'select', full:false, opts:()=>DB.cases.map(c=>`<option value="${c.id}">${c.num}</option>`).join('')},
      {name:'officerId',  label:'Arresting Officer',type:'select',full:false, opts:()=>DB.officers.map(o=>`<option value="${o.id}">${o.name}</option>`).join('')},
      {name:'date',       label:'Arrest Date',     type:'date',   full:false},
      {name:'custody',    label:'Custody Status',  type:'select', full:false, opts:()=>'<option>In Custody</option><option>Released</option><option>On Bail</option><option>Escaped</option>'},
      {name:'charge',     label:'Charge Section',  type:'text',   full:false, ph:'PPC-302/34'},
      {name:'location',   label:'Arrest Location', type:'text',   full:true,  ph:'Location'},
      {name:'jail',       label:'Jail Name',       type:'text',   full:true,  ph:'Camp Jail Lahore'},
    ]
  },
  bail: {
    title: 'Bail Order',
    fields: [
      {name:'arrestId',   label:'Arrest ID',       type:'number', full:false, ph:'1'},
      {name:'amount',     label:'Bail Amount (Rs)',type:'number', full:false, ph:'500000'},
      {name:'granted',    label:'Granted Date',    type:'date',   full:false},
      {name:'expiry',     label:'Expiry Date',     type:'date',   full:false},
      {name:'surety',     label:'Surety Name',     type:'text',   full:false, ph:'Full Name'},
      {name:'court',      label:'Court Name',      type:'text',   full:false, ph:'Sessions Court Lahore'},
      {name:'judge',      label:'Judge Name',      type:'text',   full:false, ph:'Justice ...'},
      {name:'status',     label:'Status',          type:'select', full:false, opts:()=>'<option>Active</option><option>Revoked</option><option>Expired</option>'},
    ]
  },
  evidence: {
    title: 'Evidence',
    fields: [
      {name:'caseId',     label:'Case',        type:'select', full:false, opts:()=>DB.cases.map(c=>`<option value="${c.id}">${c.num}</option>`).join('')},
      {name:'type',       label:'Type',        type:'select', full:false, opts:()=>'<option>Physical</option><option>Digital</option><option>Biological</option><option>Documentary</option><option>Testimonial</option>'},
      {name:'officerId',  label:'Collected By',type:'select', full:false, opts:()=>DB.officers.map(o=>`<option value="${o.id}">${o.name}</option>`).join('')},
      {name:'date',       label:'Collection Date',type:'date',full:false},
      {name:'storage',    label:'Storage Location',type:'text',full:false, ph:'PS Evidence Room'},
      {name:'status',     label:'Status',      type:'select', full:false, opts:()=>'<option>Stored</option><option>Submitted to Court</option><option>Destroyed</option><option>Missing</option>'},
      {name:'desc',       label:'Description', type:'textarea',full:true, ph:'Describe evidence...'},
    ]
  },
  vehicles: {
    title: 'Vehicle',
    fields: [
      {name:'reg',    label:'Registration No',  type:'text',   full:false, ph:'LHR-2024-0001'},
      {name:'type',   label:'Vehicle Type',     type:'select', full:false, opts:()=>'<option>Car</option><option>Motorcycle</option><option>Jeep</option><option>Truck</option><option>Rickshaw</option><option>Bus</option>'},
      {name:'make',   label:'Make',             type:'text',   full:false, ph:'Toyota'},
      {name:'model',  label:'Model',            type:'text',   full:false, ph:'Corolla'},
      {name:'color',  label:'Color',            type:'text',   full:false, ph:'White'},
      {name:'owner',  label:'Owner Name',       type:'text',   full:false, ph:'Owner Full Name'},
      {name:'stolen', label:'Is Stolen',        type:'select', full:false, opts:()=>'<option value="false">No</option><option value="true">Yes</option>'},
    ]
  },
  weapons: {
    title: 'Weapon',
    fields: [
      {name:'type',     label:'Weapon Type',    type:'text',   full:false, ph:'Pistol'},
      {name:'make',     label:'Make',           type:'text',   full:false, ph:'Beretta'},
      {name:'serial',   label:'Serial Number',  type:'text',   full:false, ph:'SER-XXX-001'},
      {name:'licensed', label:'Is Licensed',    type:'select', full:false, opts:()=>'<option value="false">No</option><option value="true">Yes</option>'},
      {name:'recovery', label:'Recovery Status',type:'select', full:false, opts:()=>'<option>Recovered</option><option>Missing</option><option>Submitted</option>'},
      {name:'storage',  label:'Storage Location',type:'text',  full:true,  ph:'PS Armory, City'},
      {name:'desc',     label:'Description',    type:'textarea',full:true, ph:'Describe weapon...'},
    ]
  },
  stations: {
    title: 'Police Station',
    fields: [
      {name:'code',     label:'Station Code',    type:'text',  full:false, ph:'LHR-004'},
      {name:'name',     label:'Station Name',    type:'text',  full:true,  ph:'Johar Town Police Station'},
      {name:'city',     label:'City',            type:'text',  full:false, ph:'Lahore'},
      {name:'district', label:'District',        type:'text',  full:false, ph:'Lahore'},
      {name:'province', label:'Province',        type:'select',full:false, opts:()=>'<option>Punjab</option><option>Sindh</option><option>KPK</option><option>Balochistan</option><option>ICT</option><option>GB</option>'},
      {name:'incharge', label:'Incharge Officer',type:'text',  full:false, ph:'SSP Full Name'},
      {name:'contact',  label:'Contact Number',  type:'text',  full:false, ph:'042-XXXXXXXX'},
      {name:'est',      label:'Established Date',type:'date',  full:false},
      {name:'address',  label:'Address',         type:'text',  full:true,  ph:'Full address'},
    ]
  },
  crimetypes: {
    title: 'Crime Type',
    fields: [
      {name:'name',     label:'Crime Name',     type:'text',   full:true,  ph:'Robbery'},
      {name:'severity', label:'Severity',       type:'select', full:false, opts:()=>'<option>Low</option><option>Medium</option><option>High</option><option>Critical</option>'},
      {name:'code',     label:'Penal Code',     type:'text',   full:false, ph:'PPC-XXX'},
      {name:'maxYrs',   label:'Max Sentence (Years)',type:'number',full:false,ph:'10'},
      {name:'bailable', label:'Is Bailable',   type:'select', full:false, opts:()=>'<option value="false">No</option><option value="true">Yes</option>'},
      {name:'desc',     label:'Description',   type:'textarea',full:true, ph:'Brief description...'},
    ]
  },
  wanted: {
    title: 'Most Wanted Entry',
    fields: [
      {name:'criminalId',label:'Criminal',      type:'select', full:true, opts:()=>DB.criminals.map(c=>`<option value="${c.id}">${c.name}</option>`).join('')},
      {name:'danger',    label:'Danger Level',  type:'select', full:false, opts:()=>'<option>Low</option><option>Medium</option><option>High</option><option>Extreme</option>'},
      {name:'reward',    label:'Reward (Rs)',   type:'number', full:false, ph:'1000000'},
      {name:'lastSeen',  label:'Last Seen Location',type:'text',full:false,ph:'City, Area'},
      {name:'lastDate',  label:'Last Seen Date',type:'date',   full:false},
      {name:'status',    label:'Status',        type:'select', full:false, opts:()=>'<option>Active</option><option>Captured</option><option>Deceased</option><option>Removed</option>'},
      {name:'reason',    label:'Reason for Listing',type:'textarea',full:true,ph:'Reason...'},
    ]
  },
  fir: {
    title: 'FIR Record',
    fields: [
      {name:'num',         label:'FIR Number',     type:'text',   full:false, ph:'FIR-LHR-2024-001'},
      {name:'caseId',      label:'Case',           type:'select', full:false, opts:()=>DB.cases.map(c=>`<option value="${c.id}">${c.num}</option>`).join('')},
      {name:'complainant', label:'Complainant Name',type:'text',  full:false, ph:'Full Name'},
      {name:'filed',       label:'Filed Date',     type:'date',   full:false},
      {name:'approved',    label:'Approved',       type:'select', full:false, opts:()=>'<option value="true">Yes</option><option value="false">No</option>'},
    ]
  }
};

function openModal(table, editId=null) {
  const form = modalForms[table];
  if (!form) return;
  currentTable  = table;
  currentEditId = editId;

  $('modalTitle').textContent = (editId ? 'Edit ' : 'Add ') + form.title;
  $('saveBtn').textContent    = editId ? 'Save Changes' : 'Add Record';

  // Get existing record if editing
  let record = null;
  if (editId) {
    const map = {cases:DB.cases,criminals:DB.criminals,victims:DB.victims,officers:DB.officers,
      witnesses:DB.witnesses,arrests:DB.arrests,bail:DB.bail,evidence:DB.evidence,
      vehicles:DB.vehicles,weapons:DB.weapons,stations:DB.stations,crimetypes:DB.crimeTypes,
      wanted:DB.wanted,fir:firData};
    record = (map[table]||[]).find(x=>x.id===editId);
  }

  let html = '<div class="form-grid">';
  form.fields.forEach(f => {
    const val = record ? (record[f.name] !== undefined ? record[f.name] : '') : '';
    const cls = f.full ? 'form-group full' : 'form-group';
    html += `<div class="${cls}"><label class="form-label">${f.label}</label>`;
    if (f.type==='select') {
      html += `<select class="form-select" name="${f.name}" id="field_${f.name}">${f.opts()}</select>`;
    } else if (f.type==='textarea') {
      html += `<textarea class="form-textarea" name="${f.name}" id="field_${f.name}" placeholder="${f.ph||''}">${val}</textarea>`;
    } else {
      html += `<input type="${f.type}" class="form-input" name="${f.name}" id="field_${f.name}" value="${val}" placeholder="${f.ph||''}"/>`;
    }
    html += '</div>';
  });
  html += '</div>';
  $('modalBody').innerHTML = html;

  // Set select values if editing
  if (record) {
    form.fields.filter(f=>f.type==='select').forEach(f => {
      const el = $(`field_${f.name}`);
      if (el && record[f.name] !== undefined) el.value = String(record[f.name]);
    });
  }

  $('modalOverlay').classList.add('open');
}

function closeModal() {
  $('modalOverlay').classList.remove('open');
  currentTable = ''; currentEditId = null;
}

function saveRecord() {
  const form = modalForms[currentTable];
  if (!form) return;

  const data = {};
  form.fields.forEach(f => {
    const el = $(`field_${f.name}`);
    if (!el) return;
    let val = el.value.trim();
    if (f.type==='number') val = parseFloat(val)||0;
    if (el.tagName==='SELECT' && (val==='true'||val==='false')) val = val==='true';
    data[f.name] = val;
  });

  const map = {
    cases:DB.cases, criminals:DB.criminals, victims:DB.victims, officers:DB.officers,
    witnesses:DB.witnesses, arrests:DB.arrests, bail:DB.bail, evidence:DB.evidence,
    vehicles:DB.vehicles, weapons:DB.weapons, stations:DB.stations,
    crimetypes:DB.crimeTypes, wanted:DB.wanted, fir:firData
  };
  const arr = map[currentTable];
  if (!arr) return;

  if (currentEditId) {
    const idx = arr.findIndex(x=>x.id===currentEditId);
    if (idx>-1) { arr[idx] = {...arr[idx], ...data}; showToast('Record updated successfully'); }
  } else {
    data.id = nextId();
    arr.push(data);
    showToast('Record added successfully');
  }

  closeModal();
  renderPage(getActivePage());
}

function editRecord(table, id) {
  openModal(table, id);
}

function deleteRecord(table, id) {
  if (!confirm('Delete this record? This action cannot be undone.')) return;
  const map = {
    cases:DB.cases, criminals:DB.criminals, victims:DB.victims, officers:DB.officers,
    witnesses:DB.witnesses, arrests:DB.arrests, bail:DB.bail, evidence:DB.evidence,
    vehicles:DB.vehicles, weapons:DB.weapons, stations:DB.stations,
    crimetypes:DB.crimeTypes, wanted:DB.wanted, fir:firData
  };
  const arr = map[table];
  if (!arr) return;
  const idx = arr.findIndex(x=>x.id===id);
  if (idx>-1) { arr.splice(idx,1); showToast('Record deleted', 'error'); }
  renderPage(getActivePage());
}

function getActivePage() {
  const pg = document.querySelector('.page.active');
  return pg ? pg.id.replace('page-','') : 'dashboard';
}

// ── TOAST ────────────────────────────────────────────────────
function showToast(msg, type='') {
  const t = $('toast');
  t.textContent = msg;
  t.className = 'toast' + (type?' '+type:'');
  t.classList.add('show');
  setTimeout(() => t.classList.remove('show'), 2800);
}

// ═══════════════════════════════════════
//  INIT
// ═══════════════════════════════════════
document.addEventListener('DOMContentLoaded', () => {
  startClock();
  renderDashboard();
  // Keyboard: Esc closes modal
  document.addEventListener('keydown', e => {
    if (e.key==='Escape') closeModal();
  });
});
