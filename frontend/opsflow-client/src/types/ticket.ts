
export interface Ticket {
  ticketId: number
  title: string
  description: string
  createdByUserId: number
  assignedToUserId: number | null
  categoryId: number
  priorityId: number
  statusId: number
  createdAt: string
  updatedAt: string
  resolvedAt: string | null
}

export interface TicketComment {
  commentId: number
  ticketId: number
  userId: number
  commentText: string
  createdAt: string
}

export interface TicketHistory {
  historyId: number
  ticketId: number
  changedByUserId: number
  fieldChanged: string
  oldValue: string | null
  newValue: string | null
  changedAt: string
}

export interface TicketFilters {
  search?: string
  statusId?: number
  priorityId?: number
  categoryId?: number
  pageNumber: number
  pageSize: number
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}