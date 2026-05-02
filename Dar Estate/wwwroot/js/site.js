// Dar Estate - Client-side JavaScript

// Auto-dismiss alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function () {
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            var bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert.close();
        }, 5000);
    });
});

// AJAX Favorite Toggle
function toggleFavorite(propertyId, token) {
    fetch('/Favorite/Toggle', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
            'X-Requested-With': 'XMLHttpRequest',
            'RequestVerificationToken': token
        },
        body: 'propertyId=' + propertyId
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            const btn = document.querySelector('[data-fav-id="' + propertyId + '"]');
            if (btn) {
                btn.classList.toggle('active', data.isFavorited);
                btn.innerHTML = data.isFavorited ? '<i class="fas fa-heart"></i>' : '<i class="far fa-heart"></i>';
            }
        }
    })
    .catch(err => console.error('Error toggling favorite:', err));
}

// Image preview for file upload
document.addEventListener('DOMContentLoaded', function () {
    const fileInputs = document.querySelectorAll('input[type="file"][accept="image/*"]');
    fileInputs.forEach(function (input) {
        input.addEventListener('change', function (e) {
            // Remove existing preview
            const existingPreview = input.parentElement.querySelector('.image-preview-container');
            if (existingPreview) existingPreview.remove();

            if (e.target.files.length > 0) {
                const container = document.createElement('div');
                container.className = 'image-preview-container d-flex flex-wrap gap-2 mt-2';

                Array.from(e.target.files).forEach(function (file) {
                    if (file.type.startsWith('image/')) {
                        const reader = new FileReader();
                        reader.onload = function (ev) {
                            const img = document.createElement('img');
                            img.src = ev.target.result;
                            img.style.cssText = 'width:80px;height:60px;object-fit:cover;border-radius:8px;border:2px solid var(--gray-300);';
                            container.appendChild(img);
                        };
                        reader.readAsDataURL(file);
                    }
                });

                input.parentElement.appendChild(container);
            }
        });
    });
});

// Smooth scroll for anchor links
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({ behavior: 'smooth' });
        }
    });
});

// Navbar shadow on scroll
window.addEventListener('scroll', function () {
    const navbar = document.querySelector('.navbar-custom');
    if (navbar) {
        if (window.scrollY > 10) {
            navbar.style.boxShadow = '0 4px 6px -1px rgba(0,0,0,0.1)';
        } else {
            navbar.style.boxShadow = '0 1px 2px rgba(0,0,0,0.05)';
        }
    }
});
