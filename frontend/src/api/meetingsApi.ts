import { apiRequest } from './httpClient'
import type {
  MeetingDetail,
  MeetingSummary,
  SaveMeetingRequest,
  UpdateParticipantsRequest,
} from '../types/api'

export const meetingsApi = {
  list(token: string) {
    return apiRequest<MeetingSummary[]>('/meetings', {}, token)
  },

  getById(id: string, token: string) {
    return apiRequest<MeetingDetail>(`/meetings/${id}`, {}, token)
  },

  create(payload: SaveMeetingRequest, token: string) {
    return apiRequest<MeetingDetail>(
      '/meetings',
      {
        method: 'POST',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  update(id: string, payload: SaveMeetingRequest, token: string) {
    return apiRequest<MeetingDetail>(
      `/meetings/${id}`,
      {
        method: 'PUT',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  remove(id: string, token: string) {
    return apiRequest<void>(
      `/meetings/${id}`,
      {
        method: 'DELETE',
      },
      token,
    )
  },

  addParticipants(id: string, payload: UpdateParticipantsRequest, token: string) {
    return apiRequest<MeetingDetail>(
      `/meetings/${id}/participants`,
      {
        method: 'POST',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  removeParticipant(id: string, userId: string, token: string) {
    return apiRequest<MeetingDetail>(
      `/meetings/${id}/participants/${userId}`,
      {
        method: 'DELETE',
      },
      token,
    )
  },
}
