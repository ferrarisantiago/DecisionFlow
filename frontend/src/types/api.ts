import type { AuthUser } from './auth'

export interface DashboardSummary {
  welcomeMessage: string
  rangeLabel: string
  rangeStartUtc: string | null
  rangeEndUtc: string | null
  generatedAtUtc: string
  openDecisions: number
  overdueDecisions: number
  blockedDecisions: number
  completedThisMonth: number
  meetingsThisMonth: number
  upcomingDeadlines: DashboardDeadline[]
  recentUpdates: DashboardRecentUpdate[]
  blockedDecisionItems: DashboardBlockedDecision[]
}

export interface NotificationItem {
  id: string
  userId: string
  userName: string
  decisionId: string
  decisionTitle: string
  meetingTitle: string
  type: string
  title: string
  message: string
  isRead: boolean
  createdAt: string
  readAt: string | null
}

export type DashboardRange = 'all' | 'thisMonth' | 'last30Days' | 'custom'

export interface DashboardFilters {
  range: DashboardRange
  startDate: string
  endDate: string
}

export interface ReportFilters extends DashboardFilters {
  ownerId: string
  priority: string
  status: string
  meetingId: string
}

export interface DashboardDeadline {
  id: string
  title: string
  ownerName: string
  meetingTitle: string
  status: string
  priority: string
  dueDate: string
}

export interface DashboardRecentUpdate {
  id: string
  type: string
  decisionId: string
  decisionTitle: string
  meetingTitle: string
  actorName: string
  summary: string
  timestamp: string
}

export interface DashboardBlockedDecision {
  id: string
  title: string
  ownerName: string
  meetingTitle: string
  priority: string
  updatedAt: string
}

export interface ReportBreakdownItem {
  label: string
  value: number
}

export interface CompletionTrendPoint {
  label: string
  periodStartUtc: string
  completedCount: number
}

export interface AccountabilitySummary {
  rangeLabel: string
  ownersWithAssignments: number
  decisionsAssigned: number
  overdueDecisions: number
  blockedDecisions: number
  averageCompletionRate: number
}

export interface OwnerPerformance {
  ownerId: string
  ownerName: string
  decisionsAssigned: number
  openCount: number
  inProgressCount: number
  blockedCount: number
  overdueCount: number
  completedCount: number
  completionRate: number
}

export interface DecisionReportRow {
  id: string
  title: string
  ownerName: string
  meetingTitle: string
  priority: string
  status: string
  dueDate: string | null
  updatedAt: string
}

export interface PerformanceReportRow {
  ownerId: string
  ownerName: string
  decisionsAssigned: number
  completedCount: number
  overdueCount: number
  blockedCount: number
  completionRate: number
}

export interface MeetingActivityReport {
  meetingId: string
  meetingTitle: string
  organizerName: string
  meetingDate: string
  participantCount: number
  decisionCount: number
  commentCount: number
  historyCount: number
  activityScore: number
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
  decisions: DecisionSummary[]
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
  meetingId: string
  title: string
  description: string
  ownerId: string
  status: string
  meetingTitle: string
  ownerName: string
  priority: string
  dueDate: string | null
  impactLevel: string
}

export interface DecisionDetail {
  id: string
  meetingId: string
  meetingTitle: string
  title: string
  description: string
  ownerId: string
  ownerName: string
  priority: string
  status: string
  workflowStatus: string
  dueDate: string | null
  impactLevel: string
  createdAt: string
  updatedAt: string
}

export interface DecisionComment {
  id: string
  userId: string
  userName: string
  userEmail: string
  comment: string
  createdAt: string
}

export interface CreateDecisionCommentRequest {
  comment: string
}

export interface DecisionHistoryEntry {
  id: string
  changedBy: string
  changedByName: string
  fieldChanged: string
  oldValue: string
  newValue: string
  changedAt: string
}

export interface SaveDecisionRequest {
  meetingId: string
  title: string
  description: string
  ownerId: string
  priority: string
  status: string
  dueDate: string | null
  impactLevel: string
}

export interface DecisionFilters {
  status: string
  priority: string
  ownerId: string
  overdueOnly: boolean
  search: string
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
  isActive: boolean
}

export type UsersResponse = AuthUser[]

export interface CreateUserRequest {
  fullName: string
  email: string
  password: string
  role: string
}

export interface UpdateUserRoleRequest {
  role: string
}
