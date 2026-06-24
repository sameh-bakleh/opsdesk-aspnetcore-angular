export interface AuthResponse {
  token: string;
  email: string;
  role: string;
  userId: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  size: number;
  totalCount: number;
  totalPages: number;
}

export interface Client {
  id: string;
  name: string;
  company: string;
  email: string;
  phone: string;
  notes?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface Ticket {
  id: string;
  title: string;
  description: string;
  status: string;
  priority: string;
  clientId: string;
  clientName: string;
  assignedUserId?: string;
  assignedUserEmail?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface User {
  id: string;
  email: string;
  role: string;
  createdAt: string;
}

export interface DashboardSummary {
  ticketCountsByStatus: Record<string, number>;
  recentTickets: Ticket[];
}

export interface ApiError {
  message: string;
  errors?: Record<string, string[]>;
  traceId?: string;
}
