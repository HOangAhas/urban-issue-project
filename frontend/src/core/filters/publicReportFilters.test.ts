import { describe, expect, it } from 'vitest'
import { buildPublicReportParams } from './publicReportFilters'

describe('buildPublicReportParams', () => {
  it('returns undefined when no filters are selected', () => {
    expect(buildPublicReportParams({})).toBeUndefined()
  })

  it('converts category and area ids to numbers', () => {
    expect(buildPublicReportParams({
      status: 'InProgress',
      categoryId: '4',
      areaId: '2',
      from: '2026-07-01',
      to: '2026-07-07'
    })).toEqual({
      status: 'InProgress',
      categoryId: 4,
      areaId: 2,
      from: '2026-07-01',
      to: '2026-07-07'
    })
  })
})
