// CenterConnect LMS - Main JavaScript

// Mobile Sidebar Toggle
document.addEventListener('DOMContentLoaded', function () {

    // Mobile sidebar toggle
    const mobileToggle = document.getElementById('kt_aside_mobile_toggle');
    const aside = document.getElementById('kt_aside');
    const overlay = document.getElementById('kt_aside_overlay');
    const asideToggle = document.getElementById('kt_aside_toggle');

    if (mobileToggle) {
        mobileToggle.addEventListener('click', function () {
            aside.setAttribute('data-kt-drawer-enabled', 'true');
            overlay.classList.add('active');
        });
    }

    if (asideToggle) {
        asideToggle.addEventListener('click', function () {
            aside.removeAttribute('data-kt-drawer-enabled');
            overlay.classList.remove('active');
        });
    }

    if (overlay) {
        overlay.addEventListener('click', function () {
            aside.removeAttribute('data-kt-drawer-enabled');
            overlay.classList.remove('active');
        });
    }

    // Auto-hide alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert:not(.alert-permanent)');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 5000);
    });
});

// Toast Notification Function
function showToast(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `toast-notification toast-${type}`;
    toast.textContent = message;
    document.body.appendChild(toast);

    setTimeout(() => toast.classList.add('show'), 100);

    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// Confirm Delete
function confirmDelete(message = 'Are you sure you want to delete this item?') {
    return confirm(message);
}

// Loading Overlay
function showLoading() {
    const overlay = document.createElement('div');
    overlay.className = 'loading-overlay active';
    overlay.id = 'loading-overlay';
    overlay.innerHTML = '<div class="spinner"></div>';
    document.body.appendChild(overlay);
}

function hideLoading() {
    const overlay = document.getElementById('loading-overlay');
    if (overlay) overlay.remove();
}

// Form validation helper
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (!form) return false;
    return form.checkValidity();
}

// Smooth scroll to element
function scrollToElement(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
}