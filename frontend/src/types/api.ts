import type { AuthUser } from './auth'

export interface DashboardSummary {
  welcomeMessage: string
  totalMeetings: number
  openDecisions: number
  pendingTasks: number
  nextMeetingTitle: string
  nextMeetingUtc: string | null
}

export interface MeetingSummary {
  id: string
  title: string
  description: string
  meetingDate: string
  organizerId: string
  organizerName: string
  participantCount: number
  decisionCount: number
}

export interface MeetingParticipant {
  id: string
  userId: string
  fullName: string
  email: string
  role: string
}

export interface MeetingDetail {
  id: string
  title: string
  description: string
  meetingDate: string
  organizerId: string
  organizerName: string
  createdAt: string
  updatedAt: string
  decisionCount: number
  participants: MeetingParticipant[]
}

export interface SaveMeetingRequest {
  title: string
  description: string
  meetingDate: string
  organizerId: string
}

export interface UpdateParticipantsRequest {
  userIds: string[]
}

export interface DecisionSummary {
  id: string
  summary: string
  status: string
  meetingTitle: string
  ownerName: string
  dueDateUtc: string | null
}

export interface TaskSummary {
  id: string
  title: string
  status: string
  decisionSummary: string
  assignedToName: string
  dueDateUtc: string | null
}

export interface ReportSummary {
  label: string
  value: string
}

export interface UserLookup {
  id: string
  email: string
  fullName: string
  role: string
}

export type UsersResponse = AuthUser[]
