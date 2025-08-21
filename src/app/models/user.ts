export interface UserLoginRequest {
    email: string;
    password: string;
}

export interface UserResponse {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    accessToken?: string;
    refreshToken?: string;
}
