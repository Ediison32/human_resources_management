export interface User {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    role: string;
}

export interface Employee {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    position: string;
    departmentId: string;
    hireDate: string;
    salary: number;
}

export interface AuthResponse {
    token: string;
    user: User;
}

export interface ApiResponse<T> {
    data: T;
    success: boolean;
    message?: string;
}
