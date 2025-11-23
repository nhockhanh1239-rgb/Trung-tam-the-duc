// JavaScript xử lý điểm danh

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    await loadAttendance();
});

async function checkIn() {
    const username = document.getElementById('qrCode').value.trim();
    
    if (!username) {
        showAlert('Vui lòng nhập tài khoản (số điện thoại)', 'error');
        return;
    }

    try {
        console.log('Check-in với username:', username); // Debug log
        const result = await apiClient.post('/attendance/checkin', { username });
        console.log('Check-in thành công:', result); // Debug log
        showAlert(`Vào thành công! Thành viên: ${result.memberName}`, 'success');
        document.getElementById('qrCode').value = '';
        await loadAttendance();
    } catch (error) {
        console.error('Check-in lỗi:', error); // Debug log
        showAlert('Vào thất bại: ' + error.message, 'error');
    }
}

async function checkOut() {
    const username = document.getElementById('memberIdCheckout').value.trim();
    
    if (!username) {
        showAlert('Vui lòng nhập tài khoản (số điện thoại)', 'error');
        return;
    }

    try {
        const result = await apiClient.post('/attendance/checkout', { username });
        showAlert(`Ra thành công!`, 'success');
        document.getElementById('memberIdCheckout').value = '';
        await loadAttendance();
    } catch (error) {
        showAlert('Ra thất bại: ' + error.message, 'error');
    }
}

async function loadAttendance() {
    const container = document.getElementById('attendanceTableContainer');
    
    try {
        const attendances = await apiClient.get('/attendance');
        
        if (attendances && attendances.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Thành viên</th><th>ID Thẻ</th><th>Thời gian vào</th><th>Thời gian ra</th>';
            html += '</tr></thead><tbody>';
            
            attendances.forEach(attendance => {
                html += `<tr>`;
                html += `<td>${attendance.attendanceId}</td>`;
                html += `<td>${attendance.memberName}</td>`;
                html += `<td>${attendance.cardId || '-'}</td>`;
                html += `<td>${new Date(attendance.checkInTime).toLocaleString('vi-VN')}</td>`;
                html += `<td>${attendance.checkOutTime ? new Date(attendance.checkOutTime).toLocaleString('vi-VN') : '<span style="color: orange;">Còn trong phòng</span>'}</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p>Không tìm thấy bản ghi điểm danh nào.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải lịch sử điểm danh: ${error.message}</div>`;
    }
}

function showAlert(message, type) {
    const container = document.getElementById('alertContainer');
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type}`;
    alertDiv.textContent = message;
    container.innerHTML = '';
    container.appendChild(alertDiv);
    
    setTimeout(() => {
        alertDiv.remove();
    }, 5000);
}
