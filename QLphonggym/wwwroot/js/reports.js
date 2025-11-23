// JavaScript xử lý báo cáo

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    // Đặt ngày mặc định cho báo cáo doanh thu
    const today = new Date();
    const lastMonth = new Date(today);
    lastMonth.setMonth(lastMonth.getMonth() - 1);
    
    document.getElementById('startDate').value = lastMonth.toISOString().split('T')[0];
    document.getElementById('endDate').value = today.toISOString().split('T')[0];
    
    await loadExpiringMemberships();
    await loadActiveMemberships();
});

async function loadRevenueReport() {
    const startDate = document.getElementById('startDate').value;
    const endDate = document.getElementById('endDate').value;
    
    if (!startDate || !endDate) {
        alert('Vui lòng chọn cả ngày bắt đầu và ngày kết thúc');
        return;
    }

    try {
        const report = await apiClient.get(`/reports/revenue?startDate=${startDate}&endDate=${endDate}`);
        
        let html = '<div class="card">';
        html += `<h3>Báo cáo Doanh thu</h3>`;
        html += `<p><strong>Khoảng thời gian:</strong> ${new Date(report.startDate).toLocaleDateString('vi-VN')} - ${new Date(report.endDate).toLocaleDateString('vi-VN')}</p>`;
        html += `<p><strong>Tổng doanh thu:</strong> ${new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(report.totalRevenue)}</p>`;
        html += `<p><strong>Tổng số thẻ đã bán:</strong> ${report.totalCardsSold}</p>`;
        html += '</div>';
        
        document.getElementById('revenueReport').innerHTML = html;
    } catch (error) {
        document.getElementById('revenueReport').innerHTML = `<div class="alert alert-error">Lỗi: ${error.message}</div>`;
    }
}

async function loadExpiringMemberships() {
    const days = document.getElementById('days').value || 7;
    const container = document.getElementById('expiringMembershipsTable');
    
    try {
        const expiring = await apiClient.get(`/reports/expiring-memberships?days=${days}`);
        
        if (expiring && expiring.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>Thành viên</th><th>Email</th><th>Số điện thoại</th><th>Gói tập</th><th>Ngày hết hạn</th><th>Số ngày còn lại</th>';
            html += '</tr></thead><tbody>';
            
            expiring.forEach(item => {
                html += `<tr>`;
                html += `<td>${item.memberName}</td>`;
                html += `<td>${item.memberEmail || '-'}</td>`;
                html += `<td>${item.memberPhone}</td>`;
                html += `<td>${item.packageName}</td>`;
                html += `<td>${new Date(item.endDate).toLocaleDateString('vi-VN')}</td>`;
                html += `<td><strong style="color: ${item.daysUntilExpiry <= 3 ? 'red' : 'orange'}">${item.daysUntilExpiry}</strong></td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p>Không tìm thấy thẻ thành viên nào sắp hết hạn.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải thẻ thành viên sắp hết hạn: ${error.message}</div>`;
    }
}

async function loadActiveMemberships() {
    const container = document.getElementById('activeMembershipsTable');
    
    try {
        const members = await apiClient.get('/reports/active-memberships');
        
        if (members && members.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Họ và tên</th><th>Email</th><th>Số điện thoại</th><th>Trạng thái</th>';
            html += '</tr></thead><tbody>';
            
            members.forEach(member => {
                html += `<tr>`;
                html += `<td>${member.id}</td>`;
                html += `<td>${member.fullName}</td>`;
                html += `<td>${member.email || '-'}</td>`;
                html += `<td>${member.phone}</td>`;
                html += `<td>${member.isActive ? '<span style="color: green;">Hoạt động</span>' : '<span style="color: red;">Không hoạt động</span>'}</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p>Không tìm thấy thẻ thành viên đang hoạt động nào.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải thẻ thành viên đang hoạt động: ${error.message}</div>`;
    }
}
