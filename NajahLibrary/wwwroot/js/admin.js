// Najah Library — Admin Dashboard JS

document.addEventListener('DOMContentLoaded', () => {
    initSidebarToggle();
    loadPendingCount();
});

function initSidebarToggle() {
    const btn = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('adminSidebar');
    const main = document.getElementById('adminMain');

    if (!btn || !sidebar) return;

    btn.addEventListener('click', () => {
        if (window.innerWidth <= 992) {
            sidebar.classList.toggle('open');
        } else {
            sidebar.style.width = sidebar.style.width === '60px' ? '260px' : '60px';
            main.style.marginRight = main.style.marginRight === '60px' ? '260px' : '60px';
        }
    });

    // Close on overlay click (mobile)
    document.addEventListener('click', (e) => {
        if (window.innerWidth <= 992 && !sidebar.contains(e.target) && !btn.contains(e.target)) {
            sidebar.classList.remove('open');
        }
    });
}

function loadPendingCount() {
    fetch('/admin/api/kpis')
        .then(r => r.json())
        .then(data => {
            const badge = document.getElementById('pendingCount');
            if (badge && data.pendingRequests > 0) {
                badge.textContent = data.pendingRequests;
            }
        })
        .catch(() => {});
}

// Confirm before dangerous actions
document.querySelectorAll('[data-confirm]').forEach(el => {
    el.addEventListener('click', (e) => {
        if (!confirm(el.dataset.confirm || 'هل أنت متأكد؟')) {
            e.preventDefault();
        }
    });
});

// Toggle service active status via AJAX
function toggleServiceStatus(id, btn) {
    fetch(`/admin/services/${id}/toggle`, {
        method: 'POST',
        headers: { 'RequestVerificationToken': document.querySelector('[name="__RequestVerificationToken"]')?.value || '' }
    })
    .then(r => r.json())
    .then(data => {
        if (data.success) {
            btn.classList.toggle('btn-success', data.isActive);
            btn.classList.toggle('btn-outline-secondary', !data.isActive);
            btn.innerHTML = data.isActive ? '<i class="fas fa-eye"></i>' : '<i class="fas fa-eye-slash"></i>';
            showToast(data.isActive ? 'تم تفعيل الخدمة بنجاح' : 'تم إيقاف الخدمة', data.isActive ? 'success' : 'warning');
        } else {
            showToast('حدث خطأ أثناء تغيير حالة الخدمة', 'error');
        }
    })
    .catch(() => showToast('تعذر الاتصال بالخادم', 'error'));
}
