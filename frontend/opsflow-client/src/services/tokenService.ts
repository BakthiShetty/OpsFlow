const REFRESH_TOKEN_KEY = 'opsflow_refresh_token'

export const saveRefreshToken = (token: string) => {
  sessionStorage.setItem(REFRESH_TOKEN_KEY, token)
}

export const getRefreshToken = () => {
  return sessionStorage.getItem(REFRESH_TOKEN_KEY)
}

export const removeRefreshToken = () => {
  sessionStorage.removeItem(REFRESH_TOKEN_KEY)
}