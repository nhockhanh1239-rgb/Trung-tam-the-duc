// JavaScript xử lý xác thực

document.addEventListener('DOMContentLoaded', function() {
    const loginForm = document.getElementById('loginForm');
    if (loginForm) {
        loginForm.addEventListener('submit', handleLogin);
    }

    // Kiểm tra xem người dùng đã đăng nhập chưa
    checkAuth();
});

async function handleLogin(e) {
    e.preventDefault();
    
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    const errorDiv = document.getElementById('errorMessage');
    const loadingDiv = document.getElementById('loading');

    errorDiv.classList.add('d-none');
    loadingDiv.classList.remove('d-none');

    try {
        const response = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ username, password })
        });

        const data = await response.json();

        if (response.ok) {
            localStorage.setItem('token', data.token);
            localStorage.setItem('user', JSON.stringify({
                username: data.username,
                email: data.email,
                role: data.role
            }));

            // Chuyển hướng dựa trên vai trò
            if (data.role === 'Admin') {
                window.location.href = '/pages/dashboard.html';
            } else if (data.role === 'Trainer') {
                window.location.href = '/pages/sessions.html';
            } else {
                window.location.href = '/pages/attendance.html';
            }
        } else {
            errorDiv.textContent = data.message || 'Đăng nhập thất bại';
            errorDiv.classList.remove('d-none');
        }
    } catch (error) {
        errorDiv.textContent = 'Đã xảy ra lỗi. Vui lòng thử lại.';
        errorDiv.classList.remove('d-none');
    } finally {
        loadingDiv.classList.add('d-none');
    }
}

function checkAuth() {
    const token = localStorage.getItem('token');
    const currentPage = window.location.pathname;

    // Nếu đang ở trang đăng nhập và đã đăng nhập, chuyển hướng đến dashboard
    if (currentPage.includes('login.html') && token) {
        const user = JSON.parse(localStorage.getItem('user') || '{}');
        if (user.role === 'Admin') {
            window.location.href = '/pages/dashboard.html';
        } else if (user.role === 'Trainer') {
            window.location.href = '/pages/sessions.html';
        } else {
            window.location.href = '/pages/attendance.html';
        }
        return;
    }

    // Nếu không ở trang đăng nhập và chưa đăng nhập, chuyển hướng đến trang đăng nhập
    if (!currentPage.includes('login.html') && !token) {
        window.location.href = '/pages/login.html';
        return;
    }
}

function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    window.location.href = '/pages/login.html';
}

function getUser() {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
}

