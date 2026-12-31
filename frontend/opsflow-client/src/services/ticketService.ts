import api from './api'
import type { Ticket } from '../types/ticket'

export const getMyAssignedTickets = async (): Promise<Ticket[]> => {
  const response = await api.get<Ticket[]>('/Tickets/my-assigned')

  return response.data
}