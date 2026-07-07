import axiosClient from './axiosClient'

export interface LoginResponse {
  accessToken: string
  refreshToken: string
  fullName: string
  role: 'Citizen' | 'DepartmentStaff' | 'Admin'
}

export const authApi = {
  login: (payload: any) =>
    axiosClient.post<LoginResponse>('/auth/login', payload).then(r => r.data),

  register: (payload: any) =>
    axiosClient.post<LoginResponse>('/auth/register', payload).then(r => r.data)
}
