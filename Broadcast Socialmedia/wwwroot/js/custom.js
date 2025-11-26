// ==========================================
// BROADCAST SOCIAL MEDIA - CUSTOM JAVASCRIPT
// Interactive Features and Animations
// ==========================================

document.addEventListener('DOMContentLoaded', function () {
    console.log('Broadcast Social Media - Custom JS Loaded');

    // === SMOOTH SCROLLING ===
    initSmoothScrolling();

    // === FADE IN ANIMATIONS ===
    initFadeInAnimations();

    // === BROADCAST FORM ENHANCEMENTS ===
    enhanceBroadcastForm();

    // === IMAGE PREVIEW ===
    initImagePreview();

    // === SEARCH ENHANCEMENTS ===
    enhanceSearch();

    // === NOTIFICATION ANIMATIONS ===
    animateNotifications();

    // === INTERACTIVE BUTTONS ===
    enhanceButtons();

    // === CHARACTER COUNTER ===
    initCharacterCounter();

    // === AUTO-HIDE ALERTS ===
    autoHideAlerts();
});

// === SMOOTH SCROLLING ===
function initSmoothScrolling() {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
}

// === FADE IN ANIMATIONS ===
function initFadeInAnimations() {
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('fade-in');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    // Observe all broadcast cards
    document.querySelectorAll('.broadcast-card, .user-card').forEach(card => {
        observer.observe(card);
    });
}

// === BROADCAST FORM ENHANCEMENTS ===
function enhanceBroadcastForm() {
    const broadcastForm = document.querySelector('form[action="/Home/Broadcast"]');
    if (broadcastForm) {
        const textarea = broadcastForm.querySelector('textarea[name="Message"]');
        const submitBtn = broadcastForm.querySelector('input[type="submit"]');

        if (textarea && submitBtn) {
            // Disable submit button if textarea is empty
            textarea.addEventListener('input', function () {
                if (this.value.trim() === '') {
                    submitBtn.disabled = true;
                    submitBtn.style.opacity = '0.5';
                    submitBtn.style.cursor = 'not-allowed';
                } else {
                    submitBtn.disabled = false;
                    submitBtn.style.opacity = '1';
                    submitBtn.style.cursor = 'pointer';
                }
            });

            // Add loading state on submit
            broadcastForm.addEventListener('submit', function () {
                submitBtn.value = 'Posting...';
                submitBtn.disabled = true;
            });
        }
    }
}

// === IMAGE PREVIEW ===
function initImagePreview() {
    const imageInputs = document.querySelectorAll('input[type="file"][accept*="image"]');

    imageInputs.forEach(input => {
        input.addEventListener('change', function (e) {
            const file = e.target.files[0];
            if (file && file.type.startsWith('image/')) {
                const reader = new FileReader();

                reader.onload = function (event) {
                    // Remove existing preview
                    const existingPreview = input.parentElement.querySelector('.image-preview');
                    if (existingPreview) {
                        existingPreview.remove();
                    }

                    // Create preview element
                    const preview = document.createElement('div');
                    preview.className = 'image-preview fade-in';
                    preview.style.marginTop = '15px';
                    preview.innerHTML = `
                        <img src="${event.target.result}" 
                             alt="Preview" 
                             style="max-width: 300px; max-height: 300px; border-radius: 12px; box-shadow: 0 4px 16px rgba(0,0,0,0.15);">
                        <p style="margin-top: 10px; color: #2ECC71; font-weight: 600;">
                            Image selected: ${file.name}
                        </p>
                    `;

                    input.parentElement.appendChild(preview);
                };

                reader.readAsDataURL(file);
            }
        });
    });
}

// === SEARCH ENHANCEMENTS ===
function enhanceSearch() {
    const searchForm = document.querySelector('form[action="/Users"]');
    if (searchForm) {
        const searchInput = searchForm.querySelector('input[name="Search"]');
        if (searchInput) {
            searchInput.classList.add('search-input');

            // Add search icon
            const searchIcon = document.createElement('span');
            searchIcon.textContent = '??';
            searchIcon.style.position = 'absolute';
            searchIcon.style.right = '20px';
            searchIcon.style.top = '50%';
            searchIcon.style.transform = 'translateY(-50%)';
            searchIcon.style.fontSize = '1.2rem';

            const container = document.createElement('div');
            container.style.position = 'relative';
            container.className = 'search-container';

            searchInput.parentNode.insertBefore(container, searchInput);
            container.appendChild(searchInput);
            container.appendChild(searchIcon);

            // Live search feedback
            let typingTimer;
            searchInput.addEventListener('input', function () {
                clearTimeout(typingTimer);
                typingTimer = setTimeout(() => {
                    if (this.value.length > 0) {
                        searchIcon.textContent = '?';
                    } else {
                        searchIcon.textContent = '??';
                    }
                }, 300);
            });
        }
    }
}

// === NOTIFICATION ANIMATIONS ===
function animateNotifications() {
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach((alert, index) => {
        setTimeout(() => {
            alert.classList.add('fade-in');
        }, index * 100);
    });
}

// === ENHANCE BUTTONS ===
function enhanceButtons() {
    // Add ripple effect to all buttons
    const buttons = document.querySelectorAll('button, input[type="submit"], .btn');

    buttons.forEach(button => {
        button.addEventListener('click', function (e) {
            const ripple = document.createElement('span');
            const rect = this.getBoundingClientRect();
            const size = Math.max(rect.width, rect.height);
            const x = e.clientX - rect.left - size / 2;
            const y = e.clientY - rect.top - size / 2;

            ripple.style.width = ripple.style.height = size + 'px';
            ripple.style.left = x + 'px';
            ripple.style.top = y + 'px';
            ripple.classList.add('ripple');

            this.appendChild(ripple);

            setTimeout(() => {
                ripple.remove();
            }, 600);
        });
    });

    // Add hover effects to follow/unfollow buttons
    const followButtons = document.querySelectorAll('input[value*="Listen"]');
    followButtons.forEach(btn => {
        btn.addEventListener('mouseenter', function () {
            this.style.transform = 'scale(1.05)';
        });
        btn.addEventListener('mouseleave', function () {
            this.style.transform = 'scale(1)';
        });
    });
}

// === CHARACTER COUNTER ===
function initCharacterCounter() {
    const textareas = document.querySelectorAll('textarea[name="Message"]');

    textareas.forEach(textarea => {
        const maxLength = 500; // Set max length
        const counter = document.createElement('div');
        counter.className = 'char-counter';
        counter.style.textAlign = 'right';
        counter.style.marginTop = '5px';
        counter.style.fontSize = '0.875rem';
        counter.style.color = '#7F8C8D';

        textarea.parentElement.appendChild(counter);

        const updateCounter = () => {
            const remaining = maxLength - textarea.value.length;
            counter.textContent = `${textarea.value.length} / ${maxLength} characters`;

            if (remaining < 50) {
                counter.style.color = '#E74C3C';
                counter.style.fontWeight = 'bold';
            } else if (remaining < 100) {
                counter.style.color = '#F5A623';
            } else {
                counter.style.color = '#7F8C8D';
                counter.style.fontWeight = 'normal';
            }
        };

        textarea.addEventListener('input', updateCounter);
        updateCounter();
    });
}

// === AUTO-HIDE ALERTS ===
function autoHideAlerts() {
    const alerts = document.querySelectorAll('.alert');

    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-20px)';

            setTimeout(() => {
                alert.remove();
            }, 500);
        }, 5000); // Hide after 5 seconds
    });
}

// === AVATAR HOVER EFFECT ===
document.addEventListener('DOMContentLoaded', function () {
    const avatars = document.querySelectorAll('.broadcast-avatar, .user-profile-avatar, .profile-image-preview');

    avatars.forEach(avatar => {
        avatar.addEventListener('mouseenter', function () {
            this.style.transition = 'all 0.3s ease';
            this.style.transform = 'scale(1.1) rotate(5deg)';
        });

        avatar.addEventListener('mouseleave', function () {
            this.style.transform = 'scale(1) rotate(0deg)';
        });
    });
});

// === FORM VALIDATION ENHANCEMENT ===
function enhanceFormValidation() {
    const forms = document.querySelectorAll('form');

    forms.forEach(form => {
        const inputs = form.querySelectorAll('input[required], textarea[required]');

        inputs.forEach(input => {
            input.addEventListener('blur', function () {
                if (this.value.trim() === '') {
                    this.style.borderColor = '#E74C3C';
                    this.style.boxShadow = '0 0 0 0.2rem rgba(231, 76, 60, 0.25)';
                } else {
                    this.style.borderColor = '#2ECC71';
                    this.style.boxShadow = '0 0 0 0.2rem rgba(46, 204, 113, 0.25)';
                }
            });

            input.addEventListener('focus', function () {
                this.style.borderColor = '#4A90E2';
                this.style.boxShadow = '0 0 0 0.2rem rgba(74, 144, 226, 0.25)';
            });
        });
    });
}

// Initialize form validation
enhanceFormValidation();

// === LAZY LOADING FOR IMAGES ===
if ('IntersectionObserver' in window) {
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.add('fade-in');
                observer.unobserve(img);
            }
        });
    });

    document.querySelectorAll('img[data-src]').forEach(img => {
        imageObserver.observe(img);
    });
}

// === CONSOLE EASTER EGG ===
console.log('%cWelcome to Broadcast Social Media!', 'font-size: 20px; color: #4A90E2; font-weight: bold;');
console.log('%cBuilt with love using ASP.NET Core & Entity Framework', 'font-size: 14px; color: #50E3C2;');
