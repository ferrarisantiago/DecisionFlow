import { apiRequest } from './httpClient'
import type {
  CreateDecisionCommentRequest,
  DecisionComment,
  DecisionDetail,
  DecisionFilters,
  DecisionHistoryEntry,
  DecisionSummary,
  SaveDecisionRequest,
} from '../types/api'

export const decisionsApi = {
  list(filters: DecisionFilters, token: string) {
    const query = new URLSearchParams()

    if (filters.status) {
      query.set('status', filters.status)
    }

    if (filters.priority) {
      query.set('priority', filters.priority)
    }

    if (filters.ownerId) {
      query.set('ownerId', filters.ownerId)
    }

    if (filters.overdueOnly) {
      query.set('overdueOnly', 'true')
    }

    if (filters.search) {
      query.set('search', filters.search)
    }

    const suffix = query.toString() ? `?${query.toString()}` : ''
    return apiRequest<DecisionSummary[]>(`/decisions${suffix}`, {}, token)
  },

  getById(id: string, token: string) {
    return apiRequest<DecisionDetail>(`/decisions/${id}`, {}, token)
  },

  create(payload: SaveDecisionRequest, token: string) {
    return apiRequest<DecisionDetail>(
      '/decisions',
      {
        method: 'POST',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  update(id: string, payload: SaveDecisionRequest, token: string) {
    return apiRequest<DecisionDetail>(
      `/decisions/${id}`,
      {
        method: 'PUT',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  remove(id: string, token: string) {
    return apiRequest<void>(
      `/decisions/${id}`,
      {
        method: 'DELETE',
      },
      token,
    )
  },

  comments(id: string, token: string) {
    return apiRequest<DecisionComment[]>(`/decisions/${id}/comments`, {}, token)
  },

  addComment(id: string, payload: CreateDecisionCommentRequest, token: string) {
    return apiRequest<DecisionComment>(
      `/decisions/${id}/comments`,
      {
        method: 'POST',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  history(id: string, token: string) {
    return apiRequest<DecisionHistoryEntry[]>(`/decisions/${id}/history`, {}, token)
  },
}
