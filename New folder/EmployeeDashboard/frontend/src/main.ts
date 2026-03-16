import { ApiService }                          from './api-service';
import { CardRenderer, DetailPanel, EmployeeStore } from './ui-controller';
import type { Employee }                        from './types';

const api    = new ApiService('/api');
const store  = new EmployeeStore();
const cards  = new CardRenderer('#card-grid');
const detail = new DetailPanel();

const searchInput  = document.querySelector<HTMLInputElement>('#search-input')!;
const deptBar      = document.querySelector<HTMLElement>('#dept-bar')!;
const countLabel   = document.querySelector<HTMLElement>('#result-count')!;
const loadingEl    = document.querySelector<HTMLElement>('#loading')!;
const statTotal    = document.querySelector<HTMLElement>('#stat-total')!;
const statDepts    = document.querySelector<HTMLElement>('#stat-depts')!;
const statSalary   = document.querySelector<HTMLElement>('#stat-avg-salary')!;

function setLoading(on: boolean): void {
  loadingEl.style.display = on ? 'flex' : 'none';
}

function renderCards(): void {
  cards.render(store.filtered, detail.selectedId);
  countLabel.textContent = `${store.filtered.length} of ${store.employees.length}`;
}

function updateStats(employees: Employee[], deptCount: number): void {
  const avg = employees.reduce((s, e) => s + e.salary, 0) / (employees.length || 1);
  statTotal.textContent  = String(employees.length);
  statDepts.textContent  = String(deptCount);
  statSalary.textContent = avg.toLocaleString('en-ZA', { style: 'currency', currency: 'ZAR', maximumFractionDigits: 0 });
}

// ── Card click → employee detail panel ───────────────────────────────────────
cards.onSelect = (id: number): void => {
  const employee = store.employees.find(e => e.id === id);
  if (!employee) return;

  setLoading(true);

  api.inspect(id)
    .then(inspection => {
      detail.show(employee, inspection);
      renderCards(); // re-render to highlight selected card
    })
    .finally(() => setLoading(false));
};

// ── Search ────────────────────────────────────────────────────────────────────
let searchTimer: ReturnType<typeof setTimeout>;

searchInput.addEventListener('input', () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => {
    const term = searchInput.value.trim();

    if (!term) {
      store.filterBySkill('');
      detail.clear();
      renderCards();
      return;
    }

    // Use the skill-search endpoint for skill terms, client-filter for names
    api.search(term)
      .then(data => {
        const asEmployees: Employee[] = data.results.map(r => ({
          id:          r.id,
          name:        r.name,
          department:  r.department,
          role:        r.role,
          avatarColor: r.avatarColor,
          skills:      r.matchedSkills,
          salary:      store.employees.find(e => e.id === r.id)?.salary ?? 0,
          joinedAt:    store.employees.find(e => e.id === r.id)?.joinedAt ?? '',
        }));
        store.load(asEmployees);
        detail.clear();
        renderCards();
        cards.applyBadges(data.results);
      })
      .catch(() => {
        // Fall back to client-side filter on name
        store.filterBySkill(term);
        renderCards();
      });
  }, 300);
});

// ── Department tabs ───────────────────────────────────────────────────────────
function buildDeptTabs(departments: string[]): void {
  const all = ['all', ...departments];

  deptBar.innerHTML = all
    .map(d => `<button class="dept-btn ${d === 'all' ? 'active' : ''}" data-dept="${d}">${d === 'all' ? 'All' : d}</button>`)
    .join('');

  deptBar.querySelectorAll<HTMLButtonElement>('.dept-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      deptBar.querySelectorAll('.dept-btn').forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      searchInput.value = '';

      const dept = btn.dataset['dept'] ?? 'all';
      detail.clear();

      if (dept === 'all') {
        store.load(store.employees).filterByDept('all');
        renderCards();
        return;
      }

      setLoading(true);
      api.getByDepartment(dept)
        .then((data: Employee[]) => {
          store.load(data).filterByDept(dept);
          renderCards();
        })
        .finally(() => setLoading(false));
    });
  });
}

// ── Boot ──────────────────────────────────────────────────────────────────────
setLoading(true);

api.loadDashboard()
  .then(({ employees, departments }) => {
    store.load(employees);
    buildDeptTabs(departments);
    updateStats(employees, departments.length);
    renderCards();
  })
  .finally(() => setLoading(false));
