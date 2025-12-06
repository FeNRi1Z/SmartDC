import axios from 'axios';

const apiSelfService = axios.create({
  baseURL: import.meta.env.VITE_SELF_SERVICE_API_URL,
  timeout: 10000,
});

apiSelfService.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `bearer ${token}`;
  }
  return config;
});

export default apiSelfService;
