// JavaScript xử lý phân quyền UI

// Lấy thông tin user hiện tại
function getUserRole() {
    const user = getUser();
    return user ? user.role : null;
}

// Kiểm tra xem user có role cụ thể không
function hasRole(role) {
    const userRole = getUserRole();
    return userRole === role;
}

// Kiểm tra xem user có một trong các roles không
function hasAnyRole(...roles) {
    const userRole = getUserRole();
    return roles.includes(userRole);
}

// Kiểm tra quyền truy cập trang
function checkPageAccess() {
    const role = getUserRole();
    const currentPage = window.location.pathname;
    
    if (!role) {
        window.location.href = '/pages/login.html';
        return false;
    }

    // Member được truy cập attendance và sessions (để đăng ký buổi tập)
    if (role === 'Member') {
        if (currentPage.includes('dashboard') || 
            currentPage.includes('members') || 
            currentPage.includes('packages') || 
            currentPage.includes('reports') ||
            currentPage.includes('trainers')) {
            window.location.href = '/pages/attendance.html';
            return false;
        }
    }
    // Trainer không được truy cập members, packages, reports
    else if (role === 'Trainer') {
        if (currentPage.includes('members') || 
            currentPage.includes('packages') || 
            currentPage.includes('reports')) {
            window.location.href = '/pages/sessions.html';
            return false;
        }
    }
    
    return true;
}

// Ẩn/hiện các phần tử dựa trên role
function setupRoleBasedUI() {
    const role = getUserRole();
    
    if (!role) {
        window.location.href = '/pages/login.html';
        return;
    }

    // Kiểm tra quyền truy cập trang
    if (!checkPageAccess()) {
        return;
    }

    // Ẩn các menu không phù hợp
    const navItems = document.querySelectorAll('nav a');
    navItems.forEach(item => {
        const href = item.getAttribute('href');
        if (!href || href === '#' || href.includes('logout')) return;
        
        // Member thấy: Điểm danh và Buổi tập (để đăng ký)
        if (role === 'Member') {
            if (href.includes('dashboard') || 
                href.includes('members') || 
                href.includes('packages') || 
                href.includes('reports') ||
                href.includes('trainers')) {
                item.style.display = 'none';
            }
        }
        // Trainer thấy: Dashboard, Buổi tập, Điểm danh
        else if (role === 'Trainer') {
            if (href.includes('members') || 
                href.includes('packages') || 
                href.includes('reports') ||
                href.includes('trainers')) {
                item.style.display = 'none';
            }
        }
        // Admin thấy tất cả
    });

    // Ẩn các nút "Thêm", "Sửa", "Xóa" cho Member (trừ nút "Đặt buổi tập" trên trang sessions)
    if (role === 'Member') {
        const currentPage = window.location.pathname;
        
        // Nếu là trang sessions, không ẩn nút "Đặt buổi tập"
        if (!currentPage.includes('sessions')) {
            // Ẩn tất cả các nút thêm trên các trang khác
            const addButtons = document.querySelectorAll('button[onclick*="showAdd"], button[onclick*="Add"]');
            addButtons.forEach(btn => {
                if (btn.textContent.includes('Thêm') || btn.textContent.includes('Add')) {
                    btn.style.display = 'none';
                }
            });
        }

        // Ẩn các nút Sửa và Xóa trong bảng
        const editButtons = document.querySelectorAll('button[onclick*="edit"], button[onclick*="Edit"]');
        editButtons.forEach(btn => {
            if (btn.textContent.includes('Sửa') || btn.textContent.includes('Edit')) {
                btn.style.display = 'none';
            }
        });

        const deleteButtons = document.querySelectorAll('button[onclick*="delete"], button[onclick*="Delete"]');
        deleteButtons.forEach(btn => {
            if (btn.textContent.includes('Xóa') || btn.textContent.includes('Delete')) {
                btn.style.display = 'none';
            }
        });
    }
    // Trainer không thể thêm/sửa/xóa members và packages
    else if (role === 'Trainer') {
        // Ẩn nút thêm trong trang members và packages nếu có
        const currentPage = window.location.pathname;
        if (currentPage.includes('members') || currentPage.includes('packages')) {
            const addButtons = document.querySelectorAll('button[onclick*="showAdd"], button[onclick*="Add"]');
            addButtons.forEach(btn => {
                if (btn.textContent.includes('Thêm') || btn.textContent.includes('Add')) {
                    btn.style.display = 'none';
                }
            });
        }
    }
}

// Chạy khi DOM đã load
document.addEventListener('DOMContentLoaded', function() {
    // Chỉ chạy nếu không phải trang login
    if (!window.location.pathname.includes('login.html')) {
        // Kiểm tra quyền truy cập trước
        if (checkPageAccess()) {
            setupRoleBasedUI();
        }
    }
});

