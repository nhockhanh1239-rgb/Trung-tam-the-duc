// JavaScript xử lý buổi tập

let currentSessionId = null;
let members = [];
let trainers = [];

// Lấy user từ auth.js
function getUser() {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
}

let currentUserRole = null;
let currentMemberId = null;
let currentTrainerId = null;

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    
    // Lấy role của user hiện tại
    const user = getUser();
    currentUserRole = user ? user.role : null;
    
    // Đảm bảo nút "Đặt buổi tập" hiển thị đúng (trước khi permissions.js chạy)
    const addBtn = document.getElementById('addSessionBtn');
    if (addBtn) {
        addBtn.style.display = 'none'; // Ẩn mặc định, sẽ hiển thị lại theo role
    }
    
    // Load dữ liệu theo role
    if (currentUserRole === 'Member') {
        await loadCurrentMemberId();
        await loadTrainers();
        await loadSessions();
        // Ẩn trường memberId vì tự động lấy từ user
        const memberIdSelect = document.getElementById('memberId');
        const memberIdGroup = memberIdSelect?.closest('.form-group');
        if (memberIdSelect) {
            memberIdSelect.removeAttribute('required'); // Loại bỏ required để tránh lỗi validation
        }
        if (memberIdGroup) {
            memberIdGroup.style.display = 'none';
        }
        // Hiển thị nút "Đặt buổi tập" cho Member
        if (addBtn) {
            addBtn.style.display = 'flex';
        }
        const title = document.getElementById('sessionsTitle');
        if (title) {
            title.textContent = 'Danh sách buổi tập đã được chấp nhận';
        }
    } else if (currentUserRole === 'Trainer') {
        await loadCurrentTrainerId();
        await loadPendingSessions(); // Load danh sách buổi tập đang chờ
        // Ẩn nút "Đặt buổi tập"
        if (addBtn) {
            addBtn.style.display = 'none';
        }
        const title = document.getElementById('sessionsTitle');
        if (title) {
            title.textContent = 'Buổi tập đang chờ xác nhận';
        }
    } else if (currentUserRole === 'Admin') {
        await loadMembers();
        await loadTrainers();
        await loadSessions();
        // Hiển thị nút "Đặt buổi tập"
        if (addBtn) {
            addBtn.style.display = 'flex';
        }
        const title = document.getElementById('sessionsTitle');
        if (title) {
            title.textContent = 'Danh sách buổi tập đã được chấp nhận';
        }
    }
    
    const sessionForm = document.getElementById('sessionForm');
    if (sessionForm) {
        sessionForm.addEventListener('submit', handleSessionSubmit);
    }
});

async function loadCurrentMemberId() {
    try {
        const response = await apiClient.get('/trainingsessions/member/current');
        if (response && response.memberId) {
            currentMemberId = response.memberId;
            console.log('Đã lấy member ID:', currentMemberId);
        } else {
            console.warn('Không tìm thấy member ID trong response:', response);
        }
    } catch (error) {
        console.error('Lỗi khi lấy member ID:', error);
        // Không throw error vì có thể member chưa có trong bảng Members
        // Backend sẽ tự động lấy memberId từ username khi tạo session
    }
}

async function loadCurrentTrainerId() {
    try {
        const trainers = await apiClient.get('/trainers');
        const user = getUser();
        const username = user ? user.username : null;
        
        // Tìm trainer ID từ username (cần thêm endpoint hoặc logic khác)
        // Tạm thời sẽ lấy từ pending sessions
    } catch (error) {
        console.error('Lỗi khi lấy trainer ID:', error);
    }
}

async function loadPendingSessions() {
    const container = document.getElementById('sessionsTableContainer');
    
    try {
        // Lấy danh sách buổi tập đang chờ của trainer hiện tại
        const pendingSessions = await apiClient.get('/trainingsessions/trainer/pending');
        
        if (pendingSessions && pendingSessions.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Thành viên</th><th>Thời gian bắt đầu</th><th>Thời gian kết thúc</th><th>Ghi chú</th><th>Thao tác</th>';
            html += '</tr></thead><tbody>';
            
            pendingSessions.forEach(session => {
                html += `<tr>`;
                html += `<td>${session.sessionId || session.SessionId}</td>`;
                html += `<td>${session.memberName || session.MemberName}</td>`;
                html += `<td>${new Date(session.startTime || session.StartTime).toLocaleString('vi-VN')}</td>`;
                html += `<td>${new Date(session.endTime || session.EndTime).toLocaleString('vi-VN')}</td>`;
                html += `<td>${session.notes || session.Notes || ''}</td>`;
                html += `<td>`;
                html += `<button class="btn btn-success btn-small" onclick="acceptSession(${session.sessionId || session.SessionId})">✅ Chấp nhận</button> `;
                html += `<button class="btn btn-danger btn-small" onclick="rejectSession(${session.sessionId || session.SessionId})">❌ Từ chối</button>`;
                html += `</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p style="color: rgba(255, 255, 255, 0.7);">Không có buổi tập nào đang chờ xác nhận.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách buổi tập: ${error.message}</div>`;
    }
}

async function loadMembers() {
    try {
        members = await apiClient.get('/members/active') || [];
        const memberSelect = document.getElementById('memberId');
        memberSelect.innerHTML = '<option value="">Chọn thành viên</option>';
        members.forEach(member => {
            memberSelect.innerHTML += `<option value="${member.id}">${member.fullName}</option>`;
        });
    } catch (error) {
        console.error('Lỗi khi tải danh sách thành viên:', error);
    }
}

async function loadTrainers() {
    try {
        const response = await apiClient.get('/trainers');
        trainers = response || [];
        
        const trainerSelect = document.getElementById('trainerId');
        if (!trainerSelect) {
            console.error('Không tìm thấy element trainerId');
            return;
        }
        
        trainerSelect.innerHTML = '<option value="">Chọn huấn luyện viên</option>';
        
        if (trainers && trainers.length > 0) {
            trainers.forEach(trainer => {
                const trainerId = trainer.trainerId || trainer.TrainerId;
                const name = trainer.name || trainer.Name || '';
                const specialization = trainer.specialization || trainer.Specialization || '';
                const displayName = specialization ? `${name} (${specialization})` : name;
                trainerSelect.innerHTML += `<option value="${trainerId}">${displayName}</option>`;
            });
            console.log(`Đã tải ${trainers.length} huấn luyện viên`);
        } else {
            console.warn('Không có huấn luyện viên nào trong danh sách');
        }
    } catch (error) {
        console.error('Lỗi khi tải danh sách huấn luyện viên:', error);
        const trainerSelect = document.getElementById('trainerId');
        if (trainerSelect) {
            trainerSelect.innerHTML = '<option value="">Lỗi khi tải danh sách</option>';
        }
    }
}

async function loadSessions() {
    const container = document.getElementById('sessionsTableContainer');
    
    try {
        const sessions = await apiClient.get('/trainingsessions');
        
        if (sessions && sessions.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Thành viên</th><th>Huấn luyện viên</th><th>Thời gian bắt đầu</th><th>Thời gian kết thúc</th><th>Trạng thái</th>';
            if (currentUserRole === 'Admin') {
                html += '<th>Thao tác</th>';
            }
            html += '</tr></thead><tbody>';
            
            sessions.forEach(session => {
                const status = session.status || session.Status;
                const statusText = status === 'Accepted' ? 'Đã chấp nhận' : 
                                  status === 'Pending' ? 'Chờ xác nhận' : 
                                  status === 'Completed' ? 'Hoàn thành' : 
                                  status === 'Cancelled' ? 'Đã hủy' : 
                                  status === 'Booked' ? 'Đã đặt' : status;
                
                html += `<tr>`;
                html += `<td>${session.sessionId || session.SessionId}</td>`;
                html += `<td>${session.memberName || session.MemberName}</td>`;
                html += `<td>${session.trainerName || session.TrainerName}</td>`;
                html += `<td>${new Date(session.startTime || session.StartTime).toLocaleString('vi-VN')}</td>`;
                html += `<td>${new Date(session.endTime || session.EndTime).toLocaleString('vi-VN')}</td>`;
                html += `<td><span class="badge badge-${status === 'Accepted' ? 'success' : status === 'Pending' ? 'warning' : 'info'}">${statusText}</span></td>`;
                if (currentUserRole === 'Admin') {
                    html += `<td>`;
                    html += `<button class="btn btn-primary btn-small" onclick="editSession(${session.sessionId || session.SessionId})">Sửa</button> `;
                    html += `<button class="btn btn-danger btn-small" onclick="deleteSession(${session.sessionId || session.SessionId})">Xóa</button>`;
                    html += `</td>`;
                }
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p>Không tìm thấy buổi tập nào.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách buổi tập: ${error.message}</div>`;
    }
}

function showAddSessionForm() {
    currentSessionId = null;
    document.getElementById('modalTitle').textContent = 'Đặt buổi tập';
    document.getElementById('sessionForm').reset();
    document.getElementById('sessionId').value = '';
    document.getElementById('statusGroup').classList.add('d-none');
    
    // Nếu là Member, đảm bảo memberId không có required
    const memberIdSelect = document.getElementById('memberId');
    if (currentUserRole === 'Member' && memberIdSelect) {
        memberIdSelect.removeAttribute('required');
    } else if (currentUserRole === 'Admin' && memberIdSelect) {
        memberIdSelect.setAttribute('required', 'required');
    }
    
    const modal = document.getElementById('sessionModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hideSessionForm() {
    const modal = document.getElementById('sessionModal');
    modal.classList.add('d-none');
    modal.style.display = 'none';
    currentSessionId = null;
}

async function editSession(id) {
    try {
        const session = await apiClient.get(`/trainingsessions/${id}`);
        if (session) {
            currentSessionId = id;
            document.getElementById('modalTitle').textContent = 'Sửa buổi tập';
            document.getElementById('sessionId').value = session.sessionId;
            document.getElementById('memberId').value = session.memberId;
            document.getElementById('trainerId').value = session.trainerId;
            document.getElementById('startTime').value = new Date(session.startTime).toISOString().slice(0, 16);
            document.getElementById('endTime').value = new Date(session.endTime).toISOString().slice(0, 16);
            document.getElementById('notes').value = session.notes || '';
            document.getElementById('status').value = session.status;
            document.getElementById('statusGroup').classList.remove('d-none');
            const modal = document.getElementById('sessionModal');
            modal.classList.remove('d-none');
            modal.style.display = 'flex';
        }
    } catch (error) {
        showAlert('Lỗi khi tải thông tin buổi tập: ' + error.message, 'error');
    }
}

async function handleSessionSubmit(e) {
    e.preventDefault();
    
    const formData = {
        trainerId: parseInt(document.getElementById('trainerId').value),
        startTime: new Date(document.getElementById('startTime').value).toISOString(),
        endTime: new Date(document.getElementById('endTime').value).toISOString(),
        notes: document.getElementById('notes').value
    };

    // Nếu là Admin, cần chọn member
    if (currentUserRole === 'Admin') {
        formData.memberId = parseInt(document.getElementById('memberId').value);
    }
    // Nếu là Member, memberId sẽ được tự động lấy từ JWT token trong backend

    try {
        if (currentSessionId) {
            formData.status = document.getElementById('status').value;
            await apiClient.put(`/trainingsessions/${currentSessionId}`, formData);
            showAlert('Cập nhật buổi tập thành công', 'success');
        } else {
            await apiClient.post('/trainingsessions', formData);
            showAlert('Đăng ký buổi tập thành công! Đang chờ huấn luyện viên chấp nhận.', 'success');
        }
        
        hideSessionForm();
        if (currentUserRole === 'Trainer') {
            await loadPendingSessions();
        } else {
            await loadSessions();
        }
    } catch (error) {
        showAlert('Lỗi khi lưu buổi tập: ' + error.message, 'error');
    }
}

async function acceptSession(id) {
    if (!confirm('Bạn có chắc chắn muốn chấp nhận buổi tập này?')) {
        return;
    }

    try {
        await apiClient.post(`/trainingsessions/${id}/accept`);
        showAlert('Chấp nhận buổi tập thành công', 'success');
        await loadPendingSessions();
    } catch (error) {
        showAlert('Lỗi khi chấp nhận buổi tập: ' + error.message, 'error');
    }
}

async function rejectSession(id) {
    if (!confirm('Bạn có chắc chắn muốn từ chối buổi tập này?')) {
        return;
    }

    try {
        // Từ chối = xóa session hoặc đổi status thành "Cancelled"
        await apiClient.delete(`/trainingsessions/${id}`);
        showAlert('Đã từ chối buổi tập', 'success');
        await loadPendingSessions();
    } catch (error) {
        showAlert('Lỗi khi từ chối buổi tập: ' + error.message, 'error');
    }
}

async function deleteSession(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa buổi tập này?')) {
        return;
    }

    try {
        await apiClient.delete(`/trainingsessions/${id}`);
        showAlert('Xóa buổi tập thành công', 'success');
        await loadSessions();
    } catch (error) {
        showAlert('Lỗi khi xóa buổi tập: ' + error.message, 'error');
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
