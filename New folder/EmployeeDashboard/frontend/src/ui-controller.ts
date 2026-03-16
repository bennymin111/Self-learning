import type { Employee, InspectionResult, SearchResult } from './types';

export class EmployeeStore {
  employees:   Employee[] = [];
  filtered:    Employee[] = [];
  activeDept:  string     = 'all';
  activeSkill: string     = '';

  load(employees: Employee[]): this {
    this.employees = employees;
    this._applyFilters();
    return this;
  }

  filterByDept(dept: string): this {
    this.activeDept = dept;
    this._applyFilters();
    return this;
  }

  filterBySkill(skill: string): this {
    this.activeSkill = skill;
    this._applyFilters();
    return this;
  }

  private _applyFilters(): void {
    this.filtered = this.employees.filter(e => {
      const deptOk  = this.activeDept === 'all' || e.department === this.activeDept;
      const skillOk = !this.activeSkill ||
        e.name.toLowerCase().includes(this.activeSkill.toLowerCase()) ||
        e.skills.some(s => s.toLowerCase().includes(this.activeSkill.toLowerCase()));
      return deptOk && skillOk;
    });
  }
}

export class CardRenderer {
  private readonly container: HTMLElement;
  onSelect: ((id: number) => void) | null = null;

  constructor(containerSelector: string) {
    const el = document.querySelector<HTMLElement>(containerSelector);
    if (!el) throw new Error(`CardRenderer: "${containerSelector}" not found`);
    this.container = el;
  }

  render(employees: Employee[], selectedId: number | null = null): void {
    if (employees.length === 0) {
      this.container.innerHTML = `
        <div class="empty-state">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
            <circle cx="11" cy="11" r="8"/><path d="m21 21-4.35-4.35"/>
          </svg>
          <p>No employees match your search.</p>
        </div>`;
      return;
    }

    this.container.innerHTML = employees.map(e => this._buildCard(e, e.id === selectedId)).join('');

    this.container.querySelectorAll<HTMLElement>('.card').forEach(card => {
      card.addEventListener('click', () => this._handleClick(Number(card.dataset['id'])));
    });
  }

  applyBadges(results: SearchResult[]): void {
    this.container.querySelectorAll<HTMLElement>('.card').forEach(card => {
      const id    = Number(card.dataset['id']);
      const match = results.find(r => r.id === id);
      if (match?.badge) {
        const b       = document.createElement('span');
        b.className   = 'card-badge';
        b.textContent = match.badge;
        card.querySelector('.card-name')?.append(b);
      }
    });
  }

  private _buildCard(emp: Employee, active: boolean): string {
    const initials = emp.name.split(' ').map(n => n[0]).join('');
    const skills   = emp.skills
      .slice(0, 3)
      .map(s => `<span class="skill-tag">${s}</span>`)
      .join('');
    const extra = emp.skills.length > 3
      ? `<span class="skill-more">+${emp.skills.length - 3}</span>`
      : '';

    return `
      <div class="card ${active ? 'card--active' : ''}" data-id="${emp.id}">
        <div class="card-avatar" style="background:${emp.avatarColor}">${initials}</div>
        <div class="card-body">
          <div class="card-name">${emp.name}</div>
          <div class="card-role">${emp.role}</div>
          <div class="card-dept-tag">${emp.department}</div>
          <div class="card-skills">${skills}${extra}</div>
        </div>
      </div>`;
  }

  private _handleClick(id: number): void {
    this.onSelect?.(id);
  }
}

export class DetailPanel {
  private readonly empty:   HTMLElement;
  private readonly content: HTMLElement;
  selectedId: number | null = null;

  constructor() {
    this.empty   = document.querySelector<HTMLElement>('.detail-empty')!;
    this.content = document.querySelector<HTMLElement>('#detail-content')!;
  }

  show(employee: Employee, inspection: InspectionResult): void {
    this.selectedId = employee.id;
    this.empty.classList.add('hidden');
    this.content.classList.remove('hidden');
    this.content.innerHTML = this._build(employee, inspection);
  }

  clear(): void {
    this.selectedId = null;
    this.empty.classList.remove('hidden');
    this.content.classList.add('hidden');
  }

  private _build(emp: Employee, data: InspectionResult): string {
    const initials  = emp.name.split(' ').map(n => n[0]).join('');
    const joined    = new Date(emp.joinedAt).toLocaleDateString('en-ZA', { year: 'numeric', month: 'long', day: 'numeric' });
    const salary    = emp.salary.toLocaleString('en-ZA', { style: 'currency', currency: 'ZAR', maximumFractionDigits: 0 });
    const tenure    = Math.floor((Date.now() - new Date(emp.joinedAt).getTime()) / (1000 * 60 * 60 * 24 * 365));
    const skills    = emp.skills.map(s => `<span class="skill-tag">${s}</span>`).join('');

    const propRows = data.properties
      .filter(p => !['id', 'avatarColor'].includes(p.name.toLowerCase()))
      .map(p => {
        const val = Array.isArray(p.value)
          ? (p.value as string[]).join(', ')
          : String(p.value ?? '—');
        return `<tr><td>${p.name}</td><td>${val}</td></tr>`;
      }).join('');

    return `
      <div class="detail-hero">
        <div class="detail-avatar" style="background:${emp.avatarColor}">${initials}</div>
        <div>
          <div class="detail-name">${emp.name}</div>
          <div class="detail-role">${emp.role}</div>
          <span class="dept-pill">${emp.department}</span>
        </div>
      </div>

      <div class="detail-kpis">
        <div class="kpi"><div class="kpi-value">${tenure}y</div><div class="kpi-label">Tenure</div></div>
        <div class="kpi"><div class="kpi-value">${emp.skills.length}</div><div class="kpi-label">Skills</div></div>
        <div class="kpi"><div class="kpi-value">${salary}</div><div class="kpi-label">Salary</div></div>
      </div>

      <div class="detail-section">
        <h4>Skills</h4>
        <div class="skill-list">${skills}</div>
      </div>

      <div class="detail-section">
        <h4>Info</h4>
        <table class="info-table">
          <tr><td>Joined</td><td>${joined}</td></tr>
          ${propRows}
        </table>
      </div>`;
  }
}
