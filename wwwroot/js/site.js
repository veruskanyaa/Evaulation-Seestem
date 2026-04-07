// Sidebar toggle
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    sidebar.classList.toggle('open');
    overlay.classList.toggle('open');
}

// Star rating interaction
document.addEventListener('DOMContentLoaded', function () {
    const starInputs = document.querySelectorAll('.star-rating input');
    const selectedText = document.querySelector('.star-selected-text');

    const labels = ['', 'Poor', 'Fair', 'Good', 'Very Good', 'Excellent'];

    starInputs.forEach(input => {
        input.addEventListener('change', function () {
            if (selectedText) {
                selectedText.textContent = labels[this.value] || '';
            }
        });
    });

    // Auto-dismiss alerts after 4 seconds
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-8px)';
            setTimeout(() => alert.remove(), 300);
        }, 4000);
    });

    // Checkbox styling
    document.querySelectorAll('.checkbox-item input[type="checkbox"]').forEach(cb => {
        cb.addEventListener('change', function () {
            this.closest('.checkbox-item').classList.toggle('checked', this.checked);
        });

        // Init state
        if (cb.checked) {
            cb.closest('.checkbox-item').classList.add('checked');
        }
    });

    // Confirm delete dialogs
    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', function (e) {
            const msg = this.getAttribute('data-confirm');
            if (!confirm(msg)) {
                e.preventDefault();
            }
        });
    });
});
