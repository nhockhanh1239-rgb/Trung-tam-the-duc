// JavaScript xử lý bảng điều khiển

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    await loadDashboardStats();
});

async function loadDashboardStats() {
    try {
        // Tải thành viên đang hoạt động (có thẻ thành viên đang hoạt động)
        try {
            const activeMembers = await apiClient.get('/members/active-memberships');
            const count = activeMembers && Array.isArray(activeMembers) ? activeMembers.length : 0;
            document.getElementById('activeMembersCount').textContent = count;
        } catch (error) {
            console.error('Lỗi khi tải thành viên đang hoạt động:', error);
            // Fallback: lấy tất cả thành viên active
            try {
                const allActive = await apiClient.get('/members/active');
                const count = allActive && Array.isArray(allActive) ? allActive.length : 0;
                document.getElementById('activeMembersCount').textContent = count;
            } catch (e) {
                document.getElementById('activeMembersCount').textContent = '0';
            }
        }

        // Tải gói tập
        try {
            const packages = await apiClient.get('/packages');
            const count = packages && Array.isArray(packages) ? packages.length : 0;
            document.getElementById('totalPackagesCount').textContent = count;
        } catch (error) {
            console.error('Lỗi khi tải gói tập:', error);
            document.getElementById('totalPackagesCount').textContent = '0';
        }

        // Tải thẻ thành viên sắp hết hạn
        try {
            const expiring = await apiClient.get('/reports/expiring-memberships?days=7');
            const count = expiring && Array.isArray(expiring) ? expiring.length : 0;
            document.getElementById('expiringCount').textContent = count;
        } catch (error) {
            console.error('Lỗi khi tải thẻ sắp hết hạn:', error);
            document.getElementById('expiringCount').textContent = '0';
        }
    } catch (error) {
        console.error('Lỗi khi tải thống kê bảng điều khiển:', error);
        // Đặt giá trị mặc định nếu có lỗi
        document.getElementById('activeMembersCount').textContent = '0';
        document.getElementById('totalPackagesCount').textContent = '0';
        document.getElementById('expiringCount').textContent = '0';
    }
}
