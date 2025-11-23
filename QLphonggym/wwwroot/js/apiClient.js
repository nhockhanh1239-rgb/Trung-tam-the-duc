// Client API để thực hiện các yêu cầu đã xác thực
// Sử dụng URL tương đối để hoạt động với mọi cổng
const API_BASE_URL = '/api';

class ApiClient {
    constructor() {
        this.baseUrl = API_BASE_URL;
    }

    getToken() {
        return localStorage.getItem('token');
    }

    async request(endpoint, options = {}) {
        const token = this.getToken();
        const headers = {
            'Content-Type': 'application/json',
            ...options.headers
        };

        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        const config = {
            ...options,
            headers
        };

        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, config);
            
            if (response.status === 401) {
                // Không được phép - chuyển hướng đến trang đăng nhập
                localStorage.removeItem('token');
                localStorage.removeItem('user');
                window.location.href = '/pages/login.html';
                return null;
            }

                   if (!response.ok) {
                       let errorData;
                       try {
                           errorData = await response.json();
                       } catch (e) {
                           errorData = { message: 'Đã xảy ra lỗi' };
                       }
                       const error = new Error(errorData.message || `Lỗi HTTP! mã trạng thái: ${response.status}`);
                       error.response = response; // Lưu response để có thể truy cập sau
                       throw error;
                   }

            // Xử lý phản hồi rỗng
            const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('application/json')) {
                return await response.json();
            }
            
            return null;
        } catch (error) {
            console.error('Yêu cầu API thất bại:', error);
            throw error;
        }
    }

    async get(endpoint) {
        return this.request(endpoint, { method: 'GET' });
    }

    async post(endpoint, data) {
        return this.request(endpoint, {
            method: 'POST',
            body: JSON.stringify(data)
        });
    }

    async put(endpoint, data) {
        return this.request(endpoint, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    }

    async delete(endpoint) {
        return this.request(endpoint, { method: 'DELETE' });
    }
}

const apiClient = new ApiClient();

