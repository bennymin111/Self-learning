import type { DashboardData, Employee, InspectionResult, SearchResponse } from './types';

export class ApiService {
  constructor(private readonly baseUrl: string) {}

  getAll(): Promise<Employee[]> {
    return fetch(`${this.baseUrl}/employees`)
      .then(res => {
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        return res.json() as Promise<Employee[]>;
      });
  }

  getDepartments(): Promise<string[]> {
    return fetch(`${this.baseUrl}/employees/departments`)
      .then(r => r.json() as Promise<string[]>);
  }

  getByDepartment(dept: string): Promise<Employee[]> {
    return fetch(`${this.baseUrl}/employees/department/${encodeURIComponent(dept)}`)
      .then(r => r.json() as Promise<Employee[]>);
  }

  search(skill: string): Promise<SearchResponse> {
    return new Promise<SearchResponse>((resolve, reject) => {
      fetch(`${this.baseUrl}/employees/search?skill=${encodeURIComponent(skill)}`)
        .then(r => r.json() as Promise<SearchResponse>)
        .then(data => resolve(data))
        .catch((err: unknown) => reject(err));
    });
  }

  inspect(id: number): Promise<InspectionResult> {
    return fetch(`${this.baseUrl}/employees/inspect/${id}`)
      .then(r => r.json() as Promise<InspectionResult>);
  }

  loadDashboard(): Promise<DashboardData> {
    return Promise.all([
      this.getAll(),
      this.getDepartments(),
    ]).then(([employees, departments]): DashboardData => ({ employees, departments }));
  }
}
