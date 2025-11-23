// JavaScript xử lý thành viên

let currentMemberId = null;

document.addEventListener('DOMContentLoaded', async function() {
    checkAuth();
    await loadMembers();
    
    const memberForm = document.getElementById('memberForm');
    memberForm.addEventListener('submit', handleMemberSubmit);
    
    // Đóng modal lỗi bằng phím Escape
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            const errorModal = document.getElementById('errorModal');
            if (errorModal && !errorModal.classList.contains('d-none')) {
                hideErrorModal();
            }
        }
    });
});

async function loadMembers() {
    const container = document.getElementById('membersTableContainer');
    
    try {
        const members = await apiClient.get('/members');
        console.log('Members data:', members); // Debug log
        
        if (members && members.length > 0) {
            let html = '<table><thead><tr>';
            html += '<th>ID</th><th>Họ và tên</th><th>Email</th><th>Số điện thoại</th><th>Giới tính</th><th>Trạng thái</th><th>Thao tác</th>';
            html += '</tr></thead><tbody>';
            
            members.forEach(member => {
                // Xử lý cả PascalCase và camelCase
                const id = member.id || member.Id;
                const fullName = member.fullName || member.FullName;
                const email = member.email || member.Email;
                const phone = member.phone || member.Phone;
                const gender = member.gender || member.Gender;
                const isActive = member.isActive !== undefined ? member.isActive : member.IsActive;
                
                html += `<tr>`;
                html += `<td>${id}</td>`;
                html += `<td>${fullName || '-'}</td>`;
                html += `<td>${email || '-'}</td>`;
                html += `<td>${phone || '-'}</td>`;
                html += `<td>${gender === 'Male' ? 'Nam' : gender === 'Female' ? 'Nữ' : gender || '-'}</td>`;
                html += `<td>${isActive ? '<span style="color: #34d399;">Hoạt động</span>' : '<span style="color: #f87171;">Không hoạt động</span>'}</td>`;
                html += `<td>`;
                html += `<button class="btn btn-primary btn-small" onclick="editMember(${id})">Sửa</button> `;
                html += `<button class="btn btn-info btn-small" onclick="manageCards(${id})" style="background: linear-gradient(135deg, #3b82f6 0%, #2563eb 100%);">💳 Thẻ</button> `;
                html += `<button class="btn btn-danger btn-small" onclick="deleteMember(${id})">Xóa</button>`;
                html += `</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p style="color: rgba(255, 255, 255, 0.7);">Không tìm thấy thành viên nào.</p>';
        }
    } catch (error) {
        console.error('Error loading members:', error);
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách thành viên: ${error.message}</div>`;
    }
}

function showAddMemberForm() {
    currentMemberId = null;
    document.getElementById('modalTitle').innerHTML = '<span style="font-size: 1.5rem;">👤</span><span>Thêm thành viên</span>';
    document.getElementById('memberForm').reset();
    document.getElementById('memberId').value = '';
    document.getElementById('isActiveGroup').classList.add('d-none');
    // Hiển thị thông tin tài khoản khi thêm mới
    const accountSection = document.getElementById('accountSection');
    if (accountSection) accountSection.style.display = 'block';
    const modal = document.getElementById('memberModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hideMemberForm() {
    const modal = document.getElementById('memberModal');
    modal.classList.add('d-none');
    modal.style.display = 'none';
    currentMemberId = null;
}

async function editMember(id) {
    try {
        const member = await apiClient.get(`/members/${id}`);
        if (member) {
            // Xử lý cả PascalCase và camelCase
            const memberId = member.id || member.Id;
            const fullName = member.fullName || member.FullName;
            const dateOfBirth = member.dateOfBirth || member.DateOfBirth;
            const gender = member.gender || member.Gender;
            const phone = member.phone || member.Phone;
            const email = member.email || member.Email || '';
            const address = member.address || member.Address || '';
            const isActive = member.isActive !== undefined ? member.isActive : member.IsActive;
            
            currentMemberId = memberId;
            document.getElementById('modalTitle').innerHTML = '<span style="font-size: 1.5rem;">✏️</span><span>Sửa thành viên</span>';
            document.getElementById('memberId').value = memberId;
            document.getElementById('fullName').value = fullName || '';
            if (dateOfBirth) {
                const date = new Date(dateOfBirth);
                document.getElementById('dateOfBirth').value = date.toISOString().split('T')[0];
            }
            document.getElementById('gender').value = gender || '';
            document.getElementById('phone').value = phone || '';
            document.getElementById('email').value = email;
            document.getElementById('address').value = address;
            document.getElementById('isActive').checked = isActive;
            document.getElementById('isActiveGroup').classList.remove('d-none');
            // Ẩn thông tin tài khoản khi sửa
            const accountSection = document.getElementById('accountSection');
            if (accountSection) accountSection.style.display = 'none';
            const modal = document.getElementById('memberModal');
            modal.classList.remove('d-none');
            modal.style.display = 'flex';
        }
    } catch (error) {
        showAlert('Lỗi khi tải thông tin thành viên: ' + error.message, 'error');
    }
}

async function handleMemberSubmit(e) {
    e.preventDefault();
    
    const formData = {
        fullName: document.getElementById('fullName').value,
        dateOfBirth: document.getElementById('dateOfBirth').value,
        gender: document.getElementById('gender').value,
        phone: document.getElementById('phone').value,
        email: document.getElementById('email').value,
        address: document.getElementById('address').value
    };

    try {
        if (currentMemberId) {
            // Khi sửa, không gửi username và password
            formData.isActive = document.getElementById('isActive').checked;
            await apiClient.put(`/members/${currentMemberId}`, formData);
            showAlert('Cập nhật thành viên thành công', 'success');
        } else {
            // Khi thêm mới, username và password sẽ được tự động tạo từ số điện thoại
            await apiClient.post('/members', formData);
            showAlert(`Tạo thành viên thành công! Tài khoản đăng nhập: ${formData.phone} / 123456`, 'success');
        }
        
        hideMemberForm();
        await loadMembers();
    } catch (error) {
        // Hiển thị lỗi từ server trong modal
        let errorMessage = 'Lỗi khi lưu thành viên';
        if (error.message) {
            errorMessage = error.message;
        }
        // Kiểm tra nếu là lỗi trùng thông tin (email hoặc số điện thoại)
        if (errorMessage.includes('đã được sử dụng') || errorMessage.includes('Email này') || errorMessage.includes('Số điện thoại này')) {
            showErrorModal(errorMessage);
        } else {
            showAlert(errorMessage, 'error');
        }
    }
}

async function deleteMember(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa thành viên này?')) {
        return;
    }

    try {
        await apiClient.delete(`/members/${id}`);
        showAlert('Xóa thành viên thành công', 'success');
        await loadMembers();
    } catch (error) {
        showAlert('Lỗi khi xóa thành viên: ' + error.message, 'error');
    }
}

// Quản lý thẻ thành viên
let currentCardMemberId = null;
let currentCardId = null;
let packages = [];

async function manageCards(memberId) {
    currentCardMemberId = memberId;
    const member = await apiClient.get(`/members/${memberId}`);
    const memberName = member?.fullName || member?.FullName || 'Thành viên';
    
    document.getElementById('cardModalTitle').innerHTML = `<span style="font-size: 1.5rem;">💳</span><span>Thẻ thành viên - ${memberName}</span>`;
    
    const modal = document.getElementById('cardModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
    
    await loadCards(memberId);
    await loadPackages();
}

function hideCardModal() {
    const modal = document.getElementById('cardModal');
    if (modal) {
        modal.classList.add('d-none');
        modal.style.display = 'none';
    }
    // Đóng cả modal form nếu đang mở
    const formModal = document.getElementById('cardFormModal');
    if (formModal) {
        formModal.classList.add('d-none');
        formModal.style.display = 'none';
    }
    currentCardMemberId = null;
    currentCardId = null;
    console.log('Đã đóng modal quản lý thẻ');
}

async function loadCards(memberId) {
    const container = document.getElementById('cardsListContainer');
    container.innerHTML = '<div class="spinner"></div>';
    
    try {
        const cards = await apiClient.get(`/membershipcards/member/${memberId}`);
        
        if (cards && cards.length > 0) {
            let html = '<h3 style="color: #e5e7eb; margin-bottom: 1rem;">Danh sách thẻ:</h3>';
            html += '<table><thead><tr>';
            html += '<th>ID</th><th>Gói tập</th><th>Ngày bắt đầu</th><th>Ngày kết thúc</th><th>Trạng thái</th><th>Thao tác</th>';
            html += '</tr></thead><tbody>';
            
            cards.forEach(card => {
                const cardId = card.cardId || card.CardId;
                const packageName = card.packageName || card.PackageName;
                const startDate = card.startDate || card.StartDate;
                const endDate = card.endDate || card.EndDate;
                const status = card.status || card.Status;
                
                const statusText = status === 'Active' ? 'Hoạt động' : 
                                  status === 'Expired' ? 'Hết hạn' : 
                                  status === 'Cancelled' ? 'Đã hủy' : status;
                const statusClass = status === 'Active' ? 'badge-success' : 
                                   status === 'Expired' ? 'badge-danger' : 'badge-warning';
                
                html += `<tr>`;
                html += `<td>${cardId}</td>`;
                html += `<td>${packageName}</td>`;
                html += `<td>${new Date(startDate).toLocaleDateString('vi-VN')}</td>`;
                html += `<td>${new Date(endDate).toLocaleDateString('vi-VN')}</td>`;
                html += `<td><span class="badge ${statusClass}">${statusText}</span></td>`;
                html += `<td>`;
                html += `<button class="btn btn-primary btn-small" onclick="editCard(${cardId})">Sửa</button> `;
                if (status === 'Active') {
                    html += `<button class="btn btn-danger btn-small" onclick="deactivateCard(${cardId})">Vô hiệu hóa</button>`;
                }
                html += `</td>`;
                html += `</tr>`;
            });
            
            html += '</tbody></table>';
            container.innerHTML = html;
        } else {
            container.innerHTML = '<p style="color: rgba(255, 255, 255, 0.7);">Thành viên này chưa có thẻ nào.</p>';
        }
    } catch (error) {
        console.error('Lỗi khi tải danh sách thẻ:', error);
        container.innerHTML = `<div class="alert alert-error">Lỗi khi tải danh sách thẻ: ${error.message}</div>`;
    }
}

async function loadPackages() {
    try {
        const response = await apiClient.get('/packages/active');
        packages = response || [];
        console.log('Đã tải packages:', packages);
        
        const packageSelect = document.getElementById('packageId');
        if (!packageSelect) {
            console.error('Không tìm thấy element packageId');
            return;
        }
        
        packageSelect.innerHTML = '<option value="">Chọn gói tập</option>';
        
        if (packages && packages.length > 0) {
            packages.forEach(pkg => {
                const packageId = pkg.id || pkg.Id || pkg.packageId || pkg.PackageId;
                const packageName = pkg.name || pkg.Name;
                const price = pkg.price || pkg.Price || 0;
                if (packageId) {
                    packageSelect.innerHTML += `<option value="${packageId}">${packageName} - ${price.toLocaleString('vi-VN')}đ</option>`;
                }
            });
            console.log(`Đã load ${packages.length} gói tập vào dropdown`);
        } else {
            console.warn('Không có gói tập nào');
        }
    } catch (error) {
        console.error('Lỗi khi tải danh sách gói tập:', error);
        const packageSelect = document.getElementById('packageId');
        if (packageSelect) {
            packageSelect.innerHTML = '<option value="">Lỗi khi tải danh sách</option>';
        }
    }
}

function showAddCardForm() {
    currentCardId = null;
    document.getElementById('cardFormTitle').textContent = 'Thêm thẻ thành viên';
    document.getElementById('cardForm').reset();
    document.getElementById('cardId').value = '';
    
    // Đảm bảo cardMemberId được set đúng
    const cardMemberIdInput = document.getElementById('cardMemberId');
    if (cardMemberIdInput) {
        cardMemberIdInput.value = currentCardMemberId || '';
        console.log('Set cardMemberId to:', currentCardMemberId);
    }
    
    document.getElementById('cardStatusGroup').classList.add('d-none');
    
    // Set ngày mặc định là hôm nay
    const today = new Date().toISOString().split('T')[0];
    const startDateInput = document.getElementById('startDate');
    if (startDateInput) {
        startDateInput.value = today;
    }
    
    // Đảm bảo packages đã được load
    if (!packages || packages.length === 0) {
        loadPackages();
    }
    
    const modal = document.getElementById('cardFormModal');
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hideCardForm() {
    const modal = document.getElementById('cardFormModal');
    if (modal) {
        modal.classList.add('d-none');
        modal.style.display = 'none';
    }
    currentCardId = null;
    console.log('Đã đóng modal form thẻ');
}

async function editCard(cardId) {
    try {
        const card = await apiClient.get(`/membershipcards/${cardId}`);
        if (card) {
            currentCardId = cardId;
            document.getElementById('cardFormTitle').textContent = 'Sửa thẻ thành viên';
            document.getElementById('cardId').value = cardId;
            document.getElementById('cardMemberId').value = card.memberId || card.MemberId;
            document.getElementById('packageId').value = card.packageId || card.PackageId;
            document.getElementById('startDate').value = new Date(card.startDate || card.StartDate).toISOString().split('T')[0];
            document.getElementById('cardStatus').value = card.status || card.Status;
            document.getElementById('cardStatusGroup').classList.remove('d-none');
            
            const modal = document.getElementById('cardFormModal');
            modal.classList.remove('d-none');
            modal.style.display = 'flex';
        }
    } catch (error) {
        showAlert('Lỗi khi tải thông tin thẻ: ' + error.message, 'error');
    }
}

async function handleCardSubmit(e) {
    e.preventDefault();
    
    const memberIdInput = document.getElementById('cardMemberId').value;
    const packageIdInput = document.getElementById('packageId').value;
    const startDateInput = document.getElementById('startDate').value;
    
    console.log('Form values:', {
        memberId: memberIdInput,
        packageId: packageIdInput,
        startDate: startDateInput,
        currentCardId: currentCardId
    });
    
    // Validate dữ liệu đầu vào
    if (!memberIdInput || memberIdInput.trim() === '') {
        showAlert('Vui lòng chọn thành viên', 'error');
        return;
    }
    
    if (!packageIdInput || packageIdInput.trim() === '') {
        showAlert('Vui lòng chọn gói tập', 'error');
        return;
    }
    
    if (!startDateInput || startDateInput.trim() === '') {
        showAlert('Vui lòng chọn ngày bắt đầu', 'error');
        return;
    }
    
    const memberId = parseInt(memberIdInput);
    const packageId = parseInt(packageIdInput);
    
    if (isNaN(memberId) || memberId <= 0) {
        showAlert('MemberId không hợp lệ', 'error');
        return;
    }
    
    if (isNaN(packageId) || packageId <= 0) {
        showAlert('PackageId không hợp lệ', 'error');
        return;
    }
    
    try {
        if (currentCardId) {
            // Sửa thẻ
            const formData = {
                status: document.getElementById('cardStatus').value
            };
            console.log('Sửa thẻ:', formData);
            await apiClient.put(`/membershipcards/${currentCardId}`, formData);
            showAlert('Cập nhật thẻ thành công', 'success');
        } else {
            // Tạo thẻ mới
            // Chuyển đổi date sang format ISO với timezone UTC
            let dateObj;
            if (startDateInput.includes('T')) {
                dateObj = new Date(startDateInput);
            } else {
                // Nếu chỉ có date (YYYY-MM-DD), thêm time để tránh timezone issues
                dateObj = new Date(startDateInput + 'T00:00:00.000Z');
            }
            
            // Validate date
            if (isNaN(dateObj.getTime())) {
                showAlert('Ngày bắt đầu không hợp lệ', 'error');
                return;
            }
            
            const formData = {
                memberId: memberId,
                packageId: packageId,
                startDate: dateObj.toISOString()
            };
            
            console.log('Gửi dữ liệu tạo thẻ:', formData);
            
            await apiClient.post('/membershipcards', formData);
            showAlert('Tạo thẻ thành công', 'success');
        }
        
        hideCardForm();
        await loadCards(currentCardMemberId);
    } catch (error) {
        console.error('Lỗi chi tiết:', error);
        console.error('Error stack:', error.stack);
        
        // Lấy message từ response nếu có
        let errorMessage = 'Lỗi khi lưu thẻ';
        if (error.message) {
            errorMessage = error.message;
        }
        
        showAlert(errorMessage, 'error');
    }
}

async function deactivateCard(cardId) {
    if (!confirm('Bạn có chắc chắn muốn vô hiệu hóa thẻ này?')) {
        return;
    }

    try {
        await apiClient.post(`/membershipcards/${cardId}/deactivate`);
        showAlert('Vô hiệu hóa thẻ thành công', 'success');
        await loadCards(currentCardMemberId);
    } catch (error) {
        showAlert('Lỗi khi vô hiệu hóa thẻ: ' + error.message, 'error');
    }
}

// Thêm event listener cho form thẻ
document.addEventListener('DOMContentLoaded', function() {
    const cardForm = document.getElementById('cardForm');
    if (cardForm) {
        cardForm.addEventListener('submit', handleCardSubmit);
    }
});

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

function showErrorModal(message) {
    const modal = document.getElementById('errorModal');
    const errorMessageElement = document.getElementById('errorMessage');
    if (errorMessageElement) {
        errorMessageElement.textContent = message;
    }
    modal.classList.remove('d-none');
    modal.style.display = 'flex';
}

function hideErrorModal() {
    const modal = document.getElementById('errorModal');
    modal.classList.add('d-none');
    modal.style.display = 'none';
}

