const priorityNames: Record<number, string> = {
  1: 'Low',
  2: 'Medium',
  3: 'High',
  4: 'Critical',
}

const statusNames: Record<number, string> = {
  1: 'Open',
  2: 'Assigned',
  3: 'In Progress',
  4: 'Resolved',
  5: 'Closed',
}

const categoryNames: Record<number, string> = {
  1: 'Hardware',
  2: 'Software',
  3: 'Network',
  4: 'Access',
  5: 'Other',
}

export const getPriorityName = (id: number) =>
  priorityNames[id] ?? `Unknown (${id})`

export const getStatusName = (id: number) =>
  statusNames[id] ?? `Unknown (${id})`

export const getCategoryName = (id: number) =>
  categoryNames[id] ?? `Unknown (${id})`