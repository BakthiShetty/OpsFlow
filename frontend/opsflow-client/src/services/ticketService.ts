
import api from './api'
import type { Ticket,  TicketComment,
  TicketHistory, TicketFilters, PagedResult } from '../types/ticket'

  export const getMyAssignedTickets = async (): Promise<Ticket[]> => {
  const response = await api.get<Ticket[]>('/Tickets/my-assigned')
  return response.data
}

export const getTicketById = async (
  ticketId: number
): Promise<Ticket> => {
  const response = await api.get<Ticket>(`/Tickets/${ticketId}`)
  return response.data
}

export const getTicketComments = async (
  ticketId: number
): Promise<TicketComment[]> => {
  const response = await api.get<TicketComment[]>(
    `/Tickets/${ticketId}/comments`
  )
  return response.data
}

export const addTicketComment = async (
  ticketId: number,
  commentText: string
): Promise<void> => {
  await api.post(`/Tickets/${ticketId}/comments`, {
    commentText,
  })
}

export const getTicketHistory = async (
  ticketId: number
): Promise<TicketHistory[]> => {
  const response = await api.get<TicketHistory[]>(
    `/Tickets/${ticketId}/history`
  )
  return response.data
}

export const updateTicketStatus = async (
  ticketId: number,
  statusId: number
): Promise<void> => {
  await api.put(`/Tickets/${ticketId}/status`, {
    statusId,
  })
}

export const getAllTickets = async (
  filters: TicketFilters
): Promise<PagedResult<Ticket>> => {
  const response = await api.get('/Tickets', {
    params: filters,
  })

  return response.data
}