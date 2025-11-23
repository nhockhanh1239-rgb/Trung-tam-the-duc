// JavaScript xử lý huấn luyện viên

let currentTrainerId = null;

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    await loadTrainers();
    
    const trainerForm = document.getElementById('trainerForm');
    trainerForm.addEventListener('submit', handleTrainerSubmit);
});

async function loadTrainers() {
    const container = document.getElementById('trainersTableContainer');
    container.innerHTML = '<div class="spinner"></div>';
    
    try {
        const trainers = await apiClient.get('/trainers');
        
        if (trainers && trainers.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Họ và tên</th><th>Chuyên môn</th><th>Kinh nghiệm</th><th>Trạng thái</th>';
            html += '</tr></thead><tbody>';
            
            trainers.forEach(trainer => {
                const trainerId = trainer.trainerId || trainer.TrainerId;
                const name = trainer.name || trainer.Name || '';
                const specialization = trainer.specialization || trainer.Specialization || 'Chưa có';
                const experience = trainer.experience || trainer.Experience || 0;
                
                html += `<tr>`;
                html += `<td>${trainerId}</td>`;
                html += `<td>${name}</td>`;
                html += `<td>${specialization}</td>`;
                html += `<td>${experience} năm</td>`;
                html += `<td><span class="badge badge-success">Hoạt động</span></td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p style="color: rgba(255, 255, 255, 0.7);">Không có huấn luyện viên nào.</p>';
        }
    } catch (error) {
        console.error('Lỗi khi tải danh sách huấn luyện viên:', error);
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách huấn luyện viên: ${error.message}</div>`;
    }
}

function showAddTrainerForm() {
    currentTrainerId = null;
    document.getElementById('modalTitle').textContent = 'Thêm huấn luyện viên';
    document.getElementById('trainerForm').reset();
    const modal = document.getElementById('trainerModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hideTrainerForm() {
    const modal = document.getElementById('trainerModal');
    modal.classList.add('d-none');
    modal.style.display = 'none';
    currentTrainerId = null;
}

async function handleTrainerSubmit(e) {
    e.preventDefault();
    
    const formData = {
        username: document.getElementById('username').value,
        fullName: document.getElementById('fullName').value,
        email: document.getElementById('email').value,
        password: document.getElementById('password').value,
        role: 'Trainer',
        specialization: document.getElementById('specialization').value || null,
        experience: document.getElementById('experience').value ? parseInt(document.getElementById('experience').value) : null
    };

    try {
        await apiClient.post('/auth/register', formData);
        showAlert('Tạo huấn luyện viên thành công!', 'success');
        hideTrainerForm();
        await loadTrainers();
    } catch (error) {
        showAlert('Lỗi khi tạo huấn luyện viên: ' + error.message, 'error');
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

