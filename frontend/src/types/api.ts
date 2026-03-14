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
  agenda: string
  scheduledForUtc: string
  location: string
  decisionCount: number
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

export type UsersResponse = AuthUser[]
