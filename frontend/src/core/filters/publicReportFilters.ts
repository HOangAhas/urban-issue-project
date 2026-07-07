export interface PublicReportFilterState {
  status?: string
  categoryId?: string
  areaId?: string
  from?: string
  to?: string
}

export function buildPublicReportParams(filters: PublicReportFilterState) {
  const params: Record<string, string | number> = {}

  if (filters.status) params.status = filters.status
  if (filters.categoryId) params.categoryId = Number(filters.categoryId)
  if (filters.areaId) params.areaId = Number(filters.areaId)
  if (filters.from) params.from = filters.from
  if (filters.to) params.to = filters.to

  return Object.keys(params).length ? params : undefined
}
