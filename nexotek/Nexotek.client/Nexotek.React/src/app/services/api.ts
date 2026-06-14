import axios, {type InternalAxiosRequestConfig, type AxiosResponse} from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5130/api',
  headers: {'Content-Type': 'application/json', 'Accept': 'application/json'},
});

api.interceptors.request.use(
    (config: InternalAxiosRequestConfig): InternalAxiosRequestConfig => {
      const token = localStorage.getItem('token');
      if (token && config.headers) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      return config;
    }, (error) => Promise.reject(error));

// Redirect to login if token drops or expires
api.interceptors.response.use(
    (response: AxiosResponse) => response, (error) => {
      if (error.response?.status === 401) {
        localStorage.removeItem('token');
        // window.location.href = '/login';
      }
      return Promise.reject(error);
    });

export default api;
