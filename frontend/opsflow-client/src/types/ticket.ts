export interface Ticket {
  ticketId: number
  title: string
  description: string
  priorityId: number
  statusId: number
  categoryId: number
  createdByUserId: number
  assignedToUserId: number | null
  createdAt: string
}