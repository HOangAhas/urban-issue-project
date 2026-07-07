import axiosClient from './axiosClient'

export interface ReportSummary {
  id: string
  title: string
  description: string
  address: string
  categoryName: string
  areaName: string
  status: string
  priority: string
  latitude: number
  longitude: number
  upvoteCount: number
  createdAt: string
  dueAt?: string
  isEscalated: boolean
}

export interface Category {
  id: number
  name: string
  description?: string
}

export interface Area {
  id: number
  name: string
  code: string
  parentAreaId?: number
}

export const reportApi = {
  getPublicReports: (params?: Record<string, any>) =>
    axiosClient.get<ReportSummary[]>('/public/reports', { params }).then(r => r.data),

  getNearbyDuplicates: (lat: number, lng: number, categoryId: number) =>
    axiosClient.get<ReportSummary[]>('/reports/nearby-duplicates', { params: { lat, lng, categoryId } }).then(r => r.data),

  createReport: (payload: {
    title: string;
    description: string;
    categoryId: number;
    areaId: number;
    address: string;
    latitude: number;
    longitude: number;
    imageUrls?: string[];
  }) => axiosClient.post('/reports', payload).then(r => r.data),

  uploadReportImage: (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axiosClient
      .post<{ url: string }>('/uploads/report-image', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })
      .then(r => r.data)
  },

  upvote: (reportId: string) => 
    axiosClient.post(`/reports/${reportId}/upvote`),

  updateStatus: (reportId: string, newStatus: string, note?: string, imageUrls?: string[]) =>
    axiosClient.put(`/reports/${reportId}/status`, { newStatus, note, imageUrls }),

  getCategories: () =>
    axiosClient.get<Category[]>('/public/categories').then(r => r.data),

  getAreas: () =>
    axiosClient.get<Area[]>('/public/areas').then(r => r.data),

  getDepartments: () =>
    axiosClient.get<Department[]>('/public/departments').then(r => r.data),

  getAllReports: () =>
    axiosClient.get<ReportSummary[]>('/reports').then(r => r.data),

  getAssignedReports: () =>
    axiosClient.get<ReportSummary[]>('/reports/assigned').then(r => r.data),

  assignReport: (reportId: string, payload: { departmentId: number, staffId?: string | null }) =>
    axiosClient.put(`/reports/${reportId}/assign`, payload).then(r => r.data),

  getDashboardSummary: () =>
    axiosClient.get<DashboardSummary>('/admin/dashboard/summary').then(r => r.data)
}

export interface CategoryReportCount {
  categoryName: string
  count: number
}

export interface DashboardSummary {
  totalReports: number
  newReports: number
  assignedReports: number
  inProgressReports: number
  resolvedReports: number
  closedReports: number
  rejectedReports: number
  categoryStats: CategoryReportCount[]
}

export interface Department {
  id: number
  name: string
  description?: string
}
