
export interface User {
  userId: number
  fullName: string
  email: string
  isActive: boolean
  createdAt: string
}

export interface Role {
  roleId: number
  roleName: string
}

export interface CreateUserRequest {
  fullName: string
  email: string
  password: string
}

export interface UpdateUserRequest {
  fullName: string
  email: string
  isActive: boolean
}
