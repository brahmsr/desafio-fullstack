import axios from 'axios';

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

apiClient.interceptors.response.use(
  response => response,
  error => {
    console.error('API Error:', error.response?.data || error.message);
    return Promise.reject(error);
  }
);

// wrapper genérico
export const api = {
  get: <T>(url: string, params?: any) => apiClient.get<T>(url, { params }).then(res => res.data),

  post: <T>(url: string, data?: any) => apiClient.post<T>(url, data).then(res => res.data),

  put: <T>(url: string, data?: any) => apiClient.put<T>(url, data).then(res => res.data),

  delete: <T>(url: string) => apiClient.delete<T>(url).then(res => res.data),
};