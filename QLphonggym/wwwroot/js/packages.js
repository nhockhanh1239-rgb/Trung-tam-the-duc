// JavaScript xử lý gói tập

let currentPackageId = null;

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    await loadPackages();
    
    const packageForm = document.getElementById('packageForm');
    packageForm.addEventListener('submit', handlePackageSubmit);
});

async function loadPackages() {
    const container = document.getElementById('packagesTableContainer');
    
    try {
        const packages = await apiClient.get('/packages');
        
        if (packages && packages.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Tên</th><th>Mô tả</th><th>Thời hạn (Ngày)</th><th>Giá</th><th>Trạng thái</th><th>Thao tác</th>';
            html += '</tr></thead><tbody>';
            
            packages.forEach(pkg => {
                html += `<tr>`;
                html += `<td>${pkg.packageId}</td>`;
                html += `<td>${pkg.name}</td>`;
                html += `<td>${pkg.description || '-'}</td>`;
                html += `<td>${pkg.durationInDays}</td>`;
                html += `<td>${new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(pkg.price)}</td>`;
                html += `<td>${pkg.isActive ? '<span style="color: green;">Hoạt động</span>' : '<span style="color: red;">Không hoạt động</span>'}</td>`;
                html += `<td>`;
                html += `<button class="btn btn-primary btn-small" onclick="editPackage(${pkg.packageId})">Sửa</button> `;
                html += `<button class="btn btn-danger btn-small" onclick="deletePackage(${pkg.packageId})">Xóa</button>`;
                html += `</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p>Không tìm thấy gói tập nào.</p>';
        }
    } catch (error) {
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách gói tập: ${error.message}</div>`;
    }
}

function showAddPackageForm() {
    currentPackageId = null;
    document.getElementById('modalTitle').textContent = 'Thêm gói tập';
    document.getElementById('packageForm').reset();
    document.getElementById('packageId').value = '';
    document.getElementById('isActiveGroup').classList.add('d-none');
    const modal = document.getElementById('packageModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hidePackageForm() {
    const modal = document.getElementById('packageModal');
    modal.classList.add('d-none');
    modal.style.display = 'none';
    currentPackageId = null;
}

async function editPackage(id) {
    try {
        const pkg = await apiClient.get(`/packages/${id}`);
        if (pkg) {
            currentPackageId = id;
            document.getElementById('modalTitle').textContent = 'Sửa gói tập';
            document.getElementById('packageId').value = pkg.packageId;
            document.getElementById('packageName').value = pkg.name;
            document.getElementById('description').value = pkg.description || '';
            document.getElementById('durationInDays').value = pkg.durationInDays;
            document.getElementById('price').value = pkg.price;
            document.getElementById('isActive').checked = pkg.isActive;
            document.getElementById('isActiveGroup').classList.remove('d-none');
            const modal = document.getElementById('packageModal');
            modal.classList.remove('d-none');
            modal.style.display = 'flex';
        }
    } catch (error) {
        showAlert('Lỗi khi tải thông tin gói tập: ' + error.message, 'error');
    }
}

async function handlePackageSubmit(e) {
    e.preventDefault();
    
    const formData = {
        name: document.getElementById('packageName').value,
        description: document.getElementById('description').value,
        durationInDays: parseInt(document.getElementById('durationInDays').value),
        price: parseFloat(document.getElementById('price').value)
    };

    try {
        if (currentPackageId) {
            formData.isActive = document.getElementById('isActive').checked;
            await apiClient.put(`/packages/${currentPackageId}`, formData);
            showAlert('Cập nhật gói tập thành công', 'success');
        } else {
            await apiClient.post('/packages', formData);
            showAlert('Tạo gói tập thành công', 'success');
        }
        
        hidePackageForm();
        await loadPackages();
    } catch (error) {
        showAlert('Lỗi khi lưu gói tập: ' + error.message, 'error');
    }
}

async function deletePackage(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa gói tập này?')) {
        return;
    }

    try {
        await apiClient.delete(`/packages/${id}`);
        showAlert('Xóa gói tập thành công', 'success');
        await loadPackages();
    } catch (error) {
        showAlert('Lỗi khi xóa gói tập: ' + error.message, 'error');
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
