export interface Employee {
  id:          number;
  name:        string;
  department:  string;
  role:        string;
  skills:      string[];
  salary:      number;
  joinedAt:    string;
  avatarColor: string;
}

export interface SearchResult {
  id:             number;
  name:           string;
  department:     string;
  role:           string;
  avatarColor:    string;
  matchedSkills:  string[];
  relevanceScore: number;
  badge?:         string;
}

export interface SearchResponse {
  skill:       string;
  resultCount: number;
  results:     SearchResult[];
}

export interface ReflectedProperty {
  name:     string;
  clrType:  string;
  value:    unknown;
  canWrite: boolean;
}

export interface InspectionResult {
  typeName:      string;
  fullTypeName:  string;
  assembly:      string;
  propertyCount: number;
  properties:    ReflectedProperty[];
}

export interface DashboardData {
  employees:   Employee[];
  departments: string[];
}
